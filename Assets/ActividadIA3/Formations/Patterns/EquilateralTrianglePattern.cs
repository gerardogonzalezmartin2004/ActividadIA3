using UnityEngine;
using ActividadIA3.Core;

namespace ActividadIA3.Formations.Patterns
{
    public class EquilateralTrianglePattern : FormationPattern
    {
        private readonly float ladoBase;
        private readonly float separacionMinima;
        private readonly Static anclaPorDefecto;
        private int ultimoNumSlots = 3;

        public EquilateralTrianglePattern(float ladoBase = 3f, float separacionMinima = 1.2f,Vector2? anclaMundo = null)
        {
            this.ladoBase = ladoBase;
            this.separacionMinima = separacionMinima;
            this.anclaPorDefecto = new Static(anclaMundo ?? Vector2.zero, 0f);
        }

        private float CalcularLado(int numSlots)
        {
            int slotsPorLado = Mathf.Max(1, Mathf.CeilToInt(numSlots / 3f));
            float minLado = slotsPorLado * separacionMinima;
            return Mathf.Max(ladoBase, minLado);
        }

        public Static GetSlotTransform(int indice)
        {
            int n = Mathf.Max(3, ultimoNumSlots);
            float lado = CalcularLado(n);

            float h = lado * Mathf.Sqrt(3f) / 2f;
            Vector2 v0 = new Vector2(0f, 2f * h / 3f);
            Vector2 v1 = new Vector2(-lado / 2f, -h / 3f);
            Vector2 v2 = new Vector2(lado / 2f, -h / 3f);

            float t = (float)indice / n;
            float perim = 3f * lado;
            float distAcumulada = t * perim;

            Vector2 pos;
            if (distAcumulada < lado)
            {
                float u = distAcumulada / lado;
                pos = Vector2.Lerp(v0, v1, u);
            }
            else if (distAcumulada < 2f * lado)
            {
                float u = (distAcumulada - lado) / lado;
                pos = Vector2.Lerp(v1, v2, u);
            }
            else
            {
                float u = (distAcumulada - 2f * lado) / lado;
                pos = Vector2.Lerp(v2, v0, u);
            }

            return new Static(pos, 0f);
        }

        public Static GetDriftOffset(SlotAssignment[] slots)
        {
            ultimoNumSlots = slots?.Length ?? 3;
            return new Static();
        }

        public Static GetAnchorPoint() => anclaPorDefecto;

        public bool SupportsSlots(int numSlots) => numSlots >= 1;
    }
}
