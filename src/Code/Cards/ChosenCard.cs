namespace Morpheus;

public abstract class ChosenCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : DreamCard(cost, type, rarity, target)
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [Kalton.SelectionTip];

    internal Kalton? Locked { get; set; }
    internal Kalton? Choice => Team.Selected ?? Team.Default(this is DisfigurementRecomb);
    internal bool Accepts(Kalton unit) => Team.Living.Contains(unit) && (this is not DisfigurementRecomb ||
        (unit.Count > 1 && (IsUpgraded || Team.Living.Length < Team.Capacity)));
    protected override bool IsPlayable => (Locked ?? Choice) is { } unit && Accepts(unit);

    protected sealed override Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var unit = play.IsAutoPlay ? Team.Default(this is DisfigurementRecomb) : Locked;
        return unit != null && Accepts(unit) ? Use(context, play, unit) : Task.CompletedTask;
    }

    protected abstract Task Use(PlayerChoiceContext context, CardPlay play, Kalton unit);
}
