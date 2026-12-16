using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MechanicsTestLab;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Steam fragmanı çekimleri (10 Aralık 2026, kullanıcı: "araçla sen çek; yetenek ağacından alım, gridlere buf alımı, level atlama…
// baya güçlü olsun"). SteamMediaCapture ile aynı izole kopyada, aynı sabit adımlı kayıtla çalışır; yalnız 60 kare/sn ve 2560×1440
// (kurguda 1920×1080'e iner). Gökyüzü hep başlangıç renginde (12-03 kullanıcı kuralı: kırmızı güç gökyüzü oyunda sürpriz).
// Arayüzlü çekimlerin "t" ile biten eşi yazısızdır (mağaza medyası kuralı); kurguda hangisinin kullanılacağı ayrıca seçilir.
// Fare imleci sahtedir: oyunun kendi imleci yok (işletim sisteminin oku), batch kipte o çizilmez. Aynı boyda, krem/mürekkep ok.
// Düğmelere basış ve üstüne gelme oyunun kendi olay yoluyla (EventSystems) verilir: hover büyümesi, basış, ses dışındaki her tepki
// oyundaki gibi çalışır. Çalıştırma: $env:STEAM_SHOTS="t1hook,t3card"; $env:STEAM_OUT="<klasör>";
// Tools/run-isolated-verification.ps1 -Method SteamMediaCapture.RunBatch -Full -TimeoutSec 5400
// Çıktı klasörü repo DIŞINDA olmalı (videolar GitHub sınırını aşar): Desktop\Games\Erigone-Medya\Fragman-<tarih>\ham<n>.
// Kurgu ve akış: Tools/Trailer, Docs/Fragman-Altyapisi.md.
public static partial class SteamMediaCapture
{
    const int TW = 2560, TH = 1440, TF = 60;
    static int S(float seconds) => Mathf.RoundToInt(seconds * TF);

    // ------------------------------------------------------------------ sahte imleç
    sealed class CursorKey { public int frame; public Func<Vector2> at; }
    static readonly List<CursorKey> cursorKeys = new();
    static RectTransform cursorRect;
    static Canvas cursorCanvas;
    static Sprite arrowSprite;
    static Vector2 cursorPos;
    const float ArrowPad = 6f;

    static void ResetTrailerCursor()
    {
        cursorKeys.Clear();
        if (cursorCanvas != null) cursorCanvas.gameObject.SetActive(false);
    }

    static void CursorKeyAt(int frame, Func<Vector2> at) => cursorKeys.Add(new CursorKey { frame = frame, at = at });
    static void CursorKeyAt(int frame, Vector2 screen) => CursorKeyAt(frame, () => screen);
    static Vector2 Screen01(float x, float y) => new(x * TW, y * TH);

    static void UpdateTrailerCursor(int f)
    {
        if (shot == null || !shot.cursor) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        if (shot.cursorOnAim)
        {
            Vector3? aim = TestAttack.Aim;
            if (!aim.HasValue) return;
            Vector3 p = cam.WorldToScreenPoint(aim.Value);
            cursorPos = new Vector2(p.x, p.y);
        }
        else
        {
            if (cursorKeys.Count == 0) return;
            int next = f + 1;   // eylem kare sonunda: konum bir sonraki karede çizilir
            CursorKey a = cursorKeys[0], b = cursorKeys[0];
            if (next <= cursorKeys[0].frame) a = b = cursorKeys[0];
            else if (next >= cursorKeys[^1].frame) a = b = cursorKeys[^1];
            else
                for (int i = 0; i < cursorKeys.Count - 1; i++)
                    if (next >= cursorKeys[i].frame && next < cursorKeys[i + 1].frame) { a = cursorKeys[i]; b = cursorKeys[i + 1]; break; }
            float t = a == b ? 0f : Mathf.SmoothStep(0f, 1f, (next - a.frame) / (float)(b.frame - a.frame));
            Vector2 from = a.at(), to = b.at();
            // Hafif yay: düz çizgi robot gibi görünür.
            Vector2 d = to - from;
            Vector2 bend = new Vector2(-d.y, d.x) * .08f * Mathf.Sin(t * Mathf.PI);
            cursorPos = Vector2.Lerp(from, to, t) + bend;
        }
        EnsureCursor(cam);
        cursorRect.anchoredPosition = cursorPos;
    }

    static void EnsureCursor(Camera cam)
    {
        if (cursorCanvas == null)
        {
            var go = new GameObject("Trailer Cursor", typeof(RectTransform), typeof(Canvas));
            cursorCanvas = go.GetComponent<Canvas>();
            var arrow = new GameObject("Arrow", typeof(RectTransform), typeof(Image));
            cursorRect = (RectTransform)arrow.transform;
            cursorRect.SetParent(go.transform, false);
            cursorRect.anchorMin = cursorRect.anchorMax = Vector2.zero;
            var image = arrow.GetComponent<Image>();
            image.sprite = ArrowSprite(); image.raycastTarget = false;
            Rect r = image.sprite.rect;
            cursorRect.pivot = new Vector2(ArrowPad / r.width, 1f - ArrowPad / r.height);   // okun ucu
            float h = 56f * TH / 1440f;
            cursorRect.sizeDelta = new Vector2(h * image.sprite.rect.width / image.sprite.rect.height, h);
        }
        cursorCanvas.gameObject.SetActive(true);
        cursorCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        cursorCanvas.worldCamera = cam;
        cursorCanvas.planeDistance = cam.nearClipPlane + .02f;
        cursorCanvas.sortingOrder = 32767;
    }

    // Klasik ok, krem dolgu + koyu mürekkep kontur (oyunun çizgi roman diliyle), 4×4 örnekle yumuşatılmış.
    static Sprite ArrowSprite()
    {
        if (arrowSprite != null) return arrowSprite;
        var poly = new[] { new Vector2(0, 0), new Vector2(0, 17), new Vector2(4, 13.2f), new Vector2(7, 19.6f), new Vector2(9.8f, 18.4f), new Vector2(6.9f, 12.2f), new Vector2(12.2f, 12.2f) };
        const float scale = 5f, pad = ArrowPad, inner = 1.15f, outer = .55f;
        int w = Mathf.CeilToInt(12.2f * scale + pad * 2), h = Mathf.CeilToInt(19.6f * scale + pad * 2);
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        Color fill = new(1f, .97f, .9f), ink = new(.14f, .1f, .17f);
        var px = new Color[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color sum = Color.clear;
                for (int sy = 0; sy < 4; sy++)
                    for (int sx = 0; sx < 4; sx++)
                    {
                        var p = new Vector2((x + (sx + .5f) / 4f - pad) / scale, (h - y - (sy + .5f) / 4f - pad) / scale);   // y aşağı
                        bool inside = Inside(poly, p);
                        float d = EdgeDistance(poly, p);
                        Color c = inside ? (d >= inner / 1f * .5f ? fill : ink) : (d < outer ? ink : Color.clear);
                        if (inside && d < inner * .5f) c = ink;
                        sum += c;
                    }
                px[y * w + x] = sum / 16f;
            }
        tex.SetPixels(px); tex.Apply(false);
        arrowSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0f, 1f), 100f);
        return arrowSprite;
    }

    static bool Inside(Vector2[] poly, Vector2 p)
    {
        bool c = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) c = !c;
        return c;
    }

    static float EdgeDistance(Vector2[] poly, Vector2 p)
    {
        float best = float.MaxValue;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            Vector2 a = poly[j], b = poly[i], ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, (a + ab * t - p).magnitude);
        }
        return best;
    }

    // ------------------------------------------------------------------ arayüz olayları
    static PointerEventData Pointer() => new(EventSystem.current) { position = cursorPos, button = PointerEventData.InputButton.Left };

    static void Enter(Component target)
    {
        if (target == null) return;
        foreach (IPointerEnterHandler h in target.GetComponentsInChildren<IPointerEnterHandler>(true)) h.OnPointerEnter(Pointer());
    }

    static void Exit(Component target)
    {
        if (target == null) return;
        foreach (IPointerExitHandler h in target.GetComponentsInChildren<IPointerExitHandler>(true)) h.OnPointerExit(Pointer());
    }

    static void Press(Component button)
    {
        if (button == null) return;
        ExecuteEvents.Execute(button.gameObject, Pointer(), ExecuteEvents.pointerDownHandler);
    }

    static void Release(Component button)
    {
        if (button == null) return;
        PointerEventData e = Pointer();
        ExecuteEvents.Execute(button.gameObject, e, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(button.gameObject, e, ExecuteEvents.pointerClickHandler);
    }

    // Kameraya çizilen arayüz, dünyadaki sıralı sprite'ların (grid koordinat plakaları, sıra 10–12) altında kalıyordu: oyunda arayüz
    // en üstte (overlay) çizildiği için bu sorun yalnız çekimde var (14 Aralık, v5 özetinde ağaç / kart / zafer ekranında etiketler).
    // Kök ve kendi sırasını taşıyan tuvaller özgün sıralarının LiftBy üstüne çıkar (aralarındaki sıra korunur); sahte imleç hariç.
    const int LiftBy = 200;
    static readonly Dictionary<Canvas, int> liftedFrom = new();
    static void LiftCanvases()
    {
        foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c == null || c == cursorCanvas || c.renderMode == RenderMode.WorldSpace || !(c.isRootCanvas || c.overrideSorting)) continue;
            if (!liftedFrom.TryGetValue(c, out int original)) liftedFrom[c] = original = c.sortingOrder;
            c.sortingOrder = Mathf.Min(32000, original + LiftBy);
        }
    }

    static Vector2 ScreenOfWorld(Vector3 world)
    {
        Vector3 p = Camera.main.WorldToScreenPoint(world);
        return new Vector2(p.x, p.y);
    }

    static Vector2 ScreenOf(RectTransform rect)
    {
        if (rect == null) return cursorPos;
        Vector3 world = rect.TransformPoint(rect.rect.center);
        return RectTransformUtility.WorldToScreenPoint(Camera.main, world);
    }

    static T Member<T>(object owner, string name) where T : class =>
        owner?.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.GetValue(owner) as T;

    // Odağa en yakın, patlama / elektrik parselinde canlı bitkisi olan hücreye vurur (zincir garantili başlasın).
    static void AttackBehaviorNear(Vector2 focus)
    {
        GridPosition? best = null; float bestD = float.MaxValue;
        for (int x = 0; x < 11; x++)
            for (int z = 0; z < 11; z++)
            {
                var pos = new GridPosition(x, z);
                TileModifierSO tile = TestField.Ground(pos)?.CurrentModifier;
                if (tile == null || (tile.modifierType != TileModifierType.Explosive && tile.modifierType != TileModifierType.Electric)) continue;
                PlantHealth plant = TestField.PlantAt(pos);
                if (plant == null || plant.IsDead) continue;
                float d = (new Vector2(x, z) - focus).sqrMagnitude;
                if (d < bestD) { bestD = d; best = pos; }
            }
        if (best.HasValue) Attack(best.Value.x, best.Value.z);
        else lines.Add($"WARN {shot?.id} no behavior plant near {focus}");
    }

    static void SetPending(int count) =>
        typeof(RoundManager).GetField("pendingCardSelections", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(RoundManager.Instance, count);

    // Kart / dükkân / ağaç sahnelerinde arka planda tarla dolu dursun.
    static Scenario Calm7(string name, int round, int seed)
    {
        Scenario s = Field(name, 7, round, seed, .45f, Calm, .2f);
        s.autoAttack = false; s.plantHealth = 0;
        s.gold = 2400; s.iron = 900; s.stone = 700;
        return s;
    }

    // ------------------------------------------------------------------ çekimler
    static void AddTrailerShots(List<Shot> list)
    {
        int first = list.Count;
        AddTrailerShotsInner(list);
        // Fragmanda grid koordinatları oyundaki gibi açık (satranç tahtası hissi).
        for (int i = first; i < list.Count; i++) list[i].coords = true;
    }

    static void AddTrailerShotsInner(List<Shot> list)
    {
        void Busy(Scenario s, float behaviors)
        {
            s.autoAttack = true; s.plantHealth = 0; ScenarioPresets.Radius(s, 2.0f);
            ScenarioPresets.Stat(s, StatType.HarvestDamage, StatTarget.Player, ModifierOperation.MorePercent, 2f);
            ScenarioPresets.Stat(s, StatType.AttackSpeed, StatTarget.Player, ModifierOperation.MorePercent, 2f);
            ScenarioPresets.Stat(s, StatType.ExplosionChance, StatTarget.Planter, ModifierOperation.MorePercent, behaviors);
            ScenarioPresets.Stat(s, StatType.ElectricChance, StatTarget.Planter, ModifierOperation.MorePercent, behaviors);
            ScenarioPresets.Stat(s, StatType.CritChance, StatTarget.Player, ModifierOperation.Set, .25f);
        }
        // Fragman temposu: oyundaki saldırı aralığı (~2,7 sn) klipte "hiçbir şey olmuyor" gibi görünüyor (ilk çekim, 10 Aralık). Güçlü bir
        // geç run gibi: sık vuruş, çabuk hasat, çabuk yeniden büyüme, sık davranış.
        void Lively(Scenario s, float behaviors)
        {
            s.autoAttack = true; s.plantHealth = 0; ScenarioPresets.Radius(s, 2.0f);
            ScenarioPresets.Stat(s, StatType.HarvestDamage, StatTarget.Player, ModifierOperation.MorePercent, 6f);
            ScenarioPresets.Stat(s, StatType.AttackSpeed, StatTarget.Player, ModifierOperation.MorePercent, 6f);
            ScenarioPresets.Stat(s, StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, 6f);
            ScenarioPresets.Stat(s, StatType.ExplosionChance, StatTarget.Planter, ModifierOperation.MorePercent, behaviors);
            ScenarioPresets.Stat(s, StatType.ElectricChance, StatTarget.Planter, ModifierOperation.MorePercent, behaviors);
            ScenarioPresets.Stat(s, StatType.CritChance, StatTarget.Player, ModifierOperation.Set, .3f);
        }

        // T1 · kanca: iki kümeli zincir, yakın kadraj; ilk vuruştan sonra ikinci küme.
        list.Add(new Shot
        {
            id = "t1hook", sky = 0f, fps = TF, width = TW, height = TH, zoom = .56f, focus = new Vector2(5.6f, 5.6f), warmup = S(5), length = S(4.5f),
            build = () => Chain("T1 kanca", 29, true),
            onFrame = f => { if (f == S(.25f)) Attack(5, 5); if (f == S(1.9f)) Attack(7, 7); }
        });

        // T2 · başlangıç: 2 saksı, imleç hasat alanında, sayılar + uçan altın; yazısız arayüz.
        list.Add(new Shot
        {
            id = "t2start", sky = 0f, fps = TF, ui = true, textFree = true, cursor = true, cursorOnAim = true, width = TW, height = TH, warmup = S(4), length = S(6.5f),
            build = () =>
            {
                Scenario s = ScenarioPresets.New("T2 başlangıç", "", "", "", 3);
                s.round = 2; s.seed = 3; s.boss = Scenario.NoBoss; s.autoAttack = false; s.aimFixed = true; s.aimX = 5; s.aimZ = 5;
                s.plantHealth = 40;
                ScenarioPresets.Planter(s, ScenarioPresets.Small(), 4, 5); ScenarioPresets.Planter(s, ScenarioPresets.Small(), 5, 4);
                ScenarioPresets.Tile(s, 5, 5, TileModifierType.Fertile, TileRarity.Common); ScenarioPresets.Tile(s, 6, 6, TileModifierType.Damage, TileRarity.Rare);
                ScenarioPresets.Radius(s, 1.2f);
                return s;
            },
            onFrame = f => { if (f == -S(1.5f)) TestAttack.AutoAttack = true; float t = (f + S(4)) / (float)TF; Aim(4.6f + .55f * Mathf.Sin(t * 1.2f), 4.6f + .55f * Mathf.Cos(t * 1.0f)); }
        });

        // T3 · level atlama → kart seçimi: kartlar gelir, imleç birinin üstünden geçip davranış kartını seçer, yeni dağıtım gelir.
        foreach (bool textFree in new[] { false, true })
        {
            CardUI picked = null, first = null;
            list.Add(new Shot
            {
                id = textFree ? "t3cardt" : "t3card", sky = 0f, fps = TF, ui = true, textFree = textFree, cursor = true, width = TW, height = TH, warmup = S(2), length = S(5.2f),
                build = () => Calm7("T3 kart", 6, 7),
                setup = () =>
                {
                    CursorKeyAt(0, Screen01(.62f, .16f));
                    CursorKeyAt(S(.7f), Screen01(.6f, .2f));
                    CursorKeyAt(S(1.45f), () => ScreenOf(first != null ? (RectTransform)first.transform : null) + new Vector2(-30, -40));
                    CursorKeyAt(S(2.05f), () => ScreenOf(first != null ? (RectTransform)first.transform : null) + new Vector2(-30, -40));
                    CursorKeyAt(S(2.75f), () => ScreenOf(picked != null ? (RectTransform)picked.transform : null) + new Vector2(10, -30));
                    CursorKeyAt(S(5.2f), () => ScreenOf(picked != null ? (RectTransform)picked.transform : null) + new Vector2(40, -150));
                },
                onFrame = f =>
                {
                    if (f == S(.15f)) { SetPending(2); GameManager.Instance.StartCardSelection(); }
                    if (f == S(.9f))
                    {
                        var ui = UnityEngine.Object.FindAnyObjectByType<CardSelectionUI>();
                        var slots = Member<List<CardUI>>(ui, "cardSlots") ?? new List<CardUI>();
                        var live = slots.Where(c => c != null && c.gameObject.activeInHierarchy).ToList();
                        picked = live.FirstOrDefault(c => ui.GuaranteedBehaviorOffer != null && c.Offer == ui.GuaranteedBehaviorOffer) ?? (live.Count > 1 ? live[1] : live.FirstOrDefault());
                        first = live.FirstOrDefault(c => c != picked);
                        lines.Add($"INFO {shot.id} cards {live.Count}, picked {picked?.Offer?.Tile?.name}");
                    }
                    if (f == S(1.45f)) Enter(first);
                    if (f == S(2.15f)) Exit(first);
                    if (f == S(2.7f)) Enter(picked);
                    if (f == S(3.05f)) Press(Member<Button>(picked, "button"));
                    if (f == S(3.2f)) Release(Member<Button>(picked, "button"));
                }
            });
        }

        // T4 · kartlar tarlaya düşer: seçilen tile'lar sarı çerçeveyle tek tek belirir (oyunun FreshTileMarkers'ı; kart ekranı
        // açıkken tarla durur). Arayüz çizilmez.
        list.Add(new Shot
        {
            id = "t4tiles", sky = 0f, fps = TF, width = TW, height = TH, zoom = .42f, focus = new Vector2(5, 5), warmup = S(4), length = S(3.6f),
            build = () =>
            {
                Scenario s = Field("T4 tile", 7, 6, 13, .3f, Calm, .2f);
                s.tiles.RemoveAll(t => (t.x == 4 && t.z == 5) || (t.x == 6 && t.z == 4) || (t.x == 5 && t.z == 6));
                s.autoAttack = false; s.plantHealth = 0;
                return s;
            },
            onFrame = f =>
            {
                if (f == -2) { SetPending(3); GameManager.Instance.StartCardSelection(); }
                void Drop(int x, int z, TileModifierType type, TileRarity rarity)
                {
                    GroundCell cell = TestField.Ground(new GridPosition(x, z));
                    TileModifierSO tile = LabCatalog.Tile(type, rarity);
                    if (cell == null || tile == null) { lines.Add($"WARN t4 drop {x},{z}"); return; }
                    cell.ApplyModifier(tile);
                    var applied = typeof(ProgressionManager).GetField("roundAppliedCells", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(ProgressionManager.Instance) as List<GroundCell>;
                    if (!applied.Contains(cell)) applied.Add(cell);
                }
                if (f == S(.35f)) Drop(4, 5, TileModifierType.Explosive, TileRarity.Legendary);
                if (f == S(1.1f)) Drop(6, 4, TileModifierType.Electric, TileRarity.Epic);
                if (f == S(1.85f)) Drop(5, 6, TileModifierType.Tornado, TileRarity.Rare);
            }
        });

        // T5 · saksı dükkânı: imleç bir saksı kartını seçer, ayrıntı açılır, SATIN AL'a basar.
        foreach (bool textFree in new[] { false, true })
        {
            PlanterShopPanelUI shop = null;
            RectTransform card = null; Button cardButton = null, buy = null;
            list.Add(new Shot
            {
                id = textFree ? "t5shopt" : "t5shop", sky = 0f, fps = TF, ui = true, textFree = textFree, cursor = true, width = TW, height = TH, warmup = S(2), length = S(3.6f),
                build = () => { Scenario s = Calm7("T5 dükkân", 8, 17); s.gold = s.iron = s.stone = 40000; return s; },
                setup = () =>
                {
                    // Geç run dükkânı: ağaçtaki saksı kilitleri açık (yoksa kartların çoğu "kilitli").
                    SkillTreeManager tree = SkillTreeManager.Instance;
                    int bought = 0;
                    for (int pass = 0; pass < 8; pass++)
                        foreach (SkillNodeSO node in tree.AllNodes)
                            if (tree.TryUpgrade(node)) bought++;
                    lines.Add($"INFO {shot.id} tree bought {bought}");
                    GameManager.Instance.SetState(GameStates.Shop);
                    UnityEngine.Object.FindAnyObjectByType<UIManager>().OpenPlacementShop();
                    shop = UnityEngine.Object.FindAnyObjectByType<PlanterShopPanelUI>(FindObjectsInactive.Include);
                    var cards = shop != null ? typeof(PlanterShopPanelUI).GetField("cards", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(shop) as System.Collections.IList : null;
                    object chosen = null;
                    if (cards != null)
                        foreach (object c in cards)
                        {
                            var data = c.GetType().GetField("data").GetValue(c) as PlanterSO;
                            if (data != null && data.IsUnlocked && data.sizeX * data.sizeZ >= 4) { chosen = c; break; }
                        }
                    if (chosen == null && cards != null && cards.Count > 1) chosen = cards[1];
                    card = chosen?.GetType().GetField("rect").GetValue(chosen) as RectTransform;
                    cardButton = chosen?.GetType().GetField("button").GetValue(chosen) as Button;
                    buy = Member<Button>(shop, "buyButton");
                    lines.Add($"INFO {shot.id} shop {(shop != null)} card {(card != null)} buy {(buy != null)}");
                    CursorKeyAt(0, Screen01(.5f, .12f));
                    CursorKeyAt(S(.9f), () => ScreenOf(card) + new Vector2(8, -20));
                    CursorKeyAt(S(1.5f), () => ScreenOf(card) + new Vector2(8, -20));
                    CursorKeyAt(S(2.45f), () => ScreenOf(buy ? (RectTransform)buy.transform : null) + new Vector2(10, -6));
                    CursorKeyAt(S(3.6f), () => ScreenOf(buy ? (RectTransform)buy.transform : null) + new Vector2(10, -6));
                },
                onFrame = f =>
                {
                    if (f == S(.85f)) Enter(cardButton);
                    if (f == S(1.15f)) Press(cardButton);
                    if (f == S(1.3f)) Release(cardButton);
                    if (f == S(1.7f)) Exit(cardButton);
                    if (f == S(2.4f)) Enter(buy);
                    if (f == S(2.75f)) Press(buy);
                    // Satın alma yerleştirmeye geçer (fare olmadan hayalet saksı tarla dışında kalırdı): çekim basışta biter.
                }
            });
        }

        // T5L · saksı iner: dolu tarlada 2×2 boşluğa büyük saksı yerleşir (oyunun kendi yerleştirme yolu).
        list.Add(new Shot
        {
            id = "t5land", sky = 0f, fps = TF, width = TW, height = TH, zoom = .55f, focus = new Vector2(5.5f, 5.5f), warmup = S(4), length = S(3.2f),
            build = () =>
            {
                Scenario s = ScenarioPresets.New("T5L iniş", "", "", "", 7);
                s.round = 8; s.seed = 5; s.boss = Scenario.NoBoss; s.autoAttack = false; s.aimFixed = true; s.aimX = 2; s.aimZ = 2; s.plantHealth = 0;
                for (int x = 2; x <= 8; x++)
                    for (int z = 2; z <= 8; z++)
                        if (!((x == 5 || x == 6) && (z == 5 || z == 6))) ScenarioPresets.Planter(s, ScenarioPresets.Small(), x, z);
                foreach (var (x, z, type) in new[] { (4, 5, TileModifierType.Explosive), (7, 6, TileModifierType.Fertile), (5, 7, TileModifierType.Electric), (6, 4, TileModifierType.Crystal), (3, 3, TileModifierType.Damage), (8, 8, TileModifierType.Fertile) })
                    ScenarioPresets.Tile(s, x, z, type, TileRarity.Epic);
                return s;
            },
            onFrame = f =>
            {
                if (f != S(.4f)) return;
                PlanterSO big = LabCatalog.Planter(ScenarioPresets.LargePlanter(2, 2));
                Result r = TestField.PlacePlanter(big, new GridPosition(5, 5), 0, out PlanterBrain _);
                lines.Add($"{(r.Ok ? "INFO" : "FAIL")} t5land place {big?.name}: {r.Message}");
            }
        });

        // T6 · yetenek ağacı: ağacın bir kısmı alınmış; imleç alınabilir düğümleri tek tek seçip satın alır.
        foreach (bool textFree in new[] { false, true })
        {
            var nodes = new List<SkillNodeUI>();
            list.Add(new Shot
            {
                id = textFree ? "t6treet" : "t6tree", fps = TF, ui = true, textFree = textFree, cursor = true, width = TW, height = TH, warmup = S(2.5f), length = S(4.8f),
                build = () => { Scenario s = Field("T6 ağaç", 7, 14, 5, .65f, Calm); s.gold = s.iron = s.stone = 6000; return s; },
                setup = () =>
                {
                    SkillTreeManager tree = SkillTreeManager.Instance;
                    int bought = 0;
                    for (int pass = 0; pass < 4 && bought < 22; pass++)
                        foreach (SkillNodeSO node in tree.AllNodes)
                            if (bought < 22 && tree.TryUpgrade(node)) bought++;
                    UnityEngine.Object.FindAnyObjectByType<UIManager>().OpenSkillShop();
                    CursorKeyAt(0, Screen01(.56f, .3f));
                },
                onFrame = f =>
                {
                    if (f == -S(2f)) TreeZoom(.95f);
                    if (f == -1)
                    {
                        // Ekranın ortasına en yakın, alınabilir 4 düğüm; ortadan dışa doğru bir yol.
                        Vector2 center = Screen01(.5f, .5f);
                        nodes.Clear();
                        nodes.AddRange(UnityEngine.Object.FindObjectsByType<SkillNodeUI>(FindObjectsSortMode.None)
                            .Where(n => n.isActiveAndEnabled && Member<Button>(n, "button") is Button b && b.interactable)
                            .Select(n => (n, p: ScreenOf((RectTransform)n.transform)))
                            .Where(x => x.p.x > TW * .12f && x.p.x < TW * .88f && x.p.y > TH * .14f && x.p.y < TH * .86f)
                            .OrderBy(x => (x.p - center).sqrMagnitude).Take(4).Select(x => x.n));
                        lines.Add($"INFO {shot.id} buyable nodes on screen: {nodes.Count}");
                        for (int i = 0; i < nodes.Count; i++)
                        {
                            SkillNodeUI n = nodes[i];
                            int arrive = S(.55f + i * 1.0f);
                            CursorKeyAt(arrive, () => ScreenOf((RectTransform)n.transform) + new Vector2(6, -10));
                            CursorKeyAt(arrive + S(.45f), () => ScreenOf((RectTransform)n.transform) + new Vector2(6, -10));
                        }
                    }
                    for (int i = 0; i < nodes.Count; i++)
                    {
                        int arrive = S(.55f + i * 1.0f);
                        Button b = Member<Button>(nodes[i], "button");
                        if (f == arrive - S(.08f)) Enter(nodes[i]);
                        if (f == arrive + S(.15f)) Press(b);
                        if (f == arrive + S(.25f)) Release(b);
                        if (f == arrive + S(.5f)) Exit(nodes[i]);
                    }
                }
            });
        }

        // T7 · orta oyun: tarla büyümüş, sürekli hasat, ara sıra patlama / elektrik.
        list.Add(new Shot
        {
            id = "t7mid", sky = 0f, fps = TF, width = TW, height = TH, zoom = .62f, focus = new Vector2(5, 5), warmup = S(4), length = S(4.5f),
            build = () => { Scenario s = Field("T7 orta", 7, 10, 3, .7f, Deco); Lively(s, 5f); return s; },
            onFrame = f => { float t = (f + S(4)) / (float)TF; Aim(5 + 1.2f * Mathf.Sin(t * .8f), 5 + 1.0f * Mathf.Sin(t * .55f + 1f)); }
        });

        // T9 · Eri konuşur: "Mmm…" (kota dönemi tutunca oyundaki tepkinin metni). Gezegendeki Eri animasyonu yalnız pencere odaktayken
        // oynar (GreenhouseMascot, Application.isFocused) ve batch kipte görünmez; bu yüzden oyunun konuşma kutusu kullanılır:
        // büyük (Eri tablosu) ve küçük (round içi) kutu. Arayüz yazısız, kutunun yazısı kalır.
        foreach (var (id, size) in new[] { ("t9eri", DialogueSize.Big), ("t9eris", DialogueSize.Small) })
            list.Add(new Shot
            {
                id = id, sky = 0f, fps = TF, ui = true, textFree = true, keepMascot = true, width = TW, height = TH, warmup = S(4), length = S(5f),
                build = () => { Scenario s = Field("T9 Eri", 7, 15, 9, .7f, Deco, .3f); Busy(s, 4f); s.gold = 1840; s.iron = 620; s.stone = 410; return s; },
                setup = () =>
                {
                    // Batch kipte yönetici kendiliğinden kurulmaz (DialogueDirector.Boot); kutuları kurulduktan sonra dokuya çizilsin.
                    DialogueDirector.Ensure();
                    Camera cam = Camera.main;
                    foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(c => c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay))
                    { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + .05f; }
                    LiftCanvases();
                },
                onFrame = f =>
                {
                    float t = (f + S(4)) / (float)TF; Aim(5 + 1.4f * Mathf.Sin(t * .8f), 5 + 1.2f * Mathf.Cos(t * .55f));
                    if (f == S(.3f))
                    {
                        var entry = new DialogueEntry { id = "trailer.mmm", size = size, frequency = DialogueFrequency.Repeat, lines = new[] { new DialogueLine { textKey = "react.period.0" } } };
                        DialogueDirector.Instance.EditorPlay(entry, false);
                    }
                }
            });

        // T10 / T11 · Sınamalar: Don Cephesi tipisi, Sert Kabuk kum fırtınası; yoğun hasat.
        foreach (var (id, asset, seed) in new[] { ("t10frost", "DonCephesi_V1", 13), ("t11sand", "SertKabuk_V1", 31) })
            list.Add(new Shot
            {
                id = id, sky = 0f, fps = TF, width = TW, height = TH, zoom = .62f, focusWorld = TowardCurtain(.4f), boss = $"Assets/ScriptableObjects/SegmentEvents/DengeV1/{asset}.asset",
                warmup = S(6), length = S(4.2f),
                build = () => { Scenario s = Field(id, 9, 12, seed, .6f, Deco); Lively(s, 4f); return s; },
                onFrame = f => { float t = (f + S(6)) / (float)TF; Aim(5 + 1.3f * Mathf.Sin(t * .7f), 5 + 1.1f * Mathf.Cos(t * .5f)); }
            });

        // T12 · geç oyun ödülleri: hilal, yankı meteoru, anten hatları, kritik ark.
        list.Add(new Shot
        {
            id = "t12late", sky = 0f, fps = TF, width = TW, height = TH, zoom = .58f, focus = new Vector2(4.5f, 4.5f), warmup = S(4), length = S(4.5f),
            build = () =>
            {
                Scenario s = Field("T12 geç", 9, 34, 41, .6f, Deco, .3f);
                Lively(s, 4f); ScenarioPresets.Radius(s, ScenarioPresets.ThreeByThree);
                foreach (string id in new[] { "hilal_darbesi", "buyuyen_ay", "hasat_yankisi", "elektrik_anteni", "iletken_hat", "kritik_ark" }) ScenarioPresets.Reward(s, id);
                return s;
            },
            onFrame = f => { float t = (f + S(4)) / (float)TF; Aim(4.5f + 1.1f * Mathf.Sin(t * .9f), 4.5f + 1.0f * Mathf.Cos(t * .65f)); }
        });

        // T13 · kasırga + bumerang tarlayı süpürür.
        list.Add(new Shot
        {
            id = "t13tornado", sky = 0f, fps = TF, width = TW, height = TH, zoom = .56f, focus = new Vector2(5, 5), warmup = S(4), length = S(4.2f),
            build = () =>
            {
                Scenario s = Field("T13 kasırga", 7, 18, 23, .2f, Calm);
                for (int x = 3; x <= 7; x++) for (int z = 3; z <= 7; z++)
                    if ((x + z) % 2 == 0) ScenarioPresets.Tile(s, x, z, (x * 3 + z) % 4 == 0 ? TileModifierType.Boomerang : TileModifierType.Tornado, TileRarity.Legendary);
                ScenarioPresets.Boost(s, StatType.TornadoChance); ScenarioPresets.Boost(s, StatType.BoomerangChance);
                ScenarioPresets.Radius(s, 2.5f); s.plantHealth = 1; s.autoAttack = true;
                return s;
            },
            onFrame = f => { float t = (f + S(4)) / (float)TF; Aim(5 + .8f * Mathf.Sin(t * .9f), 5 + .7f * Mathf.Cos(t * .6f)); }
        });

        // T14 · doruk: 9×9 dolu tarla, parsellerin yarısı efsanevi patlama / elektrik; tek vuruş bütün tarlayı zincirle sarar,
        // tarla yeniden büyür, ikinci vuruş. Geniş kadraj.
        list.Add(new Shot
        {
            id = "t14climax", sky = 0f, fps = TF, width = TW, height = TH, zoom = .76f, focus = new Vector2(5, 5), warmup = S(5), length = S(7f),
            build = () =>
            {
                Scenario s = Field("T14 doruk", 9, 24, 41, 0f, Calm, .3f);
                uint r = 977u;
                int Next(int n) { r = r * 1664525u + 1013904223u; return (int)((r >> 8) % (uint)n); }
                for (int x = 1; x <= 9; x++)
                    for (int z = 1; z <= 9; z++)
                    {
                        int roll = Next(100);
                        if (roll < 42) ScenarioPresets.Tile(s, x, z, TileModifierType.Explosive, TileRarity.Legendary);
                        else if (roll < 60) ScenarioPresets.Tile(s, x, z, TileModifierType.Electric, TileRarity.Legendary);
                        else if (roll < 75) ScenarioPresets.Tile(s, x, z, Calm[Next(Calm.Length)], (TileRarity)Next(4), Next(3));
                    }
                ScenarioPresets.Boost(s, StatType.ExplosionChance); ScenarioPresets.Boost(s, StatType.ElectricChance);
                ScenarioPresets.Radius(s, ScenarioPresets.OneCell);
                ScenarioPresets.Stat(s, StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, 8f);
                s.plantHealth = 1; s.autoAttack = false;
                ScenarioPresets.Reward(s, "zincir_hasat"); ScenarioPresets.Reward(s, "artci_patlama");
                return s;
            },
            onFrame = f =>
            {
                if (f == S(.3f)) Attack(5, 5);
                if (f == S(4.4f)) Attack(3, 7);
            }
        });

        // ---- Patlama paketi (10 Aralık, kullanıcı v1 sonrası: "hızlı hızlı agresif, pat pat pat, önde her şey gözüksün"). ----
        // Her klip kısa (2,2 sn); 0,3. saniyede patlama parselindeki canlı bir bitkiye vurulur → zincir garantili. Yakın kadraj.
        Shot Burst(string id, Func<Scenario> build, float zoom, Vector2 focus, string boss = null, bool ui = false, float second = -1f)
        {
            return new Shot
            {
                id = id, sky = 0f, fps = TF, ui = ui, textFree = ui, width = TW, height = TH, zoom = zoom, focus = focus, warmup = S(4), length = S(second > 0 ? second + 1.6f : 2.2f),
                boss = boss == null ? null : $"Assets/ScriptableObjects/SegmentEvents/DengeV1/{boss}.asset",
                build = build,
                onFrame = f =>
                {
                    if (f == S(.3f)) AttackBehaviorNear(focus);
                    if (second > 0 && f == S(second)) AttackBehaviorNear(focus + new Vector2(1.5f, -1.5f));
                }
            };
        }
        Scenario Electric(string name, int seed)
        {
            Scenario s = Chain(name, seed, true);
            foreach (ScenarioTile t in s.tiles) if (t.type == TileModifierType.Explosive && t.rarity == TileRarity.Legendary) t.type = TileModifierType.Electric;
            return s;
        }
        Scenario Dense(string name, int seed, int open = 9)
        {
            Scenario s = Field(name, open, 24, seed, 0f, Calm, .3f);
            uint r = (uint)seed * 2654435761u + 977u;
            int Next(int n) { r = r * 1664525u + 1013904223u; return (int)((r >> 8) % (uint)n); }
            int lo = 5 - open / 2, hi = 5 + open / 2;
            for (int x = lo; x <= hi; x++)
                for (int z = lo; z <= hi; z++)
                {
                    int roll = Next(100);
                    if (roll < 45) ScenarioPresets.Tile(s, x, z, TileModifierType.Explosive, TileRarity.Legendary);
                    else if (roll < 65) ScenarioPresets.Tile(s, x, z, TileModifierType.Electric, TileRarity.Legendary);
                    else if (roll < 80) ScenarioPresets.Tile(s, x, z, Calm[Next(Calm.Length)], (TileRarity)Next(4), Next(3));
                }
            ScenarioPresets.Boost(s, StatType.ExplosionChance); ScenarioPresets.Boost(s, StatType.ElectricChance);
            ScenarioPresets.Radius(s, ScenarioPresets.OneCell);
            s.plantHealth = 1; s.autoAttack = false;
            ScenarioPresets.Reward(s, "zincir_hasat"); ScenarioPresets.Reward(s, "artci_patlama");
            return s;
        }
        list.Add(Burst("b1close", () => Chain("B1 yakın", 7), .44f, new Vector2(5, 5)));
        list.Add(Burst("b2elec", () => Electric("B2 elektrik", 19), .5f, new Vector2(5.5f, 5.5f)));
        list.Add(Burst("b3frost", () => { Scenario s = Dense("B3 don", 61); return s; }, .62f, new Vector2(5, 5), "DonCephesi_V1"));
        list.Add(Burst("b4sand", () => { Scenario s = Dense("B4 kabuk", 73); return s; }, .62f, new Vector2(5, 5), "SertKabuk_V1"));
        list.Add(Burst("b5wide", () => Dense("B5 geniş", 41), .78f, new Vector2(5, 5)));
        list.Add(Burst("b6wide2", () => Dense("B6 geniş", 88), .66f, new Vector2(4.5f, 5.5f), second: 1.1f));
        list.Add(Burst("b7dense7", () => Dense("B7 yedi", 23, 7), .52f, new Vector2(5, 5)));
        list.Add(Burst("b8late", () =>
        {
            Scenario s = Dense("B8 geç", 51);
            foreach (string id in new[] { "hilal_darbesi", "buyuyen_ay", "hasat_yankisi", "elektrik_anteni", "iletken_hat", "kritik_ark" }) ScenarioPresets.Reward(s, id);
            ScenarioPresets.Stat(s, StatType.CritChance, StatTarget.Player, ModifierOperation.Set, .5f);
            return s;
        }, .6f, new Vector2(5, 5)));
        list.Add(Burst("b9hud", () => { Scenario s = Dense("B9 hud", 37, 7); s.gold = 1840; s.iron = 620; s.stone = 410; return s; }, .85f, new Vector2(5, 5), ui: true));
        // B10 · kritik vuruş: dev sayılar, yakın kadraj, sürekli vuruş.
        list.Add(new Shot
        {
            id = "b10crit", sky = 0f, fps = TF, width = TW, height = TH, zoom = .45f, focus = new Vector2(5, 5), warmup = S(4), length = S(2.6f),
            build = () =>
            {
                Scenario s = Field("B10 kritik", 7, 20, 15, .5f, Deco, .4f);
                s.autoAttack = true; s.plantHealth = 0; ScenarioPresets.Radius(s, 2.2f);
                ScenarioPresets.Stat(s, StatType.HarvestDamage, StatTarget.Player, ModifierOperation.MorePercent, 25f);
                ScenarioPresets.Stat(s, StatType.AttackSpeed, StatTarget.Player, ModifierOperation.MorePercent, 8f);
                ScenarioPresets.Stat(s, StatType.PlantSpawnRate, StatTarget.Planter, ModifierOperation.MorePercent, 8f);
                ScenarioPresets.Stat(s, StatType.CritChance, StatTarget.Player, ModifierOperation.Set, 1f);
                return s;
            },
            onFrame = f => { float t = (f + S(4)) / (float)TF; Aim(5 + .5f * Mathf.Sin(t * 1.6f), 5 + .5f * Mathf.Cos(t * 1.3f)); }
        });

        // T6F · yetenek ağacı, hızlı: az düğüm alınmış (sınırda çok alınabilir düğüm), 6 alım art arda (0,42 sn arayla).
        {
            var nodes = new List<SkillNodeUI>();
            list.Add(new Shot
            {
                id = "t6fast", fps = TF, ui = true, cursor = true, width = TW, height = TH, warmup = S(2.5f), length = S(3.4f),
                build = () => { Scenario s = Field("T6F ağaç", 7, 14, 5, .65f, Calm); s.gold = s.iron = s.stone = 9000; return s; },
                setup = () =>
                {
                    SkillTreeManager tree = SkillTreeManager.Instance;
                    int bought = 0;
                    for (int pass = 0; pass < 2 && bought < 8; pass++)
                        foreach (SkillNodeSO node in tree.AllNodes)
                            if (bought < 8 && tree.TryUpgrade(node)) bought++;
                    UnityEngine.Object.FindAnyObjectByType<UIManager>().OpenSkillShop();
                    CursorKeyAt(0, Screen01(.5f, .45f));
                },
                onFrame = f =>
                {
                    if (f == -S(2f)) TreeZoom(.8f);
                    if (f == -1)
                    {
                        nodes.Clear();
                        var all = UnityEngine.Object.FindObjectsByType<SkillNodeUI>(FindObjectsSortMode.None)
                            .Where(n => n.isActiveAndEnabled && Member<Button>(n, "button") is Button b && b.interactable)
                            .Select(n => (n, p: ScreenOf((RectTransform)n.transform)))
                            .Where(x => x.p.x > TW * .1f && x.p.x < TW * .9f && x.p.y > TH * .12f && x.p.y < TH * .85f).ToList();
                        // Yakın komşu sırası: imleç kısa yollarla gezer.
                        Vector2 at = Screen01(.5f, .45f);
                        while (all.Count > 0 && nodes.Count < 6)
                        {
                            var next = all.OrderBy(x => (x.p - at).sqrMagnitude).First();
                            nodes.Add(next.n); at = next.p; all.Remove(next);
                        }
                        lines.Add($"INFO {shot.id} buyable nodes on screen: {nodes.Count}");
                        for (int i = 0; i < nodes.Count; i++)
                        {
                            SkillNodeUI n = nodes[i];
                            int arrive = S(.3f + i * .48f);
                            CursorKeyAt(arrive, () => ScreenOf((RectTransform)n.transform) + new Vector2(6, -10));
                            CursorKeyAt(arrive + S(.2f), () => ScreenOf((RectTransform)n.transform) + new Vector2(6, -10));
                        }
                    }
                    for (int i = 0; i < nodes.Count; i++)
                    {
                        int arrive = S(.3f + i * .48f);
                        Button b = Member<Button>(nodes[i], "button");
                        if (f == arrive - S(.05f)) Enter(nodes[i]);
                        if (f == arrive + S(.05f)) Press(b);
                        if (f == arrive + S(.12f)) Release(b);
                        if (f == arrive + S(.32f)) Exit(nodes[i]);
                    }
                }
            });
        }

        // ---- v3 (10 Aralık, kullanıcı: "oyun sonu ekranı, grid, map, UI göster; tarla hep aynı boy olmasın") ----
        // Farklı boyda tarlada patlama: 5×5 ve 11×11.
        list.Add(Burst("b11small", () => Dense("B11 küçük", 17, 5), .4f, new Vector2(5, 5)));
        list.Add(Burst("b12huge", () => Dense("B12 dev", 29, 11), 1f, new Vector2(5, 5)));

        // T16 · tarla büyür: 3×3'ten 11×11'e, oyunun kendi açılma efekti (GridUnlockFeel: halkalar yerden yükselir, kamera geri
        // çekilir). Yeni hücrelere saksılar iner. Kamera oyunun kendi çerçevesinde (zoom yok).
        {
            var pending = new List<(int frame, int x, int z)>();
            list.Add(new Shot
            {
                id = "t16grow", sky = 0f, fps = TF, width = TW, height = TH, warmup = S(3), length = S(7.5f),
                build = () =>
                {
                    Scenario s = ScenarioPresets.New("T16 büyüme", "", "", "", 3);
                    s.round = 6; s.seed = 4; s.boss = Scenario.NoBoss; s.autoAttack = false; s.aimFixed = true; s.aimX = 5; s.aimZ = 5; s.plantHealth = 0;
                    for (int x = 4; x <= 6; x++) for (int z = 4; z <= 6; z++) ScenarioPresets.Planter(s, ScenarioPresets.Small(), x, z);
                    ScenarioPresets.Tile(s, 5, 5, TileModifierType.Explosive, TileRarity.Legendary); ScenarioPresets.Tile(s, 4, 6, TileModifierType.Fertile, TileRarity.Epic);
                    return s;
                },
                setup = () => pending.Clear(),
                onFrame = f =>
                {
                    int[] sizes = { 5, 7, 9, 11 };
                    for (int i = 0; i < sizes.Length; i++)
                    {
                        if (f != S(.3f + i * 1.7f)) continue;
                        Result r = TestField.SetGridSize(sizes[i]);
                        if (!r.Ok) lines.Add($"WARN t16 grow {sizes[i]}: {r.Message}");
                        // Yeni halkaya saksılar: açılmadan 0,8 sn sonra, kenar boyunca sırayla (hepsi değil: tarla dolu ama nefes alır).
                        int half = sizes[i] / 2, prev = half - 1, k = 0;
                        for (int x = 5 - half; x <= 5 + half; x++)
                            for (int z = 5 - half; z <= 5 + half; z++)
                            {
                                if (Mathf.Max(Mathf.Abs(x - 5), Mathf.Abs(z - 5)) <= prev) continue;
                                if (((x * 7 + z * 3) % 3) == 0) continue;
                                pending.Add((f + S(.75f) + (k++ % 12) * 2, x, z));
                            }
                    }
                    foreach (var p in pending.Where(p => p.frame == f).ToList())
                    {
                        PlanterSO small = LabCatalog.Planter(ScenarioPresets.Small());
                        if (TestField.PlanterAt(new GridPosition(p.x, p.z)) == null) TestField.PlacePlanter(small, new GridPosition(p.x, p.z), 0, out PlanterBrain _);
                    }
                }
            });
        }

        // T17 · round sonu → harita / önizleme: hazırlık ekranı açılır, sonra harita (ÖNİZLEME). Yazılı arayüz.
        list.Add(new Shot
        {
            id = "t17map", sky = 0f, fps = TF, ui = true, cursor = true, width = TW, height = TH, warmup = S(2), length = S(4.2f),
            build = () => { Scenario s = Field("T17 harita", 9, 14, 21, .7f, Deco, .3f); s.autoAttack = false; s.plantHealth = 0; s.gold = 1840; s.iron = 620; s.stone = 410; return s; },
            setup = () => { CursorKeyAt(0, Screen01(.7f, .3f)); CursorKeyAt(S(4.2f), Screen01(.55f, .45f)); },
            onFrame = f =>
            {
                if (f == S(.1f)) { SetPending(0); GameManager.Instance.ShowRoundEnd(); }
                if (f == S(1.6f)) UnityEngine.Object.FindAnyObjectByType<UIManager>().OpenRoundPreview();
            }
        });

        // T18 · Sınama ödülü: oyunun ödül ekranı (3 kart), imleç birini seçer.
        {
            Button chosen = null;
            list.Add(new Shot
            {
                id = "t18reward", sky = 0f, fps = TF, ui = true, cursor = true, width = TW, height = TH, warmup = S(2), length = S(4.2f),
                build = () => { Scenario s = Field("T18 ödül", 9, 9, 33, .7f, Deco, .3f); s.autoAttack = false; s.plantHealth = 0; return s; },
                setup = () => { CursorKeyAt(0, Screen01(.5f, .15f)); },
                onFrame = f =>
                {
                    if (f == S(.1f))
                    {
                        SetPending(0);
                        int round = TestRewards.NextBossRound(RoundManager.Instance, Mathf.Max(1, RoundManager.Instance.CurrentRound - 1));
                        Result r = TestRewards.OpenNormalOffer(round);
                        lines.Add($"{(r.Ok ? "INFO" : "FAIL")} t18 offer R{round}: {r.Message}");
                        SetPending(0);
                    }
                    if (f == S(1.0f))
                    {
                        var panel = UnityEngine.Object.FindAnyObjectByType<BossRewardPanelUI>();
                        var cards = panel != null ? typeof(BossRewardPanelUI).GetField("cards", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(panel) as System.Collections.IList : null;
                        var buttons = new List<Button>();
                        if (cards != null) foreach (object c in cards) if (c.GetType().GetField("button").GetValue(c) is Button b && b.isActiveAndEnabled) buttons.Add(b);
                        lines.Add($"INFO t18 reward cards {buttons.Count}");
                        if (buttons.Count > 0)
                        {
                            Button first = buttons[0]; chosen = buttons[Mathf.Min(1, buttons.Count - 1)];
                            CursorKeyAt(S(1.6f), () => ScreenOf((RectTransform)first.transform) + new Vector2(10, -6));
                            CursorKeyAt(S(2.1f), () => ScreenOf((RectTransform)first.transform) + new Vector2(10, -6));
                            CursorKeyAt(S(2.8f), () => ScreenOf((RectTransform)chosen.transform) + new Vector2(10, -6));
                            CursorKeyAt(S(4.2f), () => ScreenOf((RectTransform)chosen.transform) + new Vector2(10, -6));
                        }
                    }
                    if (f == S(2.75f)) Enter(chosen);
                    if (f == S(3.1f)) Press(chosen);
                    if (f == S(3.25f)) Release(chosen);
                }
            });
        }

        // T19 · run sonu: zafer ekranı (oyunun RunCompleteUI'si: tablo + kalıcı açılanlar).
        list.Add(new Shot
        {
            id = "t19win", sky = 0f, fps = TF, ui = true, width = TW, height = TH, warmup = S(2), length = S(4f),
            build = () =>
            {
                Scenario s = Field("T19 zafer", 9, 50, 45, .7f, Deco, .4f); s.autoAttack = false; s.plantHealth = 0;
                foreach (string id in new[] { "hilal_darbesi", "buyuyen_ay", "hasat_yankisi", "elektrik_anteni", "iletken_hat", "kritik_ark", "zincir_hasat", "artci_patlama" }) ScenarioPresets.Reward(s, id);
                return s;
            },
            onFrame = f =>
            {
                if (f != S(.1f)) return;
                // Tablo boş görünmesin (ilk çekimde skor / süre 0 idi): tam bir run'ın değerleri.
                var any = BindingFlags.Instance | BindingFlags.NonPublic;
                typeof(HarvestScoreManager).GetField("totalScore", any)?.SetValue(HarvestScoreManager.Instance, 1284560L);
                typeof(RunClock).GetField("<ActiveGameSeconds>k__BackingField", any)?.SetValue(RunClock.Instance, 3112d);
                typeof(RoundManager).GetField("<Outcome>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(RoundManager.Instance, RunOutcome.Victory);
                GameManager.Instance.CompleteRun();
            }
        });

        // T20 · kapris olayı: tarlada olay (Gezgin Bereket / İstilacı Filiz) + hareketli hasat.
        foreach (var (id, kind) in new[] { ("t20bounty", FieldEventKind.WanderingBounty), ("t20sprout", FieldEventKind.InvasiveSprout) })
            list.Add(new Shot
            {
                id = id, sky = 0f, fps = TF, width = TW, height = TH, zoom = .6f, focus = new Vector2(5, 5), warmup = S(4), length = S(4f),
                build = () => { Scenario s = Field(id, 9, 18, 52, .6f, Deco, .3f); Lively(s, 4f); return s; },
                setup = () => { Result r = TestEvents.StartEvent(kind, 0f, 7); lines.Add($"{(r.Ok ? "INFO" : "WARN")} {shot.id} event: {r.Message}"); },
                onFrame = f => { float t = (f + S(4)) / (float)TF; Aim(5 + 1.3f * Mathf.Sin(t * .8f), 5 + 1.1f * Mathf.Cos(t * .55f)); }
            });

        // ---- v5 içerik paketi (14 Aralık, kullanıcı: "saksı yerleşimi, resonance, griddeki modifier'lar, grid UI / map görünsün") ----
        // C1 · saksı yerleştirme + rezonans: dolu 7×7 tarlada dört boşluk; imleç her boşluğa gider, oyunun yerleştirme yoluyla saksı iner.
        // Boşlukların altındaki parseller aynı türden: büyük saksı oturunca oyunun kendi rezonans patlaması (RESONANCE) oynar.
        {
            var drops = new (int frame, int x, int z, int sx, int sz)[]
            {
                (S(.55f), 4, 2, 2, 3), (S(1.35f), 5, 5, 2, 2), (S(2.15f), 3, 4, 1, 3), (S(2.95f), 7, 3, 1, 2),
            };
            var holeTiles = new Dictionary<(int, int), TileModifierType>();
            void Hole(int x0, int z0, int sx, int sz, TileModifierType type)
            {
                for (int x = x0; x < x0 + sx; x++) for (int z = z0; z < z0 + sz; z++) holeTiles[(x, z)] = type;
            }
            Hole(4, 2, 2, 3, TileModifierType.Fertile); Hole(5, 5, 2, 2, TileModifierType.Explosive);
            Hole(3, 4, 1, 3, TileModifierType.Crystal); Hole(7, 3, 1, 2, TileModifierType.Electric);
            list.Add(new Shot
            {
                id = "c1place", sky = 0f, fps = TF, width = TW, height = TH, cursor = true, keepResonanceText = true, zoom = .62f, focus = new Vector2(5, 4.5f),
                warmup = S(4), length = S(4.6f),
                build = () =>
                {
                    Scenario s = ScenarioPresets.New("C1 yerleştir", "", "", "", 7);
                    s.round = 9; s.seed = 6; s.boss = Scenario.NoBoss; s.autoAttack = false; s.aimFixed = true; s.aimX = 8; s.aimZ = 8; s.plantHealth = 0;
                    for (int x = 2; x <= 8; x++)
                        for (int z = 2; z <= 8; z++)
                            if (!holeTiles.ContainsKey((x, z))) ScenarioPresets.Planter(s, ScenarioPresets.Small(), x, z);
                    foreach (var kv in holeTiles) ScenarioPresets.Tile(s, kv.Key.Item1, kv.Key.Item2, kv.Value, TileRarity.Epic, 1);
                    foreach (var (x, z, type) in new[] { (2, 2, TileModifierType.Damage), (8, 7, TileModifierType.Fertile), (2, 8, TileModifierType.Tornado), (8, 2, TileModifierType.Crystal), (6, 8, TileModifierType.Explosive) })
                        ScenarioPresets.Tile(s, x, z, type, TileRarity.Rare);
                    return s;
                },
                setup = () =>
                {
                    CursorKeyAt(0, Screen01(.62f, .2f));
                    foreach (var d in drops)
                    {
                        Vector2 center = new(d.x + (d.sx - 1) * .5f, d.z + (d.sz - 1) * .5f);
                        CursorKeyAt(d.frame - S(.12f), () => ScreenOfWorld(Cell(center.x, center.y)));
                        CursorKeyAt(d.frame + S(.15f), () => ScreenOfWorld(Cell(center.x, center.y)));
                    }
                },
                onFrame = f =>
                {
                    foreach (var d in drops)
                    {
                        if (f != d.frame) continue;
                        PlanterSO planter = LabCatalog.Planter(ScenarioPresets.LargePlanter(d.sx, d.sz));
                        Result r = TestField.PlacePlanter(planter, new GridPosition(d.x, d.z), 0, out PlanterBrain _);
                        if (!r.Ok) lines.Add($"WARN c1place {d.sx}x{d.sz} @{d.x},{d.z}: {r.Message}");
                    }
                }
            });
        }

        // C2 · kart tarlaya düşer → rezonans: saksıların altına aynı türden parseller sırayla iner (round içinde, oyunun ApplyModifier
        // yolu); eşik geçilince saksı rezonansla parlar.
        list.Add(new Shot
        {
            id = "c2res", sky = 0f, fps = TF, width = TW, height = TH, keepResonanceText = true, zoom = .5f, focus = new Vector2(5.5f, 5.5f), warmup = S(4), length = S(3.6f),
            build = () =>
            {
                Scenario s = ScenarioPresets.New("C2 rezonans", "", "", "", 7);
                s.round = 12; s.seed = 8; s.boss = Scenario.NoBoss; s.autoAttack = false; s.aimFixed = true; s.aimX = 2; s.aimZ = 2; s.plantHealth = 0;
                ScenarioPresets.Planter(s, ScenarioPresets.LargePlanter(2, 3), 5, 4);
                ScenarioPresets.Planter(s, ScenarioPresets.LargePlanter(2, 2), 3, 5);
                for (int x = 2; x <= 8; x++)
                    for (int z = 2; z <= 8; z++)
                        if (!((x == 5 || x == 6) && z >= 4 && z <= 6) && !((x == 3 || x == 4) && (z == 5 || z == 6))) ScenarioPresets.Planter(s, ScenarioPresets.Small(), x, z);
                return s;
            },
            onFrame = f =>
            {
                var steps = new (float t, int x, int z, TileModifierType type)[]
                {
                    (.3f, 5, 4, TileModifierType.Explosive), (.6f, 6, 4, TileModifierType.Explosive), (.9f, 5, 5, TileModifierType.Explosive),
                    (1.2f, 6, 5, TileModifierType.Explosive), (1.8f, 3, 5, TileModifierType.Fertile), (2.1f, 4, 5, TileModifierType.Fertile),
                    (2.4f, 3, 6, TileModifierType.Fertile), (2.7f, 4, 6, TileModifierType.Fertile),
                };
                foreach (var st in steps)
                {
                    if (f != S(st.t)) continue;
                    GroundCell cell = TestField.Ground(new GridPosition(st.x, st.z));
                    TileModifierSO tile = LabCatalog.Tile(st.type, TileRarity.Legendary);
                    if (cell != null && tile != null) cell.ApplyModifier(tile);
                    else lines.Add($"WARN c2res {st.x},{st.z}");
                }
            }
        });

        // C3 · harita + parsel ipucu: hazırlık ekranında imleç haritadaki parsellerin üstünden geçer, oyunun ipucu kutusu parselin
        // değiştiricilerini gösterir (İngilizce).
        {
            var cells = new List<TileCellUI>();
            list.Add(new Shot
            {
                id = "c3tooltip", sky = 0f, fps = TF, ui = true, cursor = true, width = TW, height = TH, warmup = S(2), length = S(4.2f),
                build = () => { Scenario s = Field("C3 ipucu", 9, 14, 21, .75f, Deco, .3f); s.autoAttack = false; s.plantHealth = 0; s.gold = 1840; s.iron = 620; s.stone = 410; return s; },
                setup = () => CursorKeyAt(0, Screen01(.75f, .35f)),
                onFrame = f =>
                {
                    if (f == S(.05f)) { SetPending(0); GameManager.Instance.ShowRoundEnd(); }
                    if (f == S(.7f))
                    {
                        Vector2 center = Screen01(.5f, .52f);
                        cells.Clear();
                        cells.AddRange(UnityEngine.Object.FindObjectsByType<TileCellUI>(FindObjectsSortMode.None)
                            .Where(c => c.isActiveAndEnabled && c.ShouldShowTooltip())
                            .OrderBy(c => (ScreenOf((RectTransform)c.transform) - center).sqrMagnitude).Take(12)
                            .Where((c, i) => i % 4 == 0).Take(3));
                        lines.Add($"INFO c3tooltip cells {cells.Count}");
                        for (int i = 0; i < cells.Count; i++)
                        {
                            TileCellUI c = cells[i];
                            int at = S(1.0f + i * 1.0f);
                            CursorKeyAt(at, () => ScreenOf((RectTransform)c.transform) + new Vector2(4, -4));
                            CursorKeyAt(at + S(.75f), () => ScreenOf((RectTransform)c.transform) + new Vector2(4, -4));
                        }
                    }
                    for (int i = 0; i < cells.Count; i++)
                    {
                        int at = S(1.0f + i * 1.0f);
                        if (f == at) Enter(cells[i]);
                        if (f == at + S(.8f)) Exit(cells[i]);
                    }
                }
            });
        }

        // T15 · tarla temizlenir (c2x'in 60 kare/sn eşi): zincir + Artçı Patlama, imleç kalanları toplar.
        list.Add(new Shot
        {
            id = "t15clear", sky = 0f, fps = TF, width = TW, height = TH, zoom = .8f, focus = new Vector2(5, 5), warmup = S(4), length = S(12), stopWhenCleared = true,
            build = () =>
            {
                Scenario s = Field("T15 temizle", 7, 22, 29, .5f, Calm);
                var boom = new (int x, int z, bool electric)[] { (5, 5, false), (5, 4, true), (4, 5, false) };
                s.tiles.RemoveAll(t => boom.Any(b => b.x == t.x && b.z == t.z));
                foreach (var b in boom) ScenarioPresets.Tile(s, b.x, b.z, b.electric ? TileModifierType.Electric : TileModifierType.Explosive, TileRarity.Legendary);
                ScenarioPresets.Boost(s, StatType.ExplosionChance); ScenarioPresets.Boost(s, StatType.ElectricChance);
                ScenarioPresets.Radius(s, ScenarioPresets.ThreeByThree);
                ScenarioPresets.Stat(s, StatType.AttackSpeed, StatTarget.Player, ModifierOperation.MorePercent, 2.5f);
                s.plantHealth = 1; s.pauseProduction = true;
                foreach (ScenarioPlant pl in s.plants) pl.health = 1;
                ScenarioPresets.Reward(s, "zincir_hasat"); ScenarioPresets.Reward(s, "artci_patlama");
                return s;
            },
            onFrame = f =>
            {
                if (f < S(1)) { float t = Mathf.SmoothStep(0f, 1f, Mathf.Max(0, f) / (float)S(1)); Vector3 a = Vector3.Lerp(Cell(3.2f, 3.4f), Cell(5, 5), t); sweepAim = a; TestAttack.Aim = a; }
                if (f == S(1)) Attack(5, 5);
                if (f == S(1.8f)) lastClick = -999;
                if (f >= S(1.8f)) SweepToNearest(.08f, click: true);
            }
        });
    }
}
