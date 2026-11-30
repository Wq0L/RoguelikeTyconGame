using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

// Testler için ortak saksı yerleştirme (29 Kasım 2026'da eski KirilmaErisimMeasurement'tan taşındı; o ölçüm eski profille birlikte silindi).
// PlacementManager.PlacePlanter ile aynı kurulum (mağaza ve fiyat olmadan): prefab, hücre kayıtları, PlanterBrain.Initialize.
public static class TestPlanters
{
    // tile doluysa önce kökteki hücreye o karo, her aralığı 'chance' değeriyle uygulanır.
    public static PlanterBrain Place(PlanterSO so, GroundCell origin, TileModifierSO tile, float chance)
    {
        var grid = GridManager.Instance.GetGridSystem();
        var pos = origin.GetGridPosition();
        if (tile != null)
            origin.ApplyModifier(tile, tile.modifierRanges.Select(r => new StatModifier { statType = r.statType, target = r.target, operation = r.operation, value = chance }).ToList());
        var cells = new List<GridObject>();
        for (int x = 0; x < so.sizeX; x++) for (int z = 0; z < so.sizeZ; z++)
        {
            var g = grid.GetGridObject(new GridPosition(pos.x + x, pos.z + z));
            var ground = g?.GetGroundCellCached();
            if (g == null || ground == null || ground.IsLocked || g.HasPlanterObject()) throw new Exception($"cannot place {so.name} at {pos.x},{pos.z}");
            cells.Add(g);
        }
        float cell = GridManager.Instance.GetCellSize();
        var planter = Object.Instantiate(so.prefab);
        planter.transform.position = origin.transform.position + new Vector3((so.sizeX - 1) * cell * .5f, 0f, (so.sizeZ - 1) * cell * .5f);
        planter.GetComponent<GhostController>()?.SetGhostMode(false);
        foreach (var g in cells) g.SetPlanterObject(planter);
        var brain = planter.GetComponent<PlanterBrain>();
        brain.Initialize(so, cells);
        foreach (var g in cells) g.SetPlanterBrain(brain);
        return brain;
    }
}
