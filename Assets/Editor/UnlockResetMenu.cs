using System.IO;
using UnityEditor;
using UnityEngine;

// Play testi için (30 Kasım 2026): gerçek kayıttaki çiftçi / tırpan açılışlarını ve görev ilerlemesini sıfırlar; seçim Bahçıvan + Standart'a
// döner. Böylece açılma koşulları (Docs/Bolum3-9-2-AcilmaKosullari.md) sıfırdan denenebilir. Diyalog / hikâye ilerlemesi ve açılış
// videosu korunur (onlar için Tools > Diyalog). Play dışında çalışır (oyun açıkken kayıt bellekte tutulur, üzerine yazılırdı).
// Önce meta.json'un bir kopyası alınır (meta.json.before-unlock-reset).
public static class UnlockResetMenu
{
    private const string Item = "Tools/Başlangıç/Açılışları ve görev ilerlemesini sıfırla (Play testi için)";

    [MenuItem(Item)]
    private static void Reset()
    {
        MetaSave.Load();
        if (!File.Exists(MetaSave.FilePath))
        {
            EditorUtility.DisplayDialog("Açılışlar", "Kayıt dosyası yok: zaten temiz. Yalnız Bahçıvan ve Standart açık başlar.", "Tamam");
            return;
        }
        MetaSaveData data = MetaSave.Data;
        int unlocked = data.unlocked.Count, quests = data.quests.Count;
        if (!EditorUtility.DisplayDialog("Açılışlar",
                $"Kayıttaki {unlocked} açılış ve {quests} görev kaydı (ilerleme ve tamamlanma) silinecek; seçim Bahçıvan + Standart olacak.\n" +
                "Konuşmalar, hikâye ve açılış videosu korunur. Önce yedek alınır.", "Sıfırla", "Vazgeç")) return;
        File.Copy(MetaSave.FilePath, MetaSave.FilePath + ".before-unlock-reset", true);
        data.unlocked.Clear();
        data.quests.Clear();
        data.farmer = "";
        data.scythe = "";
        bool saved = MetaSave.Save();
        Debug.Log(saved ? $"Açılışlar ({unlocked}) ve görev kayıtları ({quests}) sıfırlandı. Yedek: {MetaSave.FilePath}.before-unlock-reset"
                        : "Açılışlar sıfırlanamadı (kayıt yazılamadı; daha yeni sürüm kaydı olabilir).");
        MetaSave.Load();
    }

    [MenuItem(Item, true)]
    private static bool CanReset() => !EditorApplication.isPlayingOrWillChangePlaymode;
}
