using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Steam demosu Windows build'i (17 Aralık 2026). Kullanıcı kararı: çalınma korkusu yüzünden demo ertelenmez; koruma hafif tutulur.
// - DEMO_BUILD sembolü: demo modu build'de hep açık (DemoMode).
// - IL2CPP: kod tek bir okunur DLL olarak çıkmaz (yalnız bu build için; proje ayarı build sonunda geri konur).
// - Ürün adı "<ad> Demo": demo kendi kayıt klasörünü ve ayarlarını kullanır, tam oyunla karışmaz (build sonunda geri konur).
// - Build'e giren varlıkların listesi bilgi için yazılır (BuildIcerik.txt). Tam oyun içeriği bu sürümde ayıklanmıyor.
// Toplu çalıştırma: Unity -batchmode -executeMethod SteamDemoBuild.BuildBatch (çıktı: CLICKER_DEMO_OUTPUT ortam değişkeni ya da Builds/SteamDemo).
public static class SteamDemoBuild
{
    public const string Define = "DEMO_BUILD";

    [MenuItem("Tools/Demo/Steam demo build (Windows)", priority = 40)]
    public static void BuildMenu()
    {
        string folder = EditorUtility.SaveFolderPanel("Steam demo build klasörü", "Builds", "SteamDemo-" + DateTime.Now.ToString("yyyyMMdd"));
        if (string.IsNullOrEmpty(folder)) return;
        string error = Build(folder);
        EditorUtility.DisplayDialog("Steam demo build", error == null ? "Build hazır:\n" + folder : "Build alınamadı:\n" + error, "Tamam");
    }

    public static void BuildBatch()
    {
        string folder = Environment.GetEnvironmentVariable("CLICKER_DEMO_OUTPUT");
        if (string.IsNullOrEmpty(folder)) folder = Path.GetFullPath("Builds/SteamDemo-" + DateTime.Now.ToString("yyyyMMdd"));
        string error = Build(folder);
        if (error != null) Debug.LogError("Steam demo build alınamadı: " + error);
        EditorApplication.Exit(error == null ? 0 : 1);
    }

    // Hata metni ya da null.
    public static string Build(string folder)
    {
        string setupError = DemoSetupTool.Setup();
        if (setupError != null) return "demo verisi: " + setupError;
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled && !s.path.EndsWith("DemoScene.unity")).Select(s => s.path).ToArray();
        if (scenes.Length == 0) return "Build Settings'te sahne yok";

        var target = NamedBuildTarget.Standalone;
        ScriptingImplementation backend = PlayerSettings.GetScriptingBackend(target);
        string product = PlayerSettings.productName;
        try
        {
            PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
            if (!product.EndsWith(" Demo")) PlayerSettings.productName = product + " Demo";
            Directory.CreateDirectory(folder);
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                locationPathName = Path.Combine(folder, PlayerSettings.productName + ".exe"),
                extraScriptingDefines = new[] { Define },
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            WriteContents(report, folder);
            return report.summary.result == BuildResult.Succeeded ? null : $"{report.summary.result} · {report.summary.totalErrors} hata (Editor.log)";
        }
        catch (Exception e) { return e.Message; }
        finally
        {
            PlayerSettings.SetScriptingBackend(target, backend);
            PlayerSettings.productName = product;
            AssetDatabase.SaveAssets();
        }
    }

    // Bilgi: build'e giren her varlık (kaynak yolu ve boyutu), büyükten küçüğe. Tam oyun içeriğinin nerede durduğunu görmek için.
    private static void WriteContents(BuildReport report, string folder)
    {
        var rows = report.packedAssets.SelectMany(p => p.contents)
            .GroupBy(c => c.sourceAssetPath)
            .Select(g => (path: g.Key, size: g.Sum(c => (long)c.packedSize)))
            .OrderByDescending(r => r.size).ToList();
        var text = new StringBuilder();
        text.AppendLine($"Steam demo build · {DateTime.Now:yyyy-MM-dd HH:mm} · {report.summary.result} · toplam {report.summary.totalSize / (1024f * 1024f):0.0} MB");
        text.AppendLine($"{rows.Count} varlık. Sütunlar: boyut (KB) · kaynak yolu");
        foreach (var (path, size) in rows) text.AppendLine($"{size / 1024f,10:0.0}  {path}");
        File.WriteAllText(Path.Combine(folder, "BuildIcerik.txt"), text.ToString(), new UTF8Encoding(false));
    }
}
