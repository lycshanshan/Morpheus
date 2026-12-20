using Godot;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Morpheus;

public partial class KaltonView : Node2D
{
    private Kalton _unit = null!;
    private NCreature _body = null!;
    private NCreature _owner = null!;
    private KaltonTeam _team = null!;
    private Node2D _stack = null!;
    private Sprite2D _shadow = null!;
    private readonly List<MegaSprite> _members = new(3);
    private bool _syncMotion;
    private NIntent? _intent;
    private bool _local;
    private bool _multiplayer;
    private int _focus;
    private int _attack;
    private int _count;
    private float _scale;
    private float _angle;
    private static readonly Color Gold = new("ffe19b");
    private static readonly Color Teal = new("77ebdc");

    internal static void ClearBattlefield(STS2RitsuLib.CombatVictoryEvent _)
    {
        if (NCombatRoom.Instance is not { } room) return;
        // 死亡动画中的单位已退出战斗列表，胜利时也要释放。
        foreach (var body in room.RemovingCreatureNodes.Where(n => n.Entity.Monster is Kalton).ToArray())
            Release(body);
        foreach (var body in room.CreatureNodes.Where(n => n.Entity.Monster is Kalton).ToArray())
            Dismiss(room, body);
    }

    internal static void Dismiss(NCombatRoom room, NCreature body)
    {
        body.SetIsInteractable(false, true);
        room.RemoveCreatureNode(body);
        Release(body);
    }

    private static void Release(NCreature body)
    {
        body.Hide();
        // 同帧召唤后立即退场时，原版血条还有一次延迟布局。
        body.GetTree().Connect(SceneTree.SignalName.ProcessFrame,
            Callable.From(() => body.QueueFreeSafely()), (uint)GodotObject.ConnectFlags.OneShot);
    }

    internal static void Attach(Kalton unit, NCreatureVisuals visuals)
    {
        if (visuals.GetParent() is not NCreature body || body.Entity.PetOwner is not { } player ||
            NCombatRoom.Instance is not { } room || room.GetCreatureNode(body.Entity) != body) return;
        var view = new KaltonView
        {
            Name = "KaltonStatus",
            _unit = unit,
            _body = body,
            _stack = visuals.GetNode<Node2D>("Stack"),
            _shadow = visuals.GetNode<Sprite2D>("Shadow"),
            _owner = room.GetCreatureNode(player.Creature)!,
            _team = KaltonTeam.For(player),
            _local = LocalContext.IsMe(player),
            _multiplayer = player.RunState.Players.Count > 1
        };
        view._members.Add(visuals.SpineBody!);
        body.AddChild(view);
        view.SetProcessInput(view._local);
    }

    public override void _EnterTree()
    {
        _team.EnterStage(_unit);
        _members[0].ConnectAnimationStarted(Callable.From<GodotObject, GodotObject, GodotObject>(OnMotionStarted));
    }

    public override void _ExitTree()
    {
        _members[0].DisconnectAnimationStarted(Callable.From<GodotObject, GodotObject, GodotObject>(OnMotionStarted));
        _team.LeaveStage(_unit);
    }

    private void OnMotionStarted(GodotObject sprite, GodotObject state, GodotObject entry) => _syncMotion = true;

    public override void _Input(InputEvent input)
    {
        if (input is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click ||
            !IsVisibleInTree() || NPlayerHand.Instance?.InCardPlay == true || _unit.Creature.IsDead) return;
        var box = _body.Hitbox;
        if (!new Rect2(Vector2.Zero, box.Size).HasPoint(box.GetGlobalTransformWithCanvas().AffineInverse() * click.Position)) return;
        var hovered = GetViewport().GuiGetHoveredControl();
        if (hovered != null && !_body.IsAncestorOf(hovered) && hovered != _body) return;
        _team.Toggle(_unit);
        GetViewport().SetInputAsHandled();
    }

    public override void _Process(double delta)
    {
        if (!IsInstanceValid(_owner)) return;
        var units = _team.OnStage;
        var (offset, size) = Formation(units.IndexOf(_unit), units.Count);
        _body.Position = _owner.Position + offset;
        if (_count != _unit.Count || _scale != size) Resize(size);
        if (_syncMotion) SyncMotion();
        Orbit((float)delta);
        if (_unit.Creature.IsDead)
        {
            SetFocus(0);
            FadeOut();
            return;
        }
        SetFocus(_local ? _team.FocusOf(_unit) : 0);
        UpdateAttack();
    }

