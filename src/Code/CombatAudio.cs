using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using STS2RitsuLib;
using STS2RitsuLib.Audio;
using STS2RitsuLib.Scaffolding.Characters;

namespace Morpheus;

internal sealed class CombatAudio
{
    private const string Root = Entry.Root + "/audio/";
    private const string Events = "event:/sfx/morpheus/";
    private static readonly CharacterAudioAssetSet Character = new(
        AttackSfx: Events + "attack", CastSfx: Events + "cast", DeathSfx: Events + "death");
    private static readonly AudioRoutingOptions Speech = new()
    {
        Channel = "Morpheus.voice", ChannelMode = AudioChannelMode.KeepExisting
    };

    private static float _master = -1;
    private static MapLocation? _loadedRoom;
    private static bool _goodNight;
    internal static CombatAudio? Current { get; private set; }

    private readonly Dictionary<CardModel, PlaySounds> _plays = new();
    private readonly HashSet<Creature> _silentDeaths = [];
    private readonly HashSet<string> _spoken = [];
    private long _nextVoice;
    private long _lastStrike;
    private long _lastSacrifice;

    private sealed class PlaySounds(CardPlay play)
    {
        public bool Manual => !play.IsAutoPlay && play.IsFirstInSeries;
        public bool Sleep;
        public bool EnemySlept;
        public bool Nightmare;
        public bool TearSoul;
        public bool Command;
    }

    internal static CharacterAudioAssetSet CharacterSounds
    {
        get
        {
            // 虚拟事件在播放时采样音效总线，主音量单独计入事件增益。
            if (Current != null) RegisterCharacterSounds(SaveManager.Instance.SettingsSave.VolumeMaster);
            return Character;
        }
    }

    private static void RegisterCharacterSounds(float master)
    {
        if (_master == master) return;
        _master = master;
        foreach (string name in new[] { "attack", "cast", "death" })
            VirtualFmodEventRegistry.RegisterOneShot(Events + name, $"{Root}sfx/{name}.ogg", volume: master * master);
    }

