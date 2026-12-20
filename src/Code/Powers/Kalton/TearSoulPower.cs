using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Localization;

namespace Morpheus;

[RegisterPower]
public sealed class TearSoulPower : MorpheusPower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("OnDeath", 0)];

    public override Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power == this)
        {
            DynamicVars["OnDeath"].BaseValue = 2 * Amount;
            if (amount > 0 && cardSource != null) CombatAudio.Current?.TearSoul(cardSource);
        }
        return Task.CompletedTask;
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromPower<WeakPower>()];

    public override async Task BeforeSideTurnEndVeryEarly(PlayerChoiceContext context, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || Applier?.Player is not { } player || !participants.Contains(Applier)) return;
        int count = Amount;
        var enemy = Owner;
        Flash();
        await Cmd.CustomScaledWait(.08f, .24f);
        await PowerCmd.Remove(this);
        if (enemy.IsAlive)
            await PowerCmd.Apply<WeakPower>(context, enemy, count, player.Creature, null);
        await Summon(context, player, count);
    }

    public override async Task AfterDeath(PlayerChoiceContext context, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (creature != Owner || wasRemovalPrevented || Applier?.Player is not { } player) return;
        int count = Amount;
        await PowerCmd.Remove(this);
        await Summon(context, player, count * 2);
    }

    private async Task Summon(PlayerChoiceContext context, Player player, int amount)
    {
        int overflow = await KaltonTeam.For(player).Summon(context, amount);
        if (overflow > 0 && LocalContext.IsMe(player))
            ThinkCmd.Play(new LocString("powers", Id.Entry + ".full"), player.Creature, 1.6);
    }
}
