using MegaCrit.Sts2.Core.Hooks;

namespace Morpheus;

public abstract class Protection : MorpheusPower
{
    private record Share(Creature Unit, int Damage);
    private record Distribution(List<Share> Shares, ValueProp Props, Creature? Dealer, CardModel? Source);
    private Distribution? _pending;

    private static void Divide(List<Share> shares, Kalton[] team, int amount)
    {
        int each = Math.DivRem(amount, team.Length, out int remainder);
        for (int i = 0; i < team.Length; i++)
        {
            int part = each + (i < remainder ? 1 : 0);
            if (part > 0) shares.Add(new Share(team[i].Creature, part));
        }
    }

    internal static Protection? BeforeBlock(Creature target, ref decimal damage, ValueProp props,
        Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        if (target.Player == null || target.Powers.OfType<Protection>().FirstOrDefault() is not { } owner)
            return null;

        // 每次计算独立固定本段分配。预览和命中特效的试算都不实际扣血。
        bool commit = timing == DamagePreviewTiming.None;
        if (commit) owner._pending = null;
        if (damage < 1) return null;
        var shares = new List<Share>();
        int incoming = (int)damage;
        int rest = incoming;
        var protection = target.Powers.OfType<TimedProtection>()
            .Where(p => p.Applier is { IsAlive: true, Player: not null })
            .OrderBy(p => p is ExpectoPatronumPower).ThenBy(p => p.Applier!.Player!.NetId);
        foreach (var effect in protection)
        {
            var pets = KaltonTeam.For(effect.Applier!.Player!).Living;
            if (pets.Length == 0) continue;
            int transfer = (int)Math.Min(rest, (long)incoming * effect.Amount / 100);
            if (commit && transfer > 0) Divide(shares, pets, transfer);
            rest -= transfer;
            if (rest == 0) break;
        }
        damage -= incoming - rest;
        if (shares.Count == 0) return null;
        owner._pending = new Distribution(shares, props, dealer, cardSource);
        return owner;
    }

    public override decimal ModifyHpLostBeforeOstyLate(Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? source, DamagePreviewTiming timing)
    {
        if (target != Owner || amount < 1 || Owner.Powers.OfType<Protection>().FirstOrDefault() != this ||
            Owner.GetPower<SustenancePower>() is not { } bond ||
            Team.Living is not { Length: > 0 } pets) return amount;

        // 寄托只接收玩家格挡后的部分。两次分配合并后，每个卡尔顿只受一次伤害。
        if (timing == DamagePreviewTiming.None)
        {
            _pending ??= new Distribution([], props, dealer, source);
            Divide(_pending.Shares, pets, bond.SharedDamage((int)amount));
        }
        return 0;
    }

    public override async Task AfterModifyingHpLostBeforeOsty()
    {
        if (_pending is not { } transfer) return;
        _pending = null;
        var context = new BlockingPlayerChoiceContext();
        bool first = true;
        foreach (var group in transfer.Shares.GroupBy(s => s.Unit))
        {
            if (group.Key.IsDead) continue;
            if (first) CombatAudio.Current?.Share(group.Key.PetOwner);
            first = false;
            await CreatureCmd.Damage(context, new[] { group.Key }, group.Sum(s => s.Damage),
                transfer.Props, transfer.Dealer is { IsAlive: true } ? transfer.Dealer : null,
                transfer.Source, null, ModifyDamageHookType.None);
        }
    }
}
