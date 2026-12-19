using Godot;
using STS2RitsuLib.Utils;

namespace Morpheus;

public sealed class MorpheusCardPool : TypeListCardPoolModel
{
    private static readonly Material Frame = MaterialUtils.CreateReplaceHueShaderMaterial(.18f, .65f, .60f);
    public override string Title => Entry.Id;
    public override string EnergyColorName => Entry.Id;
    public override Color DeckEntryCardColor => MorpheusCharacter.Teal;
    public override Color EnergyOutlineColor => MorpheusCharacter.Midnight;
    public override Material PoolFrameMaterial => Frame;
    public override bool IsColorless => false;
    public override string BigEnergyIconPath => Entry.Root + "/images/energy_big.png";
    public override string TextEnergyIconPath => Entry.Root + "/images/energy_text.png";
}
