namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class ShiftBlame() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BadDreamPower>(4)];
    protected override void OnUpgrade() => DynamicVars["BadDreamPower"].UpgradeValueBy(2);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromPower<BadDreamPower>(), HoverTipFactory.FromPower<AwarenessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target!.Monster!.IntendsToAttack)
            await BadDream(context, play.Target, DynamicVars["BadDreamPower"].IntValue);
    }
}
