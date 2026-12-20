using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Scaffolding.Godot;

namespace Morpheus;

[RegisterMonster]
public sealed class Kalton : ModMonsterTemplate
{
    internal static IHoverTip UnitTip => Tip("units");
    internal static IHoverTip SelectionTip => Tip("selection");

    private static HoverTip Tip(string key)
    {
        string id = ModelDb.Monster<Kalton>().Id.Entry;
        var description = new LocString("monsters", id + "." + key);
        description.Add("Slots", KaltonTeam.BaseCapacity);
        return new HoverTip(new LocString("monsters", id + ".name"), description);
    }

    internal const int BaseHp = 10;
    public override int MinInitialHp => BaseHp;
    public override int MaxInitialHp => BaseHp;
    public override bool ShouldFadeAfterDeath => false;
    public override bool HasDeathSfx => false;
    public override float DeathAnimLengthOverride => 1.6f;
    public override bool ShouldShowInCompendium => false;
    public override string CustomVisualsPath => Entry.Root + "/scenes/kalton.tscn";
    public int Count { get; private set; } = 1;
    internal static int HpMultiplier(int count) => count == 1 ? 1 : 2;
    internal static int DamageMultiplier(int count) => 1 << (count - 1);
    public int Multiplier => DamageMultiplier(Count);
    internal int LastAdded { get; private set; }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) =>
        dealer == Creature && props.HasFlag(ValueProp.Move) ? Multiplier : 1;

    internal void Resize(int count, int sequence, bool refill)
    {
        int maxHp = BaseHp * HpMultiplier(count);
        int hp = Creature.CurrentHp + Math.Max(0, maxHp - BaseHp * HpMultiplier(Count));
        Creature.SetMaxHpInternal(maxHp);
        Creature.SetCurrentHpInternal(refill ? Creature.MaxHp : hp);
        // 堆叠状态与生命上限同步切换，重排不触发获得增益的效果。
        var state = Creature.Powers.OfType<KaltonFormPower>().SingleOrDefault();
        if (state == null || Count != count)
        {
            state?.RemoveInternal();
            PowerModel form = count switch
            {
                1 => ModelDb.Power<SingleKaltonPower>(),
                2 => ModelDb.Power<StackedPower>(),
                3 => ModelDb.Power<OverstackedPower>(),
                _ => throw new ArgumentOutOfRangeException(nameof(count))
            };
            form.ToMutable().ApplyInternal(Creature, 1, silent: true);
        }
        Count = count;
        LastAdded = sequence;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        var idle = new MoveState("WAIT_MOVE", _ => Task.CompletedTask);
        idle.FollowUpState = idle;
        return new MonsterMoveStateMachine([idle], idle);
    }

    protected override NCreatureVisuals TryCreateCreatureVisuals()
    {
        var visuals = RitsuGodotNodeFactories.CreateFromScenePath<NCreatureVisuals>(CustomVisualsPath);
        // Spine 主体在形象节点就绪时初始化，重建的形象也要按当前叠数显示。
        visuals.Connect(Node.SignalName.Ready, Callable.From(() => KaltonView.Attach(this, visuals)),
            (uint)GodotObject.ConnectFlags.OneShot);
        return visuals;
    }

    protected override CreatureAnimator SetupCustomCreatureAnimator(MegaSprite controller)
    {
        var idle = new AnimState("idle_loop", isLooping: true);
        var enter = new AnimState("start");
        var attack = new AnimState("attack");
        enter.AddNextState(idle);
        attack.AddNextState(idle);

        var animator = new CreatureAnimator(enter, controller);
        animator.AddAnyState("Idle", idle);
        animator.AddAnyState("Attack", attack);
        animator.AddAnyState("Dead", new AnimState("die"));
        animator.AddAnyState("Revive", enter);
        return animator;
    }
}
