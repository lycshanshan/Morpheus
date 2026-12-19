namespace Morpheus;

[RegisterPower]
public sealed class EquivalentSubstitutionPower : MorpheusPower
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new IntVar("Upgraded", 0), new IntVar("Regular", 0)];
    private int Upgraded => DynamicVars["Upgraded"].IntValue;
    protected override string SmartDescriptionLocKey => Upgraded == 0 ? base.SmartDescriptionLocKey
        : Id.Entry + (Upgraded == Amount ? ".upgradedSmartDescription" : ".mixedSmartDescription");

    public override Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power,
        decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power != this) return Task.CompletedTask;
        // 同一名盟友同时收到普通与升级版各自贡献的灵魂。
        int added = amount > 0 && cardSource is EquivalentSubstitution { IsUpgraded: true } ? (int)amount : 0;
        DynamicVars["Upgraded"].BaseValue = Math.Clamp(Upgraded + added, 0, Math.Max(0, Amount));
        DynamicVars["Regular"].BaseValue = Amount - Upgraded;
        return Task.CompletedTask;
    }

    internal async Task GiveSouls(Player ally)
    {
        var souls = MegaCrit.Sts2.Core.Models.Cards.Soul.Create(ally, Amount, CombatState).ToArray();
        foreach (var card in souls.Take(Upgraded)) CardCmd.Upgrade(card);
        await CardPileCmd.AddGeneratedCardsToCombat(souls, PileType.Draw, ally, CardPilePosition.Random);
    }
}
