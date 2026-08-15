using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace EverywhereAtTheEndOfTime.Patches;

[HarmonyPatch(typeof(EnvironmentController), "BeginPlay")]
public class GlitchedTilesPatch
{
    private static List<string> objNames = new List<string>
        {
            "WaterFountain", "Desk", "Locker", "RoundTable", "Chair_Test",
            "BigDesk", "FilingCabinet_Short", "FilingCabinet_Tall", "CafeteriaTable",
            "Notebook", "Decor_Globe", "Decor_PencilNotes", "Chairs_Desk_Perfect",
            "Chair_Test", "Table_Test", "BlueLocker"
        };

    static void Postfix(EnvironmentController __instance)
    {
        int currentFloor = Singleton<BaseGameManager>.Instance.CurrentLevel + 1;

        float shiftChance = 0.05f + (0.05f * currentFloor);
        float maxShiftOffset = 0.5f * currentFloor;
        float glitchIntensity = 0.2f * currentFloor;

        System.Random rng = new System.Random(Singleton<CoreGameManager>.Instance.Seed() + 666);

        MaterialPropertyBlock glitchPropBlock = new MaterialPropertyBlock();
        glitchPropBlock.SetFloat("_VertexGlitchIntensity", glitchIntensity);
        glitchPropBlock.SetFloat("_TileVertexGlitchIntensity", glitchIntensity);
        glitchPropBlock.SetInt("_ColorGlitching", 1);

        for (int x = 0; x < __instance.levelSize.x; x++)
        {
            for (int z = 0; z < __instance.levelSize.z; z++)
            {
                Cell cell = __instance.cells[x, z];

                if (cell == null || cell.Null || !cell.TileLoaded || cell.room.name.Contains("Elevator")) continue;

                if (rng.NextDouble() < shiftChance)
                {
                    float offsetX = (float)(rng.NextDouble() * 2.0 - 1.0) * maxShiftOffset;
                    float offsetZ = (float)(rng.NextDouble() * 2.0 - 1.0) * maxShiftOffset;
                    float offsetY = (float)(rng.NextDouble() * 2.0 - 1.0) * (maxShiftOffset * 0.25f);

                    Vector3 shiftVector = new Vector3(offsetX, offsetY, offsetZ);

                    if (cell.TileTransform != null)
                    {
                        cell.TileTransform.position += shiftVector;

                        Tile tile = cell.TileTransform.GetComponent<Tile>();
                        if (tile != null && tile.MeshRenderer != null)
                        {
                            tile.MeshRenderer.SetPropertyBlock(glitchPropBlock);
                        }
                    }
                }

                foreach (Renderer r in cell.renderers)
                {
                    if (r != null && objNames.Contains(r.gameObject.name))
                    {
                        if (rng.NextDouble() < shiftChance)
                        {
                            float objOffsetX = (float)(rng.NextDouble() * 2.0 - 1.0) * maxShiftOffset;
                            float objOffsetZ = (float)(rng.NextDouble() * 2.0 - 1.0) * maxShiftOffset;
                            r.transform.position += new Vector3(objOffsetX, 0, objOffsetZ);
                            r.SetPropertyBlock(glitchPropBlock);
                        }
                    }
                }
            }
        }
    }
}
