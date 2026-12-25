using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Godot;

namespace Morpheus;

[RegisterCharacter]
public sealed class MorpheusCharacter : ModCharacterTemplate<MorpheusCardPool, MorpheusRelicPool, MorpheusPotionPool>
{
    private const string Scenes = Entry.Root + "/scenes";
    private const string Images = Entry.Root + "/images";
    public static readonly Color Teal = new("57c9bd");
    public static readonly Color Midnight = new("102b43");

    public override Color NameColor => Teal;
    public override Color MapDrawingColor => Teal;
    public override Color EnergyLabelOutlineColor => Midnight;
    public override CharacterGender Gender => CharacterGender.Feminine;
    protected override IEnumerable<string> ExtraAssetPaths => [$"{Scenes}/kalton.tscn"];
    public override int StartingHp => 72;
    public override int StartingGold => 99;
    public override bool RequiresEpochAndTimeline => false;
    public override string PlaceholderCharacterId => "ironclad";

    public override CharacterAssetProfile AssetProfile => new(
        Audio: CombatAudio.CharacterSounds,
        Scenes: new CharacterSceneAssetSet(
            VisualsPath: $"{Scenes}/battle.tscn",
            EnergyCounterPath: $"{Scenes}/energy.tscn",
            MerchantAnimPath: $"{Scenes}/merchant.tscn",
            RestSiteAnimPath: $"{Scenes}/rest.tscn"),
        Ui: new CharacterUiAssetSet(
            IconPath: $"{Scenes}/portrait.tscn",
            IconTexturePath: $"{Images}/avatar.png",
            IconOutlineTexturePath: $"{Images}/outline.png",
            CharacterSelectBgPath: $"{Scenes}/select.tscn",
            CharacterSelectIconPath: $"{Images}/select.png",
            CharacterSelectLockedIconPath: $"{Images}/select.png",
            CharacterSelectTransitionPath: $"{Entry.Root}/materials/transition.tres",
            MapMarkerPath: $"{Images}/map.png"));

    // 普攻和技能的原始命中事件都在第 16 帧（30 帧每秒）。
    public override float AttackAnimDelay => 16f / 30;
    public override float CastAnimDelay => 16f / 30;

    protected override NCreatureVisuals? TryCreateCreatureVisuals() =>
        RitsuGodotNodeFactories.CreateFromScenePath<NCreatureVisuals>($"{Scenes}/battle.tscn");

    protected override CreatureAnimator SetupCustomCreatureAnimator(MegaSprite controller)
    {
        var idle = new AnimState("idle_loop", isLooping: true);
        var enter = new AnimState("start");
        var attack = new AnimState("attack");
        var cast = new AnimState("cast");
        enter.AddNextState(idle);
        attack.AddNextState(idle);
        cast.AddNextState(idle);

        var animator = new CreatureAnimator(enter, controller);
        animator.AddAnyState("Idle", idle);
        animator.AddAnyState("Relaxed", idle);
        animator.AddAnyState("Attack", attack);
        animator.AddAnyState("Cast", cast);
        animator.AddAnyState("Dead", new AnimState("die"));
        animator.AddAnyState("Revive", enter);
        return animator;
    }

    public override List<string> GetArchitectAttackVfx() =>
        ["vfx/vfx_attack_slash", "vfx/vfx_attack_blunt", "vfx/vfx_bloody_impact"];
}
