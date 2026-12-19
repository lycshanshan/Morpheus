namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class LucidDream() : DreamCard(3, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<SleepPower>(3), new HealVar(3), new IntVar("Percent", 20)];

    protected override void OnUpgrade()
    {
        DynamicVars.Heal.UpgradeValueBy(1);
        DynamicVars["Percent"].UpgradeValueBy(5);
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<SleepPower>(), HoverTipFactory.FromPower<BadDreamPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        foreach (var unit in CombatState!.Creatures.Where(c => c.IsAlive && (!c.IsEnemy || c.IsHittable)).ToArray())
        {
            await Sleep(context, unit, DynamicVars["SleepPower"].IntValue);
            if (unit.IsEnemy)
                await PowerCmd.Apply<LucidAnguishPower>(context, unit, DynamicVars["Percent"].IntValue,
                    Owner.Creature, this);
            else
                await PowerCmd.Apply<InLucidDreamPower>(context, unit, DynamicVars.Heal.IntValue, Owner.Creature, this);
        }
    }
}
