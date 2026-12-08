using UnityEngine;

public class CharacterDatabase : MonoBehaviour
{
    public static CharacterDatabase Instance { get; private set; }

    [SerializeField]
    private CharacterData[] characters;

    private void Awake()
    {
        Instance = this;
    }

    public CharacterData GetCharacter(
        int id)
    {
        if (id < 0 ||
            id >= characters.Length)
        {
            return null;
        }

        return characters[id];
    }
}