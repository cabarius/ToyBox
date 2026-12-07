using Kingmaker;
using System.Collections.Concurrent;
using System.Diagnostics;
using ToyBox.Features.SettingsFeatures.UpdateAndIntegrity;
using ToyBox.Features.SettingsTab.Other;
using UnityModManagerNet;

namespace ToyBox;
#if DEBUG
[EnableReloading]
#endif
public static partial class Main {
    private const string m_HarmonyId = "ToyBox";
    internal static float UIScale = 1f;
    internal static Harmony HarmonyInstance = new(m_HarmonyId);
    internal static UnityModManager.ModEntry ModEntry = null!;
    internal static List<Task> LateInitTasks = [];
    public static Action? OnLocaleChanged;
    public static Action? OnHideGUIAction;
    public static Action? OnShowGUIAction;
    public static Action? OnUnloadAction;
    public static Action? OnUIScaleChanged;
    private static Exception? m_CaughtException = null;
    internal static List<FeatureTab> m_FeatureTabs = [];
    internal static List<FeatureTab> m_VisibleFeatureTabs = [];
    internal static List<WeakReference<IPagedList>> m_VerticalLists = [];
    private static readonly ConcurrentQueue<Action> m_MainThreadTaskQueue = [];
    private static readonly Lazy<bool> m_SuccessfullyInitialized = new(() => LateInitTasks.Count > 0 && LateInitTasks.All(t => t.IsCompleted));
    public static bool SuccessfullyInitialized {
        get {
            return field || m_SuccessfullyInitialized.Value;
        }
        internal set;
    } = false;
    private static bool Load(UnityModManager.ModEntry modEntry) {
        var sw = Stopwatch.StartNew();
        try {
            ModEntry = modEntry;
            ModEntry.OnUnload = OnUnload;
            ModEntry.OnToggle = OnToggle;
            ModEntry.OnShowGUI = OnShowGUI;
            ModEntry.OnHideGUI = OnHideGUI;
            ModEntry.OnGUI = OnGUI;
            ModEntry.OnUpdate = OnUpdate;
            ModEntry.OnSaveGUI = OnSaveGUI;
            modEntry.Info.DisplayName = modEntry.Info.DisplayName.Green().Bold();

            if (Settings.EnableFileIntegrityCheck && !IntegrityCheckerFeature.CheckFilesHealthy()) {
                Critical("Failed Integrity Check. Files have issues!");
                ModEntry.Info.DisplayName = "ToyBox ".Orange().SizePercent(140) + SharedStrings.ModFilesAreCorrupted_Text.Red().Bold().SizePercent(160);
                ModEntry.OnGUI = _ => UpdaterFeature.UpdaterGUI();
                return true;
            }
            if (!IsInRestrictedMode && Settings.EnableVersionCompatibilityCheck) {
                _ = Task.Run(() => {
                    var versionTimer = Stopwatch.StartNew();
                    VersionChecker.IsGameVersionSupported();
                    Debug($"Finished Version Compatibility Check in: {versionTimer.ElapsedMilliseconds}ms (Threaded)");
                });
            }
            if (IsInRestrictedMode) {
                _ = HarmonyInstance.Patch(AccessTools.Method(typeof(GameMainMenu), nameof(GameMainMenu.Awake)), postfix: new(AccessTools.Method(typeof(Main), nameof(GameMainMenu_Awake_Postfix))));
            }

            var sw2 = Stopwatch.StartNew();
            Infrastructure.Localization.LocalizationManager.Enable();
            Debug($"Localization init took {sw2.ElapsedMilliseconds}ms");

            sw2.Start();
            _ = BPLoader;
            Debug($"BPLoader init took {sw2.ElapsedMilliseconds}ms");

            ToyBoxUnitHelper.Initialize();
            SaveSpecificSettings.Initialize();

            sw2.Start();
            RegisterFeatureTabs();
            Debug($"Early init took {sw2.ElapsedMilliseconds}ms");

            if (Feature.GetInstance<LazyInitFeature>().IsEnabled) {
                Log("Lazy Init enabled, starting init threads.");
                foreach (var tab in m_FeatureTabs) {
                    LateInitTasks.Add(Task.Run(tab.InitializeAll));
                }
                LazyInitFeature.Stopwatch.Start();
            } else {
                Log("Lazy Init disabled, performing sequential init.");
                foreach (var tab in m_FeatureTabs) {
                    tab.InitializeAll();
                }
                LazyInitFeature.EnsureFinished();
            }
        } catch (Exception ex) {
            Error(ex);
            _ = OnUnload(modEntry);
            return false;
        }
        Debug($"Complete init took {sw.ElapsedMilliseconds}ms");
        return true;
    }
    private static void RegisterFeatureTabs() {
        m_FeatureTabs.Add(new Features.BagOfTricks.BagOfTricksFeatureTab());
        m_FeatureTabs.Add(new Features.LevelUp.LevelUpFeatureTab());
        m_FeatureTabs.Add(new Features.PartyTab.PartyFeatureTab());
        m_FeatureTabs.Add(new Features.Loot.LootFeatureTab());
        m_FeatureTabs.Add(new Features.SearchAndPick.SearchAndPickFeatureTab());
        m_FeatureTabs.Add(new Features.Etudes.EtudesFeatureTab());
        m_FeatureTabs.Add(new Features.DialogAndNpc.DialogAndNpcFeatureTab());
        m_FeatureTabs.Add(new Features.Colonies.ColoniesFeatureTab());
        m_FeatureTabs.Add(new Features.Quests.QuestsFeatureTab());
        m_FeatureTabs.Add(new Features.PatchTool.PatchToolFeatureTab());
        m_FeatureTabs.Add(new Features.Saves.SavesFeatureTab());
        m_FeatureTabs.Add(new Features.Achievements.AchievementsFeatureTab());
        m_FeatureTabs.Add(new Features.SettingsFeatures.SettingsFeaturesTab());
        m_FeatureTabs.Add(new Features.FeatureSearch.FeatureSearchTab());
        m_FeatureTabs.Add(new Infrastructure.Blueprints.BlueprintActions.BlueprintActions());


        m_VisibleFeatureTabs = [.. m_FeatureTabs.Where(tab => !tab.IsHiddenFromUI)];
    }
    private static void GameMainMenu_Awake_Postfix() {
        if (IsInRestrictedMode) {
            ToggleModWindow(true);
            UnityModManager.UI.Instance.TryShowModSettingsUI(UnityModManager.ModEntries.IndexOf(ModEntry));
        }
    }
    private static bool OnUnload(UnityModManager.ModEntry modEntry) {
        foreach (var tab in m_FeatureTabs) {
            tab.DisposeAll();
        }
        HarmonyInstance.UnpatchAll(m_HarmonyId);
        OnUnloadAction?.Invoke();
        return true;
    }
    private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value) {
        return true;
    }
    public static void InvalidateBrowserCaches() {
        List<WeakReference<IPagedList>> newList = [];
        foreach (var maybeVl in m_VerticalLists) {
            if (maybeVl?.TryGetTarget(out var pagedList) ?? false) {
                newList.Add(maybeVl);
                pagedList.SetCacheInvalid();
            }
        }
        m_VerticalLists = newList;
    }
    private static bool m_ShowBlueprintLoadingProgress = false;
    private static bool m_NeedsGlyphSupportCheck = true;
    private static Exception? m_PendingException = null;
    private static void OnGUI(UnityModManager.ModEntry modEntry) {
        try {
            if (m_PendingException != null && ImguiCanChangeStateAtBeginning()) {
                m_CaughtException = m_PendingException;
                m_PendingException = null;
            }
            if (!SuccessfullyInitialized) {
                UI.Label(m_SomethingWentHorriblyWrongAndYou.Red().Bold());
                return;
            }
            if (m_NeedsGlyphSupportCheck) {
                m_NeedsGlyphSupportCheck = false;
                Glyphs.CheckGlyphSupport();
            }
            if (UnityModManager.UI.Instance.mUIScale != UIScale) {
                OnUIScaleChanged?.Invoke();
                UIScale = UnityModManager.UI.Instance.mUIScale;
                InvalidateBrowserCaches();
            }
            if (ImguiCanChangeStateAtBeginning()) {
                m_ShowBlueprintLoadingProgress = BPLoader.IsLoading;
            }
            if (m_ShowBlueprintLoadingProgress) {
                UI.ProgressBar(BPLoader.Progress, "");
            }
            Space(10);

            if (IsInRestrictedMode) {
                UI.Label(m_ThisModWillAutomaticallyConntectLocalizedText.Green());
                Feature.GetInstance<VersionCompatabilityFeature>().OnGui();
                Space(10);
                Div.DrawDiv();
                Space(10);
                UI.Label(m_ImportFromToyBox1LocalizedText.Orange());
                Feature.GetInstance<TB1SettingsImporterFeature>().OnGui();
                Space(10);
                Div.DrawDiv();
                Space(10);
                if (UI.Button(m_IUnderstandLocalizedText.Green().Bold())) {
                    DisableRestrictedMode();
                }
            } else {
                if (m_CaughtException != null) {
                    UI.Label(m_CaughtException.ToString());
                    if (UI.Button(SharedStrings.ResetLabel.Orange().Bold().SizePercent(130), null, null, AutoWidth())) {
                        m_CaughtException = null;
                    }
                }
                var selected = m_VisibleFeatureTabs[Settings.SelectedTab];
                if (UI.SelectionGrid(ref selected, m_VisibleFeatureTabs, Math.Min(m_VisibleFeatureTabs.Count, 6), tab => tab.Name, Width(EffectiveWindowWidth()))) {
                    Settings.SelectedTab = m_VisibleFeatureTabs.IndexOf(selected);
                }
                if (m_CaughtException != null) {
                    UI.Label(m_YouNeedToClearTheException_LocalizedText.Orange().Bold());
                    return;
                }
                Space(10);
                Div.DrawDiv();
                Space(10);
                selected.OnGui();
            }
        } catch (Exception ex) {
            Error(ex);
            m_PendingException ??= ex;
        }
    }
    private static void OnSaveGUI(UnityModManager.ModEntry modEntry) {
        Settings.Save();
        Hotkeys.Save();
    }

    private static void OnShowGUI(UnityModManager.ModEntry modEntry) {
        OnShowGUIAction?.Invoke();
    }

    private static void OnHideGUI(UnityModManager.ModEntry modEntry) {
        Settings.Save();
        Hotkeys.Save();
        OnHideGUIAction?.Invoke();
    }
    private static void OnUpdate(UnityModManager.ModEntry modEntry, float z) {
        try {
            if (m_MainThreadTaskQueue.TryDequeue(out var task)) {
                task();
            }
            Hotkeys.UpdateLoop();
        } catch (Exception ex) {
            Error(ex);
        }
    }
    public static void ScheduleForMainThread(this Action action) {
        m_MainThreadTaskQueue.Enqueue(action);
    }

    [LocalizedString("ToyBox_Main_SomethingWentHorriblyWrongAndYou", "Something went horribly wrong and you've somehow opened the UI before ToyBox finished initialization. Please report this to the mod author!")]
    private static partial string m_SomethingWentHorriblyWrongAndYou { get; }
    [LocalizedString("ToyBox_Main_m_ThisModWillAutomaticallyConntectLocalizedText", "This mod can attempt to connect to the internet for an automated version check. This can be turned off here or in the Mod Settings later.")]
    private static partial string m_ThisModWillAutomaticallyConntectLocalizedText { get; }
    [LocalizedString("ToyBox_Main_m_ImportFromToyBox1LocalizedText", "ToyBox 1 Users can import their Settings here.")]
    private static partial string m_ImportFromToyBox1LocalizedText { get; }
    [LocalizedString("ToyBox_Main_m_IUnderstandLocalizedText", "I understand")]
    private static partial string m_IUnderstandLocalizedText { get; }
    [LocalizedString("ToyBox_Main_m_YouNeedToClearTheException_LocalizedText", "You need to clear the exception!")]
    private static partial string m_YouNeedToClearTheException_LocalizedText { get; }
}
