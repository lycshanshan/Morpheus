using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs.History;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib;

namespace Morpheus;

internal sealed class RunSummary
{
    private sealed class CardCounts(string id)
    {
        public string Id { get; } = id;
        public int Offered { get; set; }
        public int Picked { get; set; }
        public int Copies { get; set; }
        public int Upgraded { get; set; }
    }

    private readonly Dictionary<string, CardCounts> _cards = [];
    private readonly List<ModelChoiceHistoryEntry> _items = [];

    public static Dictionary<string, object?> Build(RunEndedEvent ended, SerializablePlayer player)
    {
        var run = ended.Run;
        var summary = new RunSummary();
        foreach (var point in run.MapPointHistory.SelectMany(act => act))
            summary.AddPoint(point, player.NetId);
        foreach (var card in player.Deck)
        {
            if (summary.CountsFor(card.Id) is not { } counts)
                continue;
            counts.Copies++;
            if (card.CurrentUpgradeLevel > 0)
                counts.Upgraded++;
        }

        return new()
        {
            ["run_id"] = Guid.NewGuid().ToString("N"),
            ["run_mod_version"] = typeof(Entry).Assembly.GetName().Version!.ToString(3),
            ["run_mode"] = run.GameMode.ToString(),
            ["run_custom"] = run.IsCustomGame,
            ["run_players"] = run.Players.Count,
            ["run_ascension"] = run.Ascension,
            ["run_act"] = run.CurrentActIndex + 1,
            ["run_floor"] = run.FloorReached,
            ["run_result"] = ended.IsAbandoned ? "abandoned" : ended.IsVictory ? "victory" : "defeat",
            ["run_cards"] = summary._cards.Values.ToArray(),
            ["run_items"] = summary._items.GroupBy(item => item.choice.Entry)
                .Select(g => new { id = g.Key, taken = g.Count(i => i.wasPicked), skipped = g.Count(i => !i.wasPicked) })
                .ToArray()
        };
    }

    private void AddPoint(MapPointHistoryEntry point, ulong localId)
    {
        var stats = point.PlayerStats.FirstOrDefault(p => p.PlayerId == localId);
        if (stats == null)
            return;

        _items.AddRange(stats.RelicChoices.Where(i => ModelDb.GetByIdOrNull<RelicModel>(i.choice) is MorpheusRelic));
        _items.AddRange(stats.PotionChoices.Where(i => ModelDb.GetByIdOrNull<PotionModel>(i.choice) is MorpheusPotion));

        // 同一地图点的选牌记录共用一个列表，混合房间无法区分事件选牌和战斗奖励。
        if (point.Rooms.Count == 0 || point.Rooms.Any(r => !r.RoomType.IsCombatRoom()))
            return;

        foreach (var choice in stats.CardChoices)
        {
            if (CountsFor(choice.Card.Id) is not { } counts)
                continue;
            counts.Offered++;
            if (choice.wasPicked)
                counts.Picked++;
        }
    }

    private CardCounts? CountsFor(ModelId? id)
    {
        if (id == null || ModelDb.GetByIdOrNull<CardModel>(id) is not DreamCard)
            return null;
        if (!_cards.TryGetValue(id.Entry, out var counts))
            _cards[id.Entry] = counts = new CardCounts(id.Entry);
        return counts;
    }
}