    internal static void Register()
    {
        RegisterCharacterSounds(1f);
        RitsuLibFramework.SubscribeLifecycle<RunLoadedEvent>(e => _loadedRoom = e.RunState.MapLocation, replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<RunStartedEvent>(_ => _loadedRoom = null, replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<CombatStartingEvent>(Begin, replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<CombatEndedEvent>(_ => Current = null, replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<CardPlayingEvent>(e =>
        {
            if (Current != null && e.CardPlay.Card is DreamCard card)
                Current._plays[card] = new PlaySounds(e.CardPlay);
        }, replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<CardPlayedEvent>(e => Current?._plays.Remove(e.CardPlay.Card), replayCurrentState: false);
        RitsuLibFramework.SubscribeLifecycle<CreatureDiedEvent>(e => Current?.Death(e), replayCurrentState: false);
    }

    private static void Begin(CombatStartingEvent data)
    {
        Current = null;
        bool resumed = _loadedRoom == data.RunState.MapLocation;
        _loadedRoom = null;
        if (NonInteractiveMode.IsActive || data.CombatState is not { } state ||
            RunManager.Instance.NetService.Type == NetGameType.Replay ||
            !state.Players.Any(p => p.Character is MorpheusCharacter)) return;

        Current = new CombatAudio();
        RegisterCharacterSounds(SaveManager.Instance.SettingsSave.VolumeMaster);
        if (!resumed && state.Encounter?.RoomType is RoomType.Elite or RoomType.Boss)
            Current.Say(LocalContext.GetMe(state), "opening");
    }

    private static bool Play(string clip, float gain, int cooldown = 0, bool voice = false)
    {
        if (CombatManager.Instance.IsOverOrEnding || NCombatRoom.Instance is not { } room) return false;
        var settings = SaveManager.Instance.SettingsSave;
        float volume = settings.VolumeMaster * settings.VolumeSfx;
        if (volume <= 0) return false;
        var result = GameAudioService.Shared.PlayOneShot(AudioSource.ResourceFile(
            $"{Root}{(voice ? "voice" : "sfx")}/{clip}.ogg"), new AudioPlaybackOptions
        {
            Scope = AudioLifecycleScope.Combat,
            Volume = volume * volume * gain,
            CooldownMs = cooldown,
            DebugName = "Morpheus." + clip,
            Routing = voice ? Speech : null
        });
        // 最长语音为 2.58 秒。自然播完后释放文件实例和独占通道，战斗结束时由框架提前清理。
        if (result.Handle is { } handle)
            room.GetTree().CreateTimer(3, ignoreTimeScale: true).Timeout += () => handle.TryRelease();
        return result.Succeeded;
    }

    private bool Say(Player? player, string line)
    {
        if (player?.Character is not MorpheusCharacter || !LocalContext.IsMe(player) || player.Creature.IsDead ||
            _spoken.Count >= 2 || Environment.TickCount64 < _nextVoice) return false;
        string occasion = line is "good_night" or "close_eyes" ? "sleep" : line;
        if (_spoken.Contains(occasion) || !Play(line, 1f, voice: true)) return false;
        _spoken.Add(occasion);
        _nextVoice = Environment.TickCount64 + 10_000;
        return true;
    }

    internal void Sleep(Creature target, Creature source, CardModel? card)
    {
        if (card == null || !_plays.TryGetValue(card, out var play))
        {
            Play("sleep", .8f, 320);
            return;
        }
        if (!play.Sleep) Play("sleep", .8f);
        play.Sleep = true;
        // 群体沉睡可能先处理友方，台词等第一名敌人入睡时再触发。
        if (!play.Manual || !target.IsEnemy || play.EnemySlept) return;
        play.EnemySlept = true;
        if (Say(source.Player, _goodNight ? "good_night" : "close_eyes")) _goodNight = !_goodNight;
    }

    internal void Nightmare(CardModel? card)
    {
        if (card != null && _plays.TryGetValue(card, out var play))
        {
            if (play.Nightmare) return;
            play.Nightmare = true;
        }
        Play("nightmare", .85f, 300);
    }

    internal void Startle(Player? applier)
    {
        Play("startle", 1f, 180);
        Say(applier, "laugh");
    }

    internal void TearSoul(CardModel card)
    {
        if (!_plays.TryGetValue(card, out var play) || !play.Manual || play.TearSoul) return;
        play.TearSoul = true;
        Play("tear_soul", .85f);
    }

    private static float Gain(Player? owner) => LocalContext.IsMe(owner) ? 1f : .55f;

    internal void Share(Player? owner) => Play("share", Gain(owner));

    internal void Summon(Player owner) => Play("summon", Gain(owner), 250);

    private bool FirstCommand(CardPlay play)
    {
        if (!_plays.TryGetValue(play.Card, out var sounds) || sounds.Command) return false;
        sounds.Command = true;
        return true;
    }

    internal void Strike(Player owner, CardPlay? play)
    {
        if (play is { Card: Frolic or SpectralWhispers, IsAutoPlay: false, IsFirstInSeries: true } &&
            FirstCommand(play) && KaltonTeam.For(owner).Living.Length >= 2)
            Say(owner, "charge");
        long now = Environment.TickCount64;
        Play("strike", Gain(owner) * (now - _lastStrike < 650 ? .55f : 1f), 90);
        _lastStrike = now;
    }

    internal void Sacrifice(Player owner, Kalton unit, CardPlay play)
    {
        _silentDeaths.Add(unit.Creature);
        if (play.Card is SweetDreamNeverEnds && FirstCommand(play)) Say(owner, "strings");
        long now = Environment.TickCount64;
        Play("sacrifice", Gain(owner) * (now - _lastSacrifice < 750 ? .45f : .9f), 130);
        _lastSacrifice = now;
    }

    internal void Rebirth(Player owner, Kalton unit)
    {
        if (unit.Creature.IsDead) _silentDeaths.Add(unit.Creature);
        Play("rebirth", Gain(owner), 350);
    }

    private void Death(CreatureDiedEvent data)
    {
        var unit = data.Creature;
        if (unit.Monster is not Kalton || _silentDeaths.Remove(unit) || data.WasRemovalPrevented) return;
        Play("fall", Gain(unit.PetOwner), 180);
    }
}
