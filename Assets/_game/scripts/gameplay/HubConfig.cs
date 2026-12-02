using System;
using AmanhaEuEstudo.Art;
using AmanhaEuEstudo.Core;
using AmanhaEuEstudo.Flow;
using UnityEngine;

namespace AmanhaEuEstudo.Gameplay
{
    // How the hub looks and what it offers in one period (storyboard frames 28, 37 and 51).
    [Serializable]
    public class HubPeriodLayout
    {
        public TimeOfDay period;
        public Sprite background;
        [Tooltip("Art slot. When set it replaces background.")]
        public ArtRef backgroundSlot;
        public Color shade;
        public PhoneAvailabilityProfile phoneProfile;
        public Vector2 phonePosition;
        [Tooltip("Only the choices available now are shown, in this order.")]
        public HubBubble[] bubbles;
        [Tooltip("One position per bubble slot, top first.")]
        public Vector2[] bubblePositions;
    }

    [CreateAssetMenu(fileName = "HubConfig", menuName = "Amanhã eu estudo/Hub Config")]
    public class HubConfig : ScriptableObject
    {
        public HubPeriodLayout[] layouts;
        public AppLink[] appLinks;
        public float phoneScale;
        [Tooltip("Phone app that goes back to the menu.")]
        public string exitAppId;
        [Tooltip("Phone app that opens the pause screen.")]
        public string pauseAppId;
        public string moreLabel;

        public bool TryGetLayout(TimeOfDay period, out HubPeriodLayout layout)
        {
            layout = null;
            if (layouts == null) return false;
            foreach (var candidate in layouts)
            {
                if (candidate.period != period) continue;
                layout = candidate;
                return true;
            }
            return false;
        }
    }
}
