using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.GameActions;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using STS2RitsuLib.Patching.Models;
using STS2RitsuLib.Patching.Core;

namespace Morpheus;

internal static class KaltonActions
{
    private static readonly ConditionalWeakTable<PlayCardAction, KaltonPlay> Choices = new();
    internal static void Bind(PlayCardAction action, KaltonPlay entry) => Choices.AddOrUpdate(action, entry);

    public static void Register(ModPatcher patcher)
    {
        patcher.RegisterPatch<IndependentBlock>();
        patcher.RegisterPatch<Submit>();
        patcher.RegisterPatch<Send>();
        patcher.RegisterPatch<Execute>();
        patcher.RegisterPatch<Refusal>();
        patcher.RegisterPatch<Speech>();
    }

    private sealed class Submit : IPatchMethod
    {
        public static string PatchId => "kalton.lock";
        public static ModPatchTarget[] GetTargets() => [new(typeof(ActionQueueSynchronizer), "RequestEnqueue")];

        public static void Prefix(GameAction action)
        {
            if (action is not PlayCardAction play || Choices.TryGetValue(play, out _)) return;
            var card = play.NetCombatCard.ToCardModelOrNull();
            if (card is not (ChosenCard or ComesYourLife)) return;
            Bind(play, new KaltonPlay
            {
                Card = play.NetCombatCard,
                Model = play.CardModelId,
                Target = play.TargetId,
                Companion = (card as ChosenCard)?.Choice?.Creature.CombatId
            });
        }
    }

    private sealed class Send : IPatchMethod
    {
        public static string PatchId => "kalton.network";
        public static ModPatchTarget[] GetTargets() => [new(typeof(PlayCardAction), "ToNetAction")];

        public static void Postfix(PlayCardAction __instance, ref INetAction __result)
        {
            if (Choices.TryGetValue(__instance, out var entry)) __result = entry;
        }
    }

    private sealed class Execute : IPatchMethod
    {
        public static string PatchId => "kalton.validate";
        public static ModPatchTarget[] GetTargets() => [new(typeof(PlayCardAction), "ExecuteAction")];

        public static bool Prefix(PlayCardAction __instance, ref Task __result, out ChosenCard? __state)
        {
            __state = null;
            if (!Choices.TryGetValue(__instance, out var entry)) return true;
            var state = __instance.Player.Creature.CombatState;
            bool valid = entry.Target == null || state?.GetCreature(entry.Target) is { IsAlive: true };
            if (valid && entry.Card.ToCardModelOrNull() is ChosenCard card)
            {
                if (state?.GetCreature(entry.Companion)?.Monster is Kalton unit && card.Accepts(unit))
                {
                    __state = card;
                    card.Locked = unit;
                    return true;
                }
                valid = false;
            }
            if (valid) return true;
            // 行动已进入执行态。只撤回出牌显示，手牌和能量仍保持提交前的值。
            NCardPlayQueue.Instance?.RemoveCardFromQueueForCancellation(__instance);
            if (LocalContext.IsMe(__instance.Player) && entry.Card.ToCardModelOrNull() is { } queued)
                NPlayerHand.Instance?.TryCancelCardPlay(queued);
            __result = Task.CompletedTask;
            return false;
        }

        public static void Postfix(ChosenCard? __state, ref Task __result)
        {
            if (__state != null) __result = Release(__state, __result);
        }

        private static async Task Release(ChosenCard card, Task play)
        {
            try { await play; }
            finally { card.Locked = null; }
        }
    }

    private sealed class Refusal : IPatchMethod
    {
        public static string PatchId => "kalton.refusal";
        public static ModPatchTarget[] GetTargets() =>
            [new(typeof(CardModel), nameof(CardModel.CanPlay),
                [typeof(UnplayableReason).MakeByRefType(), typeof(AbstractModel).MakeByRefType()])];

        public static void Postfix(CardModel __instance, UnplayableReason reason, ref AbstractModel? preventer)
        {
            if (reason == UnplayableReason.BlockedByCardLogic && __instance is DisfigurementRecomb { Choice.Count: 1 })
                preventer = __instance;
        }
    }

    private sealed class Speech : IPatchMethod
    {
        public static string PatchId => "kalton.speech";
        public static ModPatchTarget[] GetTargets() =>
            [new(typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Entities.Cards.UnplayableReasonExtensions", true)!,
                "GetPlayerDialogueLine")];

        public static void Postfix(AbstractModel? preventer, ref LocString? __result)
        {
            if (preventer is DisfigurementRecomb card)
                __result = new LocString("cards", card.Id.Entry + ".needStack");
        }
    }
}
