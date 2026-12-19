namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Cocoon() : DreamCard(2, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10, ValueProp.Move), new HealVar(1)];

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
        DynamicVars.Heal.UpgradeValueBy(1);
    }

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Block(play, DynamicVars.Block.IntValue);
        await Gain<CocoonPower>(context, DynamicVars.Heal.IntValue);
    }
}
