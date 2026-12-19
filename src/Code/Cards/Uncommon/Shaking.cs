namespace Morpheus;

[RegisterCard(typeof(MorpheusCardPool))]
public sealed class Shaking() : DreamCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3), new IntVar("ExtraCards", 2)];
    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

    private sealed record DeathTurn(int Round, CombatSide Side);
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ICombatState, DeathTurn> Deaths = new();
    
    internal static void RememberDeath(STS2RitsuLib.CreatureDiedEvent data)
    {
        if (data.WasRemovalPrevented || data.CombatState is not { } state) return;
        Deaths.AddOrUpdate(state, new DeathTurn(state.RoundNumber, state.CurrentSide));
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        bool died = Deaths.TryGetValue(CombatState!, out var entry) && entry.Round == CombatState!.RoundNumber &&
            entry.Side == CombatState.CurrentSide;
        int draw = DynamicVars.Cards.IntValue + (died ? DynamicVars["ExtraCards"].IntValue : 0);
        await CardPileCmd.Draw(context, draw, Owner);
    }
}
