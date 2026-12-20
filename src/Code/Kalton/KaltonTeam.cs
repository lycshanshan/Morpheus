using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Morpheus;

public sealed class KaltonTeam
{
    private static readonly ConditionalWeakTable<PlayerCombatState, KaltonTeam> Teams = new();
    internal const int BaseCapacity = 4;
    private readonly Player _player;
    private int _sequence;
    private Kalton? _selected;
    // 正在播放死亡动画的卡尔顿保留站位，出牌和伤害结算只使用 Living。
    internal List<Kalton> OnStage { get; } = [];

    internal void EnterStage(Kalton unit)
    {
        // 战斗编号按召唤顺序分配，单独重建的单位也能回到原来的位置。
        int slot = OnStage.FindIndex(other => other.Creature.CombatId > unit.Creature.CombatId);
        OnStage.Insert(slot < 0 ? OnStage.Count : slot, unit);
    }

    internal void LeaveStage(Kalton unit)
    {
        if (_selected == unit) _selected = null;
        OnStage.Remove(unit);
    }

    internal int FocusOf(Kalton unit)
    {
        if (_selected is { Creature.IsAlive: true }) return _selected == unit ? 2 : 0;
        foreach (var other in OnStage)
            if (other.Creature.IsAlive && other.LastAdded > unit.LastAdded) return 0;
        return 1;
    }

    private KaltonTeam(Player player) => _player = player;
    public static KaltonTeam For(Player player) =>
        Teams.GetValue(player.PlayerCombatState!, _ => new KaltonTeam(player));

    public Kalton[] Living => _player.PlayerCombatState!.Pets
        .Where(p => p.IsAlive).Select(p => p.Monster).OfType<Kalton>().ToArray();
    public int Capacity => BaseCapacity + (_player.GetRelic<EdibleWrapper>()?.DynamicVars["Slots"].IntValue ?? 0)
        + _player.Creature.GetPowerAmount<HauntedHousePower>();
    public int Count => Living.Sum(k => k.Count);
    public bool HasSpace => Living.Length < Capacity || Living.Any(k => k.Count == 1);
    public Kalton? Selected => _selected is { Creature.IsAlive: true } && Living.Contains(_selected) ? _selected : null;
    public Kalton? Default(bool stacked = false) =>
        Living.Where(k => !stacked || k.Count > 1).MaxBy(k => k.LastAdded);

    public void Toggle(Kalton unit)
    {
        if (Living.Contains(unit))
            _selected = Selected == unit ? null : unit;
    }

    private T? Pick<T>(IReadOnlyList<T> candidates) where T : class =>
        candidates.Count == 0 ? null : candidates[_player.RunState.Rng.CombatTargets.NextInt(candidates.Count)];

    public Kalton? RandomMember() => Pick(Living);
    public Creature? RandomEnemy() => Pick(_player.Creature.CombatState!.HittableEnemies);
    public bool Roll(int chance) => chance > 0 && _player.RunState.Rng.Niche.NextInt(100) < chance;

    private async Task Add()
    {
        var pet = await PlayerCmd.AddPet<Kalton>(_player);
        var unit = (Kalton)pet.Monster!;
        unit.Resize(1, ++_sequence, true);
    }

    private async Task OnAttempt()
    {
        var owner = _player.Creature;
        int energy = owner.GetPowerAmount<BirthCeremonyPower>();
        if (energy > 0)
            await PlayerCmd.GainEnergy(energy, _player);

        if (owner.GetPower<EquivalentSubstitutionPower>() is { } power)
        {
            var ally = Pick(owner.CombatState!.Players.Where(p => p != _player && p.Creature.IsAlive).ToArray());
            if (ally != null) await power.GiveSouls(ally);
        }
    }

    private async Task OnNewborn()
    {
        int block = _player.Creature.GetPowerAmount<BreathOfNewbornPower>();
        if (block > 0)
            await CreatureCmd.GainBlock(_player.Creature, block, ValueProp.Unpowered, null, fast: true);
    }

    public async Task<int> Summon(PlayerChoiceContext context, int amount) =>
        (await SummonBatch(context, amount, false)).Overflow;

