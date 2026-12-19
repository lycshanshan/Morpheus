namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Oblivion() : DreamCard(0, CardType.Skill, CardRarity.Token, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(9, ValueProp.Move)];
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(5);

    public override string Title => IsUpgraded ? "Oblivionis" : "";

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Block(play, DynamicVars.Block.IntValue);
    }
}
