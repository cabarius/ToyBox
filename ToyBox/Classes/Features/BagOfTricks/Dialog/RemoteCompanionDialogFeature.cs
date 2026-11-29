using Kingmaker;
using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Controllers;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.DialogSystem;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.EntitySystem.Entities;
using Kingmaker.UI.Sound;
using Kingmaker.UnitLogic.Parts;
using Kingmaker.Utility.DotNetExtensions;
using UnityEngine;

namespace ToyBox.Features.BagOfTricks.Dialog;

[IsTested]
[HarmonyPatch, ToyBoxPatchCategory("ToyBox.Features.BagOfTricks.Dialog.RemoteCompanionDialogFeature")]
public partial class RemoteCompanionDialogFeature : FeatureWithPatch {
    public override ref bool IsEnabled {
        get {
            return ref Settings.EnableRemoteCompanionDialog;
        }
    }
    [LocalizedString("ToyBox_Features_BagOfTricks_Dialog_RemoteCompanionDialogFeature_Name", "Expand Dialog To Include Remote Companions")]
    public override partial string Name { get; }
    [LocalizedString("ToyBox_Features_BagOfTricks_Dialog_RemoteCompanionDialogFeature_Description", "Allow remote companions to make comments on dialog you are having.")]
    public override partial string Description { get; }

