using System.Text;
using UnityEngine;

// Saksıya özel modifier kapsamı (Bölüm 3.9): bir modifier hangi saksı boyutlarına uygulanır. Hiçbiri işaretli değilse (0, "Bütün
// saksılar") her saksıya uygulanır — alanın eklenmesinden önceki bütün veriler böyle okunur, davranış aynıdır.
// Bayrak (değer tipi) olması bilerek seçildi: StatModifier listeden değerle silinir (StatManager.RemoveGlobalModifier); liste ya da
// referans alanı bu eşitliği bozardı. Yön önemsizdir (2x1 = 1x2). Yeni boyut eklenirse buraya yeni bayrak eklenir (sona: kayıtlar sayıyla).
[System.Flags]
public enum PlanterScope
{
    [InspectorName("Bütün saksılar")] All = 0,
    [InspectorName("1x1")] Size1x1 = 1 << 0,
    [InspectorName("1x2")] Size1x2 = 1 << 1,
    [InspectorName("1x3")] Size1x3 = 1 << 2,
    [InspectorName("2x2")] Size2x2 = 1 << 3,
    [InspectorName("2x3")] Size2x3 = 1 << 4,
}

public static class PlanterScopes
{
    // Saksının kendi bayrağı (boyuttan). Bilinmeyen boyut ve saksısız hesap: bayrak yok (yalnız kapsamsız modifier'lar uygulanır).
    public static PlanterScope Of(PlanterSO planter)
    {
        if (planter == null) return PlanterScope.All;
        int small = Mathf.Min(planter.sizeX, planter.sizeZ), large = Mathf.Max(planter.sizeX, planter.sizeZ);
        return (small, large) switch
        {
            (1, 1) => PlanterScope.Size1x1,
            (1, 2) => PlanterScope.Size1x2,
            (1, 3) => PlanterScope.Size1x3,
            (2, 2) => PlanterScope.Size2x2,
            (2, 3) => PlanterScope.Size2x3,
            _ => PlanterScope.All,
        };
    }

    // Tek kural: kapsamsız modifier her hesaba; kapsamlı modifier yalnız bayrağı eşleşen saksıya. Saksısı belli olmayan hesap (oyuncu
    // statı, saksı belirtmeyen önizleme) kapsamlı modifier'ı almaz: bir saksıya özel etki oyuncuya ya da bütün saksılara sızmaz.
    public static bool Applies(PlanterScope modifierScope, PlanterScope subject) =>
        modifierScope == PlanterScope.All || (modifierScope & subject) != 0;

    // Geliştirici etiketi (lab, denetim): kapsamsız → "", kapsamlı → "1x1, 1x2". Oyuncuya görünen yazı çeviri tablosundan gelir.
    public static string Label(PlanterScope scope)
    {
        if (scope == PlanterScope.All) return "";
        var text = new StringBuilder();
        void Add(PlanterScope flag, string name)
        {
            if ((scope & flag) == 0) return;
            if (text.Length > 0) text.Append(", ");
            text.Append(name);
        }
        Add(PlanterScope.Size1x1, "1x1");
        Add(PlanterScope.Size1x2, "1x2");
        Add(PlanterScope.Size1x3, "1x3");
        Add(PlanterScope.Size2x2, "2x2");
        Add(PlanterScope.Size2x3, "2x3");
        return text.ToString();
    }
}
