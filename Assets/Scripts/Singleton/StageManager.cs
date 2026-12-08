using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;
using Unity.Netcode;

// manages destructible map tiles, item spawning, and collisions with tiles

public class StageManager : NetworkBehaviour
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

        if(!IsServer)
        {
            return false;
        }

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

        RemoveTile(cell);

        DestroyTileClientRpc(cell.x, cell.y, cell.z);

        TileBreakEffect breakEffect = Instantiate(breakEffectPrefab, center, Quaternion.identity);

        breakEffect.Initialize(data.BrokenSprite, data.BreakDuration);

        yield return new WaitForSeconds(data.BreakDuration);

        SpawnDrop(data, center);
    }

    private void RemoveTile(Vector3Int cell)
    {
        destructibleTilemap.SetTile(cell, null);
    }

    [ClientRpc]
    private void DestroyTileClientRpc(int x, int y, int z)
    {
        if (IsServer)
        {
            return;
        }

        Vector3Int cell = new Vector3Int(x, y, z);

        RemoveTile(cell);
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

        GameObject item = Instantiate(data.PosibleDrops[index], position, Quaternion.identity);

        NetworkObject networkObject = item.GetComponent<NetworkObject>();

        if(networkObject != null)
        {
            networkObject.Spawn();
        }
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
