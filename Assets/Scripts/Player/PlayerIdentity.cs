using UnityEngine;

public class PlayerIdentity : MonoBehaviour
{
    public int PlayerId { get; private set; }

    public void Initialize(int id)
    {
        PlayerId = id;
    }
}