    private (Vector2 Offset, float Size) Formation(int slot, int total)
    {
        if (_multiplayer)
        {
            // 联机时本机队伍靠近战场，队友的卡尔顿收在各自主人的后方。
            if (!_local)
                return (new Vector2((slot % 4 - (Math.Min(4, total) - 1) / 2f) * 91, -239 - slot / 4 * 130), .51f);
            int frontColumns = total > 6 ? 4 : 3;
            float spacing = frontColumns == 4 ? 132 : 155;
            return (new Vector2(188 + slot % frontColumns * spacing, 2 - slot / frontColumns * 231), frontColumns == 4 ? .74f : .88f);
        }

        // 常规四位按左右两翼排开，扩容后向上增加横排。
        if (slot < 4)
        {
            int flank = slot - Math.Min(total / 2, 2);
            int pos = flank >= 0 ? flank + 1 : flank;
            float x = Math.Sign(pos) * (Math.Abs(pos) == 1 ? 209 : 382);
            return (new Vector2(x, Math.Abs(pos) == 1 ? 8 : -50), total > 4 ? .92f : 1f);
        }
        int rows = (total - 5) / 6 + 1;
        int row = (slot - 4) / 6;
        int columns = Math.Min(6, total - 4 - row * 6);
        float rearX = ((slot - 4) % 6 - (columns - 1) / 2f) * 146;
        float rearY = rows == 1 ? -299 - Math.Abs(rearX) * .12f : -270 - row * 400f / rows;
        return (new Vector2(rearX, rearY), rows == 1 ? .86f : 1.35f / rows);
    }

    private void Resize(float size)
    {
        _scale = size;
        _count = _unit.Count;
        float scale = size * (_count switch { 1 => 1.24f, 2 => .94f, _ => .82f });
        _stack.Scale = Vector2.One * scale;
        _stack.Position = new Vector2(0, -(_count switch { 1 => 0, 2 => 32, _ => 53 }) * scale);
        if (_members.Count != _count) ResizeStack();
        _shadow.Scale = new Vector2(.60f, .62f) * size;

        // 原版受击框、血条、能力栏和瞄准标记共用整叠的边界。
        var visuals = _body.Visuals;
        float height = (_count switch { 1 => 122, 2 => 186, _ => 228 }) * scale;
        float width = (_count == 1 ? 110 : 142) * size;
        visuals.Bounds.Position = new Vector2(-width / 2, -height);
        visuals.Bounds.Size = new Vector2(width, height + 1);
        visuals.IntentPosition.Position = new Vector2(0, -height - 39);
        visuals.GetNode<Marker2D>("CenterPos").Position = new Vector2(0, -height / 2);
        visuals.GetNode<Marker2D>("TalkPos").Position = new Vector2(0, -height - 12);
        _body.SetScaleAndHue(1, 0);
        QueueRedraw();
    }

    private void ResizeStack()
    {
        while (_members.Count > _count)
        {
            var node = (Node2D)_members[^1].BoundObject;
            _members.RemoveAt(_members.Count - 1);
            node.Hide();
            node.QueueFree();
        }
        while (_members.Count < _count)
        {
            var member = new MegaSprite(ClassDB.Instantiate(MegaSprite.spineClassName));
            var node = (Node2D)member.BoundObject;
            node.Scale = ((Node2D)_members[0].BoundObject).Scale;
            member.SetSkeletonDataRes(_members[0].GetSkeleton()!.GetData());
            _stack.AddChild(node);
            _members.Add(member);
        }
        if (_count == 1) ((Node2D)_members[0].BoundObject).Position = Vector2.Zero;
        _syncMotion = true;
    }

    private void SyncMotion()
    {
        _syncMotion = false;
        if (_count == 1) return;
        using var lead = _members[0].GetAnimationState().GetCurrent(0);
        if (lead == null) return;
        string animation = lead.GetAnimationName();
        // 原版会随机调整循环速度。堆叠后统一速度，保持二叠的四分之一周期相位差。
        float time = lead.GetTrackTime();
        if (animation == "idle_loop")
        {
            lead.SetTimeScale(1);
            if (_count == 2) time += lead.GetAnimationEnd() / 4;
        }
        for (int i = 1; i < _count; i++)
        {
            var state = _members[i].TryGetAnimationState();
            if (state == null)
            {
                _syncMotion = true;
                continue;
            }
            state.SetAnimation(animation, lead.IsLoop());
            using var track = state.GetCurrent(0);
            track!.SetTrackTime(time);
        }
    }

