using UnityEngine;

public class ItemDropper : MonoBehaviour
{
    [SerializeField] private GameObject[] itemPrefabs;

    [Range(0f, 1f)]
    [SerializeField] private float dropChance = 0.3f;

    public void DropItem()
    {
        if(itemPrefabs.Length == 0)
        {
            return;
        }

        if(Random.value > dropChance)
        {
            return;
        }

        int index = Random.Range(0, itemPrefabs.Length);

        Instantiate(itemPrefabs[index], transform.position, Quaternion.identity);
    }


}
