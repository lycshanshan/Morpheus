namespace Morpheus;

public abstract class DreamCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : ModCardTemplate(cost, type, rarity, target)
{
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"{Entry.Root}/images/cards/{GetType().Name}.png",
        PortraitMaterialPath: Entry.Root + "/materials/portrait.tres");

    protected KaltonTeam Team => KaltonTeam.For(Owner);
    protected Task Gain<T>(PlayerChoiceContext context, int amount) where T : PowerModel =>
        PowerCmd.Apply<T>(context, Owner.Creature, amount, Owner.Creature, this);

    protected Task Sleep(PlayerChoiceContext context, Creature target, int amount) =>
        Dream.Sleep(context, target, amount, Owner.Creature, this);

    protected Task BadDream(PlayerChoiceContext context, Creature target, int amount) =>
        Dream.Nightmare(context, target, amount, Owner.Creature, this);

    protected Task Block(CardPlay play, int amount) =>
        CreatureCmd.GainBlock(Owner.Creature, amount, ValueProp.Move, play);

    protected int EarlierPlays(bool wholeTeam) =>
        CombatManager.Instance.History.Entries
            .OfType<MegaCrit.Sts2.Core.Combat.History.Entries.CardPlayFinishedEntry>()
            .Count(e => e.HappenedThisTurn(CombatState) && (wholeTeam || e.CardPlay.Card.Owner == Owner));

    protected Task Hit(PlayerChoiceContext context, CardPlay play, int damage, int hits = 1) =>
        DamageCmd.Attack(damage).WithHitCount(hits).FromCard(this, play).Targeting(play.Target!)
            .WithHitFx("vfx/vfx_attack_slash").Execute(context);
}
