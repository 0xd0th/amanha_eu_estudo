using System;
using UnityEngine;

namespace AmanhaEuEstudo.Art
{
    public enum ArtKind
    {
        Background = 0,
        Character = 1,
        Icon = 2,
        Ui = 3,
    }

    // One piece of art the game asks for. The artist only fills "sprite", inside the ArtCatalog.
    [Serializable]
    public class ArtSlot
    {
        [Tooltip("Stable id used by scenes, prefabs and data. Do not rename.")]
        public string id;
        public string description;
        public string whereUsed;
        [Tooltip("Suggested size in pixels.")]
        public Vector2Int size = new Vector2Int(64, 64);
        [Tooltip("Storyboard frame.")]
        public string frame;
        public ArtKind kind;
        public Sprite sprite;
        public Color placeholderColor = Color.gray;
        [Tooltip("Old sprite, kept only as a reference. Not shown unless the catalog option says so.")]
        public Sprite legacySprite;
    }
}
