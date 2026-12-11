using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "ExtraTileData", menuName = "Scriptable Objects/ExtraTileData")]
public class ExtendedTile : Tile
{
    public enum TileType
    {
        Lava,
        Floor,
        Wall,
        Water,
        Air,
        Stairs
    }
    
    [Header("Configuration")]
    public TileType tileType;
}
