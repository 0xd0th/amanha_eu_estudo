using System;
using AmanhaEuEstudo.Art;
using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // Puts art slots on the app icons of a phone instance, without changing the phone prefab or script.
    public class PhoneArtSlots : MonoBehaviour
    {
        [Serializable]
        public struct TileArt
        {
            public PhoneAppTile tile;
            public ArtRef art;
        }

        [SerializeField] private TileArt[] tiles = new TileArt[0];

        // Start: the phone controller sets up its tiles in OnEnable.
        private void Start()
        {
            Apply();
        }

        public void Apply()
        {
            foreach (var entry in tiles)
            {
                if (entry.tile == null || !entry.art.IsSet) continue;
                entry.tile.iconSprite = entry.art.Resolve(entry.tile.iconSprite);
                entry.tile.UpdateIcon();
            }
        }
    }
}