    private async Task<(int Overflow, bool Added)> SummonBatch(PlayerChoiceContext context, int amount, bool rebirth)
    {
        int overflow = 0;
        bool added = false;
        for (int i = 0; i < amount; i++)
        {
            if (_player.Creature.IsDead || _player.Creature.CombatState == null) break;
            await OnAttempt();
            var members = Living;
            if (members.Length < Capacity)
                await Add();
            else if (members.FirstOrDefault(k => k.Count == 1) is { } single)
                single.Resize(2, ++_sequence, false);
            else
            {
                overflow++;
                int damage = _player.Creature.GetPowerAmount<TemporaryLaborerPower>();
                if (damage > 0 && RandomEnemy() is { } enemy)
                {
                    var source = new Creature(ModelDb.Monster<Kalton>().ToMutable(), CombatSide.Player, null)
                    {
                        CombatState = _player.Creature.CombatState,
                        PetOwner = _player
                    };
                    await CreatureCmd.Damage(context, new[] { enemy }, damage, ValueProp.Unpowered, source, null, null);
                }
                continue;
            }
            if (!added && !rebirth) CombatAudio.Current?.Summon(_player);
            added = true;
            await OnNewborn();
        }
        return (overflow, added);
    }

    public async Task Strike(PlayerChoiceContext context, Kalton? unit, Creature? target, int damage, CardPlay? play)
    {
        if (unit == null || unit.Creature.IsDead || target is not { IsAlive: true }) return;
        CombatAudio.Current?.Strike(_player, play);
        await CreatureCmd.TriggerAnim(unit.Creature, "Attack", .16f);
        await CreatureCmd.Damage(context, new[] { target }, damage, ValueProp.Move, unit.Creature, play?.Card, play);
    }

    public async Task Sacrifice(PlayerChoiceContext context, Kalton unit, CardPlay play, Creature? target = null,
        int damage = 0, bool oneOnly = false)
    {
        if (unit.Creature.IsDead) return;
        // 在牺牲者仍能作为伤害来源时结算这一击，保持按生命值计算的固定数值。
        if (target is { IsAlive: true } && damage > 0)
        {
            await CreatureCmd.TriggerAnim(unit.Creature, "Attack", .16f);
            if (target.IsAlive) CombatAudio.Current?.Sacrifice(_player, unit, play);
            await CreatureCmd.Damage(context, new[] { target }, damage, ValueProp.Unpowered, unit.Creature, play.Card, play);
        }
        if (unit.Creature.IsDead) return;
        if (oneOnly && unit.Count > 1)
        {
            unit.Resize(unit.Count - 1, unit.LastAdded, false);
            await Rebirth(context, unit, 1);
        }
        else
            await CreatureCmd.Kill(unit.Creature, play.Card, force: true);
    }

    public async Task Rebirth(PlayerChoiceContext context, Kalton unit, int count)
    {
        int chance = _player.Creature.GetPowerAmount<LingeringPower>();
        bool reborn = false;
        for (int i = 0; i < count; i++)
        {
            if (!Roll(chance)) continue;
            var result = await SummonBatch(context, 1, true);
            if (result.Added) reborn = true;
        }
        if (reborn) CombatAudio.Current?.Rebirth(_player, unit);
    }

    public async Task Split(Kalton unit, bool overCapacity)
    {
        if (unit.Count < 2 || (!overCapacity && Living.Length >= Capacity)) return;
        unit.Resize(unit.Count - 1, unit.LastAdded, true);
        await Add();
    }

    public async Task Fuse()
    {
        var members = Living;
        int remaining = members.Sum(k => k.Count);
        int block = members.Sum(k => k.Creature.Block);
        int kept = (remaining + 2) / 3;
        int stacks = 0;
        foreach (var unit in members.Take(kept))
        {
            int next = Math.Min(3, remaining);
            int added = Math.Max(0, next - unit.Count);
            stacks += added;
            unit.Resize(next, added > 0 ? ++_sequence : unit.LastAdded, true);
            remaining -= next;
            block -= unit.Creature.Block;
        }

        // 合并掉的单位从阵容移除，保留总格挡，不触发死亡与重生。
        foreach (var unit in members.Skip(kept))
        {
            var pet = unit.Creature;
            if (_selected == unit) _selected = null;
            ((IList<Creature>)_player.PlayerCombatState!.Pets).Remove(pet);
            if (NCombatRoom.Instance is { } room && room.GetCreatureNode(pet) is { } node)
                KaltonView.Dismiss(room, node);
            CombatManager.Instance.RemoveCreature(pet);
            pet.CombatState!.RemoveCreature(pet);
        }
        if (block > 0) members[0].Creature.GainBlockInternal(block);
        if (stacks > 0) CombatAudio.Current?.Summon(_player);
        for (int i = 0; i < stacks; i++) await OnNewborn();
    }
}
