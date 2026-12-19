using Godot;

namespace Morpheus;

public sealed class MorpheusPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => Entry.Id;
    public override Color LabOutlineColor => MorpheusCharacter.Teal;
    public override string BigEnergyIconPath => Entry.Root + "/images/energy_big.png";
    public override string TextEnergyIconPath => Entry.Root + "/images/energy_text.png";
}
