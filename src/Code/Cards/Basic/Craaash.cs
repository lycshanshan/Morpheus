namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
[RegisterCharacterStarterCard(typeof(MorpheusCharacter), 1, Order = 40)]
[RegisterArchaicToothTranscendence(typeof(SpectralWhispers))]
public sealed class Craaash() : BasicCard(0, CardType.Attack, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("KaltonDamage", 6)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [Kalton.UnitTip];

    protected override bool IsPlayable => KaltonTeam.For(Owner).Living.Length > 0;

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var team = KaltonTeam.For(Owner);
        return team.Strike(context, team.RandomMember(), play.Target, DynamicVars["KaltonDamage"].IntValue, play);
    }

    protected override void OnUpgrade() => DynamicVars["KaltonDamage"].UpgradeValueBy(3);
}