    protected override string HarmonyName {
        get {
            return "ToyBox.Features.BagOfTricks.Dialog.RemoteCompanionDialogFeature";
        }
    }
    // Cues/answers where forcing "companion present" breaks things (as of 1.6.1.511)
    private static readonly HashSet<string> m_ExcludedOwners = [
        "a2df1be30d44405aaedeea0e78f3e044", // Cue_0042 (BloodBath): skips ShowPartySelection(Required=[Idira]) -> wrong encounter
        "b3b27bdcaeab40b4988732e2e338d291", // Cue_22: absent Solomorne's cutscene kill is skipped
        "b0110bb6c61541e19a29e62cfe024ab3", // Cue_64: locks in the Quetza-al outpost Yrliet execution ending
        "0da824e58041429e84f0c6af5a111bee", // Cue_0002: absent Heinrix confiscates the Halo device, skipping the player's choice
        "4ebea8a93a8c4fafba893bf75aad0c71", // Answer_15: HeinrixKillsMar kill is skipped
        "5a2851a4fd50ef54a87f7b43a50ac06d", // Cue_0003: SororitasKillsIdira kill is skipped
        "e629fcedd272457d8ee16ad54aee8e21", // Answer_0007: same SororitasKillsIdira path
        "84c118a0d3981c3479bf026a02fa0b74", // Answer_0045: same SororitasKillsIdira path
    ];
    [HarmonyPatch(typeof(CompanionInParty), nameof(CompanionInParty.CheckCondition)), HarmonyPostfix]
    private static void CompanionInParty_CheckCondition_Patch(CompanionInParty __instance, ref bool __result) {
        // No need to override if the result is already true
        if (__result) {
            return;
        }
        // We only want this patch to run for conditions requiring the character to be in the party so if it is for the inverse we bail.
        // Example of this comes up with Lann and Wenduag in the final scene of the Prologue Labyrinth
        if (__instance.Not) {
            return;
        }
        // Checks that exclude active party members ask "is the companion somewhere else", not "is the companion here".
        // Forcing those true would e.g. make in-party companions react as if they had been on the ship, or offer "what are you doing here?" answers.
        // e.g. 6aeb6812dcc1464a9b087786556c9b18, which checks whether Pascal left as a companion.
        if (!__instance.MatchWhenActive) {
            return;
        }
        var owner = __instance.Owner;
        if (owner != null && m_ExcludedOwners.Contains(owner.AssetGuid)) {
            return;
        }
        try {
            var maybeCompanion = Game.Instance.Player.AllCrossSceneUnits.FirstOrDefault(u => u.Blueprint == __instance.companion && !u.IsDisposed && !u.IsDisposingNow)?.GetOptional<UnitPartCompanion>();
            if (maybeCompanion != null) {
                if (maybeCompanion.State != CompanionState.None) {
                    if (maybeCompanion.State != CompanionState.ExCompanion || GetInstance<ExCompanionDialogFeature>().IsEnabled) {
                        if (__instance.Owner is BlueprintCue cueBp) {
                            Trace($"Overiding {cueBp.name} Companion {__instance.companion.name} ({__instance.companion.AssetGuid}) In Party to true");
                            __result = true;
                        } else if (__instance.Owner is BlueprintAnswer answeBp) {
                            Trace($"Overiding {answeBp.name} Companion {__instance.companion.name} ({__instance.companion.AssetGuid}) In Party to true");
                            __result = true;
                        } else if (__instance.Owner is BlueprintEtude) {
                            // We ignore etude; we don't want to change e.g. areas; we only want dialog presence.
                        } else {
                            Log($"Encountered IsCompanionInParty with unhandled owner type: {__instance.Owner.AssetGuid}");
                        }
                    }
                }
            } else {
                // Only log for missing interesting owners; e.g. BlueprintEtude's should not log spam for missing companions.
                if (__instance.Owner is BlueprintCue or BlueprintAnswer) {
                    Log($"Could not override check {__instance.name} on {__instance.Owner?.AssetGuid ?? "Null BP Owner?"} because no unit with blueprint {__instance.companion?.AssetGuid ?? "Null Companion BP?"} was found.");
                }
            }
        } catch (Exception ex) {
            Error(ex);
        }
    }
    private const float m_MaxAudibleDialogDistance = 50f;
    private static bool m_OriginallyIncludedEx;
    private static bool m_OriginallyIncludedRemote;
    private static WeakReference<BaseUnitEntity>? m_RemoteSpeaker;
    [HarmonyPatch(typeof(Kingmaker.Designers.EventConditionActionSystem.Evaluators.CompanionInParty), nameof(Kingmaker.Designers.EventConditionActionSystem.Evaluators.CompanionInParty.GetAbstractUnitEntityInternal)), HarmonyPrefix]
    private static void CompanionInParty_GetAbstractUnitEntityInternal_Pre_Patch(Kingmaker.Designers.EventConditionActionSystem.Evaluators.CompanionInParty __instance) {
        if (__instance.Owner is BlueprintCue or BlueprintAnswer) {
            m_OriginallyIncludedEx = __instance.IncludeExCompanions;
            m_OriginallyIncludedRemote = __instance.IncludeRemote;
            __instance.IncludeExCompanions = GetInstance<ExCompanionDialogFeature>().IsEnabled;
            __instance.IncludeRemote = true;
            Debug($"Evalutors checking {__instance} Guid:{__instance.AssetGuid} Owner:{__instance.Owner.name} OwnerGuid: {__instance.Owner.AssetGuid}); Allowed ex: {m_OriginallyIncludedEx}, now: {__instance.IncludeExCompanions}; Allowed remote: {m_OriginallyIncludedRemote}, now: true");
        }
    }
    [HarmonyPatch(typeof(Kingmaker.Designers.EventConditionActionSystem.Evaluators.CompanionInParty), nameof(Kingmaker.Designers.EventConditionActionSystem.Evaluators.CompanionInParty.GetAbstractUnitEntityInternal)), HarmonyPostfix]
    private static void CompanionInParty_GetAbstractUnitEntityInternal_Post_Patch(Kingmaker.Designers.EventConditionActionSystem.Evaluators.CompanionInParty __instance) {
        if (__instance.Owner is BlueprintCue or BlueprintAnswer) {
            __instance.IncludeExCompanions = m_OriginallyIncludedEx;
            __instance.IncludeRemote = m_OriginallyIncludedRemote;
        }
    }
    [HarmonyPatch(typeof(DialogSpeaker), nameof(DialogSpeaker.GetEntity)), HarmonyPostfix]
    public static void DialogSpeaker_GetEntity_Patch(DialogSpeaker __instance, ref BaseUnitEntity __result) {
        m_RemoteSpeaker = null;
        if (__result == null && __instance.Blueprint != null) {
            var units = Game.Instance.EntitySpawner.CreationQueue.Select((EntitySpawnController.SpawnEntry ce) => ce.Entity).OfType<BaseUnitEntity>();
            var maybeUnit = Game.Instance.Player.AllCrossSceneUnits.Where(u => GetInstance<ExCompanionDialogFeature>().IsEnabled || u.GetCompanionOptional()?.State != CompanionState.ExCompanion)
                .Concat(units).Select(__instance.SelectMatchingUnit).NotNull().Distinct().Nearest(Game.Instance.DialogController.DialogPosition);
            if (maybeUnit != null) {
                __instance.ReplacedSpeakerWithErrorSpeaker = false;
                __result = maybeUnit;
                m_RemoteSpeaker = new(maybeUnit);
                return;
            }

        }
    }
    [HarmonyPatch(typeof(VoiceOverPlayer), nameof(VoiceOverPlayer.PlayVoiceOver), [typeof(Kingmaker.Localization.LocalizedString), typeof(GameObject)]), HarmonyPrefix]
    private static void VoiceOverPlayer_PlayVoiceOver_Patch(ref GameObject? target) {
        if (m_RemoteSpeaker?.TryGetTarget(out var remoteSpeaker) == true && target == remoteSpeaker.View?.gameObject
            && (!remoteSpeaker.IsInGame || (target != null && Vector3.Distance(target.transform.position, Game.Instance.DialogController.DialogPosition) > m_MaxAudibleDialogDistance))) {
            target = null;
        }
    }
}
