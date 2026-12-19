using MegaCrit.Sts2.Core.Entities.Relics;

namespace Morpheus;

[RegisterRelic(typeof(MorpheusRelicPool))]
public sealed class FloatingPlushie : MorpheusRelic
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Splash", 2)];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [Kalton.UnitTip];
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    private bool _used;

    public override Task BeforeCombatStart()
    {
        _used = false;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override async Task AfterDeath(PlayerChoiceContext context, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
    {
        if (_used || wasRemovalPrevented || creature.PetOwner != Owner || creature.Monster is not Kalton) return;
        _used = true;
        Status = RelicStatus.Disabled;
        Flash();
        await CreatureCmd.Damage(context, Owner.Creature.CombatState!.HittableEnemies.ToArray(),
            DynamicVars["Splash"].IntValue, ValueProp.Unpowered, Owner.Creature, null, null);
    }
}
