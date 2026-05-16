using UnityEngine;
using ActividadIA3.Core;

namespace ActividadIA3.Formations.Patterns
{
    public class LinePattern : FormationPattern
    {
        private readonly float separacion;
        private readonly Static anclaPorDefecto;

        public LinePattern(float separacion = 1.5f, Vector2? anclaMundo = null)
        {
            this.separacion = separacion;
            this.anclaPorDefecto = new Static(anclaMundo ?? Vector2.zero, 0f);
        }

        public Static GetSlotTransform(int indice)
        {
            return new Static(new Vector2(indice * separacion, 0f), 0f);
        }

        public Static GetDriftOffset(SlotAssignment[] slots)
        {
            if (slots == null || slots.Length == 0)
            {
                return new Static();
            }
            float centro = (slots.Length - 1) * separacion * 0.5f;
            return new Static(new Vector2(centro, 0f), 0f);
        }

        public Static GetAnchorPoint() => anclaPorDefecto;

        public bool SupportsSlots(int numSlots) => numSlots >= 1;
    }
}
