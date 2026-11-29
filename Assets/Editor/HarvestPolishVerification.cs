using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class HarvestPolishVerification
{
    [MenuItem("Tools/Skill Tree/Verify Final Tree")]
    public static void VerifyFinalTree()
    {
        var paths = AssetDatabase.FindAssets("t:SkillNodeSO", new[] { "Assets/ScriptableObjects/Skill Tree Upgrades/FinalSkillTree" });
        var nodes = Array.ConvertAll(paths, guid => AssetDatabase.LoadAssetAtPath<SkillNodeSO>(AssetDatabase.GUIDToAssetPath(guid)));
        Require(nodes.Length == 140, "Final tree: 140 nodes");
        var all = new HashSet<SkillNodeSO>(nodes);
        var visited = new HashSet<SkillNodeSO>();
        var effects = new List<StatModifier>();
        int purchases = 0;
        foreach (var node in nodes)
        {
            Require(node.explicitPrerequisites, "Explicit data: " + node.name);
            foreach (var prerequisite in node.prerequisites)
                Require(all.Contains(prerequisite.node) && prerequisite.level > 0 &&
                    prerequisite.level <= prerequisite.node.tiers.Count, "Valid prerequisite: " + node.name);
            foreach (var tier in node.tiers) Require(tier.cost > 0, "Positive price: " + node.name);
            purchases += node.tiers.Count;
            effects.AddRange(node.tiers[node.tiers.Count - 1].effects);
        }
        bool progress;
        do
        {
            progress = false;
            foreach (var node in nodes)
            {
                if (visited.Contains(node)) continue;
                if (node.prerequisites.TrueForAll(p => visited.Contains(p.node)))
                { visited.Add(node); progress = true; }
            }
        } while (progress);
        Require(visited.Count == 140 && purchases == 304, "Reachable acyclic tree and 304 purchases");
        foreach (var node in nodes)
        {
            if (!node.name.StartsWith("Seri Üretim -") && !node.name.StartsWith("Yıldırım Kesim -")) continue;
            Require(node.tiers.Count == 3, "Three speed tiers: " + node.name);
            float finalFactor = 1 + node.tiers[2].effects[0].value;
            for (int i = 0; i < 3; i++)
                Require(Mathf.Abs(1 + node.tiers[i].effects[0].value - Mathf.Pow(finalFactor, (i + 1) / 3f)) < .0001f, "Gradual replacement tier: " + node.name);
        }
        float damage = StatCalculator.Calculate(1, StatType.HarvestDamage, StatTarget.Player, effects, null);
        Require(Mathf.Abs(damage - 3201552) < 2, "Final damage 3201552 (2026-09 economy)");
        Require(Mathf.Abs(damage * 1.75f * 4f - 22410864) < 16, "Three +25% Focus: 22410864");
        Require(Mathf.Abs(StatCalculator.Calculate(30, StatType.RoundDuration, StatTarget.All, effects, null) - 90) < .001f, "Duration cap 90");
        var early = Array.Find(nodes, n => n.tiers.Count > 0 && n.tiers[0].effects.Exists(
            e => e.statType == StatType.GridUnlockSize && e.value == 5));
        var late = Array.Find(nodes, n => n.tiers.Count > 0 && n.tiers[0].effects.Exists(
            e => e.statType == StatType.GridUnlockSize && e.value == 9));
        Require(early != null && late != null, "Both grid expansion assets exist");
        Require(early.tiers.Count == 2 && late.tiers.Count == 2, "Two grid nodes / two levels");
        Require(early.tiers[0].effects[0].value == 5 && early.tiers[1].effects[0].value == 7 &&
            late.tiers[0].effects[0].value == 9 && late.tiers[1].effects[0].value == 11, "Odd grid sequence");
        Debug.Log("FINAL_SKILL_TREE_VERIFICATION_PASS");
    }

    [MenuItem("Tools/Resonance/Verify HP Cards and Unlock")]
    public static void Run()
    {
        var cleanup = new List<Object>();
        try
        {
            var hp = Resources.Load<PlantHealthScalingSO>("PlantHealthScaling");
            Require(hp != null, "HP config");
            var plant = ScriptableObject.CreateInstance<PlantSO>(); cleanup.Add(plant);
            plant.maxHealth = 10;
            plant.rarity = PlantRarity.Common;
            Require(hp.Calculate(plant, 1) == 5 && hp.Calculate(plant, 130) == 180000, "Common endpoints");
            plant.rarity = PlantRarity.Uncommon;
            Require(hp.Calculate(plant, 130) == 216000, "Uncommon rounding");
            plant.rarity = PlantRarity.Rare;
            Require(hp.Calculate(plant, 130) == 288000, "Rare rounding");
            plant.rarity = PlantRarity.Legendary;
            Require(hp.Calculate(plant, 1) == 15 && hp.Calculate(plant, 130) == 540000, "Legendary endpoints");
            int previous = 0;
            for (int r = 1; r <= 130; r++) { int current = hp.Calculate(plant, r); Require(current >= previous, "Monotonic HP"); previous = current; }
            plant.maxHealth = 20;
            Require(hp.Calculate(plant, 130) == 1080000, "Per-plant authored tuning");
            Require(hp.Calculate(plant, 200) == hp.Calculate(plant, 130), "After last anchor clamp");

            var water = AssetDatabase.LoadAssetAtPath<TileModifierSO>("Assets/ScriptableObjects/GridModifiers/Water/Water-Common.asset");
            var offer = new TileCardOffer(water);
            var cellObject = new GameObject("PolishCheck_Cell"); cleanup.Add(cellObject);
            var cell = cellObject.AddComponent<GroundCell>();
            cell.ApplyModifier(water, offer.Modifiers);
            Require(cell.RolledModifiers.Count == offer.Modifiers.Count, "Offer modifier count");
            Require(cell.RolledModifiers[0].value == offer.Modifiers[0].value, "Displayed roll equals applied roll");
            string displayed = TileBuffText.Modifiers(offer.Modifiers);
            // 26 Kasım 2026: stat adı dilin tablosundan (Türkçede "XP" artık "TP").
            Require(displayed.Contains("%") && displayed.Contains(TileBuffText.Name(offer.Modifiers[0].statType)), "Percentage card text");
            Require(TileBuffText.Modifier(new StatModifier { statType=StatType.RareSpawnChance,
                operation=ModifierOperation.Flat,value=15 }).Contains(GameText.Format("ui.format.percent", "15") + " " + GameText.Get("ui.unit.points")), "Crystal units");
            var tier2 = new ActiveResonance { tileType=TileModifierType.Damage, statType=StatType.PlanterDamageMultiplier, requiredCount=2, multiplier=2 };
            var tier3 = new ActiveResonance { tileType=TileModifierType.Damage, statType=StatType.PlanterDamageMultiplier, requiredCount=3, multiplier=4 };
            Require(ResonanceManager.IsNewTier(tier2, new List<ActiveResonance>()), "Placement unlock");
            Require(!ResonanceManager.IsNewTier(tier2, new List<ActiveResonance>{tier2}), "No duplicate unlock");
            Require(ResonanceManager.IsNewTier(tier3, new List<ActiveResonance>{tier2}), "Tier upgrade unlock");
            Require(!ResonanceManager.IsNewTier(tier2, new List<ActiveResonance>{tier3}), "No downgrade unlock");
            Require(TileBuffText.Resonance(tier2).Contains("+" + GameText.Format("ui.format.percent", "100")), "Resonance percentage");
            var mat = Resources.Load<Material>("ResonanceBurst");
            Require(mat != null && !ShaderUtil.ShaderHasError(mat.shader), "Burst shader");
            var cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Grid Mutation Card.prefab");
            var card = Object.Instantiate(cardPrefab); cleanup.Add(card);
            card.GetComponent<CardUI>().Setup(offer, _ => {});
            var buff = card.transform.Find("Buff Value").GetComponent<TextMeshProUGUI>();
            // Tek değerli kart yalnız değeri yazar (adı kartın efekt satırında), çok değerli kart her satırı adıyla.
            string onCard = offer.Modifiers.Count == 1 ? TileBuffText.Amount(offer.Modifiers[0]) : displayed;
            Require(buff.text == onCard && !buff.raycastTarget, "Serialized card label");
            RenderCard(cardPrefab, offer);
            RenderBurst(mat);
            Debug.Log("HARVEST_POLISH_VERIFICATION_PASS");
        }
        finally { for (int i=cleanup.Count-1;i>=0;i--) if(cleanup[i]!=null) Object.DestroyImmediate(cleanup[i]); }
    }

    private static void RenderCard(GameObject prefab, TileCardOffer offer)
    {
        Scene scene = EditorSceneManager.NewPreviewScene();
        try
        {
            var cameraGO = new GameObject("Preview Camera"); SceneManager.MoveGameObjectToScene(cameraGO, scene);
            var camera = cameraGO.AddComponent<Camera>();
            camera.scene = scene;
            camera.orthographic = true; camera.orthographicSize = 300;
            camera.transform.position = new Vector3(0,0,-100);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.025f,.035f,.055f);
            var canvasGO = new GameObject("Preview Canvas", typeof(RectTransform), typeof(Canvas)); SceneManager.MoveGameObjectToScene(canvasGO, scene);
            var canvas = canvasGO.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace; canvas.worldCamera = camera;
            var card = Object.Instantiate(prefab, canvas.transform); card.transform.localPosition = Vector3.zero;
            card.GetComponent<CardUI>().Setup(offer, _ => {});
            Canvas.ForceUpdateCanvases();
            foreach(var text in card.GetComponentsInChildren<TMP_Text>()) text.ForceMeshUpdate();
            SaveRender(camera, 460, 640, "Temp/ResonanceChecks/card-preview.png");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    private static void RenderBurst(Material material)
    {
        Scene scene = EditorSceneManager.NewPreviewScene();
        try
        {
            var cameraGO = new GameObject("Preview Camera"); SceneManager.MoveGameObjectToScene(cameraGO, scene);
            var camera = cameraGO.AddComponent<Camera>(); camera.scene = scene;
            camera.orthographic = true; camera.orthographicSize = 3f;
            camera.transform.position = new Vector3(3,4,-6); camera.transform.LookAt(Vector3.up*.6f);
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(.025f,.035f,.055f);
            var effectGO = new GameObject("Burst Preview"); SceneManager.MoveGameObjectToScene(effectGO, scene);
            var effect = effectGO.AddComponent<ResonanceBurst>(); effect.Configure(material);
            effect.Play(new Bounds(Vector3.zero,new Vector3(1,0,2)),new Color(1,.65f,.2f),"ODAK REZONANSI\nHasar +100%");
            effect.SendMessage("Draw", .22f);
            effect.GetComponentInChildren<ParticleSystem>().Simulate(.15f,true,false);
            var label = effect.GetComponentInChildren<TextMeshPro>(); label.transform.rotation=camera.transform.rotation; label.ForceMeshUpdate();
            SaveRender(camera, 640, 440, "Temp/ResonanceChecks/burst-preview.png");
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }

    private static void SaveRender(Camera camera, int width, int height, string path)
    {
        var rt = new RenderTexture(width,height,24); var image = new Texture2D(width,height,TextureFormat.RGB24,false);
        var previous = RenderTexture.active;
        try
        {
            camera.targetTexture=rt; camera.Render(); RenderTexture.active=rt;
            image.ReadPixels(new Rect(0,0,width,height),0,0); image.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(path)); File.WriteAllBytes(path,image.EncodeToPNG());
        }
        finally { camera.targetTexture=null; RenderTexture.active=previous; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(image); }
    }
    private static void Require(bool valid,string message) { if(!valid) throw new Exception("Polish verification: "+message); }
}
