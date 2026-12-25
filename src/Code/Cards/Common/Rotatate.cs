namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Rotatate() : DreamCard(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<SleepPower>(2), new CardsVar(1)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<SleepPower>();
            if (!IsUpgraded) yield return HoverTipFactory.FromCard<MegaCrit.Sts2.Core.Models.Cards.Dazed>();
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await Sleep(context, play.Target!, DynamicVars["SleepPower"].IntValue);
        if (IsUpgraded) return;
        for (int i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            var dazed = CombatState!.CreateCard<MegaCrit.Sts2.Core.Models.Cards.Dazed>(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(dazed, PileType.Discard, Owner);
        }
    }
}
