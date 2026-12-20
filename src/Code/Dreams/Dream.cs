using System.Runtime.CompilerServices;

namespace Morpheus;

internal static class Dream
{
    private sealed class Memory
    {
        public bool HadBadDream;
        public int Startles;
    }

    private sealed record SleepTurn(int Number);
    private static readonly ConditionalWeakTable<Creature, Memory> Memories = new();
    private static readonly ConditionalWeakTable<PlayerCombatState, SleepTurn> LastSleep = new();

    internal static bool Haunted(Creature target) =>
        Memories.TryGetValue(target, out var memory) && memory.HadBadDream;

    internal static int Startles(Creature target) =>
        Memories.TryGetValue(target, out var memory) ? memory.Startles : 0;

    internal static bool SleptThisTurn(Player player) =>
        player.PlayerCombatState is { } state && LastSleep.TryGetValue(state, out var turn) &&
        turn.Number == state.TurnNumber;

    internal static int Total<T>(Creature target) where T : PowerModel =>
        target.CombatState!.PlayerCreatures.Where(c => c.IsAlive).Sum(c => c.GetPowerAmount<T>());

    internal static async Task Sleep(PlayerChoiceContext context, Creature target, int count, Creature source,
        CardModel? card, bool fromStartle = false)
    {
        if (!target.IsAlive || count <= 0) return;
        int before = target.GetPowerAmount<SleepPower>();
        await PowerCmd.Apply<SleepPower>(context, target, count, source, card);
        if (before != 0 || !target.HasPower<SleepPower>()) return;
        if (!fromStartle) CombatAudio.Current?.Sleep(target, source, card);
        if (!target.IsEnemy || source.Player is not { } player) return;
        var state = player.PlayerCombatState!;
        LastSleep.AddOrUpdate(state, new SleepTurn(state.TurnNumber));
        await ReturnSheep(player);
    }

    internal static async Task Nightmare(PlayerChoiceContext context, Creature target, int count, Creature source, CardModel? card)
    {
        if (target.IsDead || !target.HasPower<SleepPower>() || count <= 0) return;
        bool hadNightmare = target.HasPower<BadDreamPower>();
        await PowerCmd.Apply<BadDreamPower>(context, target, count, source, card);
        if (!target.HasPower<BadDreamPower>()) return;
        if (!hadNightmare) CombatAudio.Current?.Nightmare(card);
        Memories.GetOrCreateValue(target).HadBadDream = true;
        if (!target.HasPower<AwarenessPower>())
            await PowerCmd.Apply<AwarenessPower>(context, target, 1, source, null, silent: true);
    }

    private static async Task ReturnSheep(Player player)
    {
        var state = player.PlayerCombatState!;
        foreach (var sheep in state.DrawPile.Cards.Concat(state.DiscardPile.Cards).OfType<CountSheep>().ToArray())
            await CardPileCmd.Add(sheep, PileType.Hand);
    }

    internal static async Task Wake(Creature target)
    {
        await PowerCmd.Remove<BadDreamPower>(target);
        if (!target.IsEnemy || target.IsDead || target.CombatState == null) return;
        foreach (var player in target.CombatState.Players.Where(p => p.Creature.IsAlive))
            await ReturnSheep(player);
    }

    internal static async Task Alert(PlayerChoiceContext context, Creature target, int amount)
    {
        if (amount <= 0 || target.IsDead || target.GetPower<AwarenessPower>() is not { } counter) return;
        if (target.GetPower<BadDreamPower>() is not { Amount: > 0 } nightmare) return;
        counter.SetAmount(counter.Amount + amount, silent: true);
        if (counter.Amount < nightmare.Amount) return;

        // 先移除旧梦，防止惊醒伤害再次累积警觉。
        Memories.GetOrCreateValue(target).Startles++;
        CombatAudio.Current?.Startle(nightmare.Applier?.Player);
        decimal damage = nightmare.StartleDamage;
        var party = target.CombatState!.Players.Where(p => p.Creature.IsAlive).ToArray();
        await PowerCmd.Remove<SleepPower>(target);
        await CreatureCmd.Damage(context, new[] { target }, damage, ValueProp.Unpowered, null, null, null);

        foreach (var player in party)
        {
            var hero = player.Creature;
            int draw = hero.GetPowerAmount<FunPower>();
            if (draw > 0) await CardPileCmd.Draw(context, draw, player);
            if (!target.IsAlive) continue;
            foreach (var power in hero.GetPowerInstances<AnotherNapPower>().ToArray())
                if (KaltonTeam.For(player).Roll(power.Amount))
                    await Sleep(context, target, AnotherNapPower.SleepAmount, hero, null, fromStartle: true);
        }
    }

    internal static Task Stun(Creature target) =>
        target.IsAlive && target.Monster!.NextMove.CanTransitionAway ? CreatureCmd.Stun(target) : Task.CompletedTask;
}
