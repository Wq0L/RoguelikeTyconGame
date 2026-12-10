using UnityEngine;

public class HarvestScoreManager : MonoBehaviour
{
    public static HarvestScoreManager Instance { get; private set; }

    // long: segment kotası ve sıralama için; int tavanında (2,1 milyar) ilerleme durmaz.
    private long totalScore;
    public long TotalScore => totalScore;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void AddScore(PlantRarity rarity, PlanterBrain planter = null)
    {
        int scoreToAdd = GetScoreForRarity(rarity);
        
        float multiplier = StatManager.Instance.GetFinalStat(
            StatType.HarvestScoreMultiplier, 
            StatTarget.Player
        );
        
        // Başlangıç seçiminin skor çarpanı (Tüccar ×0,9) en sonda, kesirli kalan taşınarak: Common'ın 1 puanı da bedeli öder.
        float planterMultiplier = planter != null ? planter.GetHarvestScore(rarity) : 1f;
        int award = CalculateAward(rarity, multiplier, planterMultiplier);
        // Erken tempo denemesi (kol 1): hasat başına değer en sonda, kesirli kalan taşınarak. Veri yokken değişmez.
        int final = EarlyTempo.ScaleScore(StartLoadoutManager.ScaleScore(award));
        totalScore = totalScore > long.MaxValue - final ? long.MaxValue : totalScore + final;
#if UNITY_EDITOR
        // Sayısal iz (yalnız gözlem): skor hesabının gerçek ara değerleri.
        if (EditorNumericTrace.Listening)
            EditorNumericTrace.Report(new EditorNumericTrace.HarvestScore(rarity, multiplier, planterMultiplier, award, final, totalScore, planter));
#endif

        // Debug.Log($"Score +{final} ({rarity}) | Toplam: {totalScore}");
    }

    public static int CalculateAward(PlantRarity rarity, float playerMultiplier, float planterMultiplier) =>
        NumericSafety.ToInt(GetScoreForRarity(rarity) * (double)playerMultiplier * planterMultiplier, 0, NumericSite.Score);

    private static int GetScoreForRarity(PlantRarity rarity)
    {
        switch (rarity)
        {
            case PlantRarity.Common:    return 1;
            case PlantRarity.Uncommon:  return 3;
            case PlantRarity.Rare:      return 10;
            case PlantRarity.Epic:      return 30;
            case PlantRarity.Legendary: return 100;
            default:                    return 1;
        }
    }

    public void ResetScore()
    {
        totalScore = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            // Debug.Log($"Current Score: {totalScore}");
        }
    }
}
