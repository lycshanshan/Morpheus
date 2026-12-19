namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Somniloquy() : DreamCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7, ValueProp.Move), new PowerVar<BadDreamPower>(5)];

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["BadDreamPower"].UpgradeValueBy(3);
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Ethereal];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Hit(context, play, DynamicVars.Damage.IntValue);
        await BadDream(context, play.Target!, DynamicVars["BadDreamPower"].IntValue);
    }
}