    private void Orbit(float delta)
    {
        if (_count == 1) return;
        // 各自以脚底为原点，沿椭圆或三角轨道运动，由 Stack 按纵坐标排序。
        var radius = _count == 2 ? new Vector2(42, 32) : new Vector2(56, 52);
        if (_unit.Creature.IsAlive)
            _angle = (_angle + delta * Mathf.Tau / (_count == 2 ? 1.6f : 1.5f)) % Mathf.Tau;
        for (int i = 0; i < _count; i++)
            ((Node2D)_members[i].BoundObject).Position = Vector2.FromAngle(_angle + i * Mathf.Tau / _count) * radius;
    }

    private void FadeOut()
    {
        if (IsInstanceValid(_intent)) _intent!.Hide();
        using var track = _members[0].GetAnimationState().GetCurrent(0);
        if (track?.GetAnimationName() != "die") return;
        float progress = track.GetTrackTime() / track.GetAnimationEnd();
        float alpha = 1 - Mathf.SmoothStep(.54f, .98f, progress);
        _stack.Modulate = _shadow.Modulate = new Color(1, 1, 1, alpha);
        if (alpha <= 0)
        {
            _team.OnStage.Remove(_unit);
            Hide();
            SetProcess(false);
        }
    }

    private void UpdateAttack()
    {
        int attack = _owner.Entity.GetPowerAmount<ConductorPower>();
        if (_attack == attack && (_intent == null || IsInstanceValid(_intent))) return;
        _attack = attack;
        if (attack <= 0)
        {
            if (IsInstanceValid(_intent)) _intent!.QueueFree();
            _intent = null;
            return;
        }
        if (!IsInstanceValid(_intent))
        {
            _intent = NIntent.Create(0);
            _body.IntentContainer.AddChild(_intent);
        }
        _body.IntentContainer.Modulate = Colors.White;
        _intent.UpdateIntent(new KaltonAttackIntent(attack), _unit.Creature.CombatState!.HittableEnemies, _unit.Creature);
    }

    private void SetFocus(int focus)
    {
        if (_focus == focus) return;
        _focus = focus;
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_focus == 0) return;
        var accent = _focus == 2 ? Gold : Teal;
        DrawSetTransform(new Vector2(0, -7), 0, new Vector2(_count == 1 ? 1 : 1.32f, .24f) * _scale);
        DrawArc(Vector2.Zero, 52, 0, Mathf.Tau, 52, accent, _focus == 2 ? 8 : 5, true);
        DrawSetTransform(new Vector2(0, -7), 0, new Vector2(_count == 1 ? 1 : 1.25f, 1) * _scale);
        DrawColoredPolygon([new(-69, -9), new(-69, 9), new(-56, 0)], accent);
        DrawColoredPolygon([new(69, -9), new(69, 9), new(56, 0)], accent);
    }

    private sealed class KaltonAttackIntent(int attack) : SingleAttackIntent(attack)
    {
        public override int GetTotalDamage(IEnumerable<Creature> targets, Creature owner)
        {
            if (owner.IsDead || owner.CombatState == null) return 0;
            // 只有一个候选目标时才能预览该敌人的受伤倍率。意图刷新不抽取随机目标。
            var enemies = owner.CombatState.HittableEnemies;
            var enemy = enemies.Count == 1 ? enemies[0] : null;
            return (int)Hook.ModifyDamage(owner.PetOwner!.RunState, owner.CombatState, enemy, owner, DamageCalc!(),
                ValueProp.Move, null, null, ModifyDamageHookType.All, CardPreviewMode.None, out _);
        }

        protected override LocString GetIntentDescription(IEnumerable<Creature> targets, Creature owner)
        {
            var line = new LocString("monsters", owner.Monster!.Id.Entry + ".attack");
            line.Add("Damage", GetTotalDamage(targets, owner));
            return line;
        }
    }
}
