using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Tilemap wallTileMap;

    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public Tilemap GetWallTileMap ()
    {
        return wallTileMap;
    }
}
