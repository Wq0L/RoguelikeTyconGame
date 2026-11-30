using UnityEditor;

// İzole kopyada açılma koşulu verisini İLK KURULUM gibi kurar (30 Kasım 2026). Kopya her işte ana projeden eşitlenir ama kopyadaki fazla
// dosyayı silmez: önceki koşunun görev asset'leri kalırken seçenek asset'leri ana projeden ezilir (bağlantısız). Kurulum aracı var olan
// görevi elle yapılmış bir değişikliği ezmemek için yeniden bağlamaz; bu yüzden testte aracın görev asset'leri önce silinir.
// Ana projede gerekmez: orada ilk kurulum temizdir. Yalnız testlerde kullanılır.
public static class TestQuestData
{
    public static string InstallFresh()
    {
        foreach (var row in StartSelectionInstaller.Quests)
        {
            string path = $"{StartSelectionInstaller.QuestFolder}/{row.asset}.asset";
            if (AssetDatabase.LoadAssetAtPath<QuestSO>(path) != null) AssetDatabase.DeleteAsset(path);
        }
        return StartSelectionInstaller.Install(false);
    }
}
