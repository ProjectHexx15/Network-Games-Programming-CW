using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;

public class StageManager : MonoBehaviour
{
    [SerializeField] private Tilemap destructibleTilemap;
    [SerializeField] private Tilemap indestructibleTilemap;

    [SerializeField] private DestructibleObjectData[] objectTypes;

    [SerializeField] private TileBreakEffect breakEffectPrefab;

    public bool HasIndestructibleTile(Vector3 worldPosition)
    {
        Vector3Int cell = indestructibleTilemap.WorldToCell(worldPosition);

        return indestructibleTilemap.GetTile(cell) != null;
    }


    public bool TryDestroyTile(Vector3 worldPosition)
    {
        Vector3Int cell = destructibleTilemap.WorldToCell(worldPosition);
        TileBase tile = destructibleTilemap.GetTile(cell);

        if (tile ==  null)
        {
            return false;
        }

        DestructibleObjectData objectData = GetObjectData(tile);

        if(objectData == null)
        {
            return false;
        }

        StartCoroutine(DestroyTileRoutine(cell, objectData));

        return true;

    }

    private IEnumerator DestroyTileRoutine(Vector3Int cell, DestructibleObjectData data)
    {
        Vector3 center = destructibleTilemap.GetCellCenterWorld(cell);

        destructibleTilemap.SetTile(cell, null);

        TileBreakEffect breakEffect = Instantiate(breakEffectPrefab, center, Quaternion.identity);

        breakEffect.Initialize(data.BrokenSprite, data.BreakDuration);

        yield return new WaitForSeconds(data.BreakDuration);

        SpawnDrop(data, center);
    }

    private void SpawnDrop(DestructibleObjectData data, Vector3 position)
    {
        if(data.PosibleDrops == null || data.PosibleDrops.Length == 0)
        {
            return;
        }

        if(Random.value > data.DropChance)
        {
            return;
        }

        int index = Random.Range(0, data.PosibleDrops.Length);

        Instantiate(data.PosibleDrops[index], position, Quaternion.identity);
    }   

    private DestructibleObjectData GetObjectData(TileBase tile)
    {
        foreach (var data in objectTypes)
        {
            if (data.Tile == tile)
            {
                return data;
            }
        }
        return null;
    }

}
