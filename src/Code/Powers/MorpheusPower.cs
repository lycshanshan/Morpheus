namespace Morpheus;

public abstract class MorpheusPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomIconPath => $"{Entry.Root}/images/powers/{GetType().Name}.png";
    public override string CustomBigIconPath => $"{Entry.Root}/images/powers/large/{GetType().Name}.png";
    public override MegaCrit.Sts2.Core.Localization.LocString Description
    {
        get
        {
            var description = base.Description;
            DynamicVars.AddTo(description);
            return description;
        }
    }

    protected KaltonTeam Team => KaltonTeam.For(Owner.Player!);
}
