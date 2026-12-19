using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;

namespace Morpheus;

// 原版出牌队列仍负责能量、回手、取消及重放。附加目标只随对应的出牌提交。
public sealed class KaltonPlay : INetAction
{
    public NetCombatCard Card;
    public ModelId Model = null!;
    public uint? Target;
    public uint? Companion;

    public void Serialize(PacketWriter writer)
    {
        writer.Write(Card);
        writer.WriteModelEntry(Model);
        writer.WriteUInt(Target ?? uint.MaxValue, 32);
        writer.WriteUInt(Companion ?? uint.MaxValue, 32);
    }

    public void Deserialize(PacketReader reader)
    {
        Card = reader.Read<NetCombatCard>();
        Model = reader.ReadModelIdAssumingType<CardModel>();
        uint target = reader.ReadUInt();
        uint companion = reader.ReadUInt();
        Target = target == uint.MaxValue ? null : target;
        Companion = companion == uint.MaxValue ? null : companion;
    }

    public GameAction ToGameAction(Player player)
    {
        var action = new PlayCardAction(player, Card, Model, Target);
        KaltonActions.Bind(action, this);
        return action;
    }
}
