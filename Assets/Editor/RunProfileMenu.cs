using UnityEditor;
using UnityEngine;

// Tools > Run Profili: hangi run profilinin oynanacağını seçer (Assets/Resources/RunProfileSelection.asset).
// Sahneye dokunmaz. Seçim Play'e basmadan önce yapılır; oyun içinde değişmez.
// 29 Kasım 2026: eski denge denemelerinin profilleri silindi. Kalanlar: oyunun güncel profili ve demo sahnesinin kaynak profili.
public static class RunProfileMenu
{
    private const string SelectionPath = "Assets/Resources/RunProfileSelection.asset";
    private const string Folder = "Assets/ScriptableObjects/RunProfiles/";
    private const string Root = "Tools/Run Profili/";

    private const string LateGamePath = Folder + "Run50_GecOyunV1.asset";
    private const string AlphaPath = Folder + "Run50_AlphaDengeV1.asset";
    private const string LateGameLabel = "Run50 Geç Oyun V1 · 50 round (güncel profil)";
    private const string AlphaLabel = "Run50 Alpha Denge V1 · 50 round (demo sahnesinin kaynağı)";
    private const string NoneLabel = "Profil yok (sahnedeki ayarlar)";

    // Bölüm 3.8: süre, can, hedefler ve denge seti Alpha Denge V1'den; R26'dan itibaren tarla olayları ve 13 yeni boss ödülü.
    // Veri: Tools/Balance/GecOyunV1.
    [MenuItem(Root + LateGameLabel, priority = 1)]
    private static void LateGameV1() => Select(LateGamePath);

    // Bölüm 3.7.8: round süresi tablosu (45 / 55 / 65 sn) ve bu süreye göre can eğrisi, kotalar, boss hedefleri.
    // Demo sahnesi (DemoSceneSettings.sourceProfile) bu profili kaynak alır; silinmez. Veri: Tools/Balance/AlphaDengeV1.
    [MenuItem(Root + AlphaLabel, priority = 2)]
    private static void AlphaV1() => Select(AlphaPath);

    [MenuItem(Root + NoneLabel, priority = 40)]
    private static void None() => Select(null);

    [MenuItem(Root + LateGameLabel, true)]
    private static bool LateGameV1Check() => Check(LateGamePath);
    [MenuItem(Root + AlphaLabel, true)]
    private static bool AlphaV1Check() => Check(AlphaPath);
    [MenuItem(Root + NoneLabel, true)]
    private static bool NoneCheck() => Check(null);

    private static bool Check(string path)
    {
        var selection = AssetDatabase.LoadAssetAtPath<RunProfileSelectionSO>(SelectionPath);
        string current = selection != null && selection.active != null ? AssetDatabase.GetAssetPath(selection.active) : null;
        Menu.SetChecked(Root + Label(path), current == path);
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static string Label(string path) => path == null ? NoneLabel : path == AlphaPath ? AlphaLabel : LateGameLabel;

    private static void Select(string path)
    {
        var selection = AssetDatabase.LoadAssetAtPath<RunProfileSelectionSO>(SelectionPath);
        if (selection == null) { Debug.LogError("RunProfileSelection.asset bulunamadı: " + SelectionPath); return; }
        RunProfileSO profile = path != null ? AssetDatabase.LoadAssetAtPath<RunProfileSO>(path) : null;
        if (path != null && profile == null) { Debug.LogError("Run profili bulunamadı: " + path); return; }
        // Geçersiz boss takvimi olan profil seçilmez (oyun onu başlatmaz); seçim olduğu gibi kalır.
        string calendarError = RunCalendar.Validate(profile);
        if (calendarError != null) { Debug.LogError($"Run profili seçilmedi: '{profile.displayName}' boss takvimi geçersiz — {calendarError}", profile); return; }
        string rewardError = profile != null ? BossRewardPoolSO.Validate(profile.bossRewards, profile.runLength) : null;
        if (rewardError != null) { Debug.LogError($"Run profili seçilmedi: '{profile.displayName}' boss ödül aşamaları geçersiz — {rewardError}", profile); return; }
        selection.active = profile;
        EditorUtility.SetDirty(selection);
        AssetDatabase.SaveAssetIfDirty(selection);
        Debug.Log("Run profili: " + (selection.active != null ? selection.active.displayName : "yok (sahnedeki ayarlar)"), selection);
    }
}
