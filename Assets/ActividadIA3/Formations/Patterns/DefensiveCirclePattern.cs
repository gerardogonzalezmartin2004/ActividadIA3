using UnityEngine;
using ActividadIA3.Core;

namespace ActividadIA3.Formations.Patterns
{
    public class DefensiveCirclePattern : FormationPattern
    {
        private readonly float radio;
        private readonly float separacionMinima;
        private readonly bool escalarRadio;
        private readonly Static anclaPorDefecto;
        private int ultimoNumSlots = 0;

        public DefensiveCirclePattern( float radio = 2f,float separacionMinima = 1.2f, bool escalarRadio = true,Vector2? anclaMundo = null)
        {
            this.radio = radio;
            this.separacionMinima = separacionMinima;
            this.escalarRadio = escalarRadio;
            this.anclaPorDefecto = new Static(anclaMundo ?? Vector2.zero, 0f);
        }

        private float CalcularRadio(int numSlots)
        {
            if (!escalarRadio || numSlots < 2)
            {
                return radio;
            }
            float minR = separacionMinima / (2f * Mathf.Sin(Mathf.PI / numSlots));
            return Mathf.Max(radio, minR);
        }

        public Static GetSlotTransform(int indice)
        {
            int n = Mathf.Max(2, ultimoNumSlots);
            float r = CalcularRadio(n);
            float angulo = (2f * Mathf.PI * indice) / n;
            float x = Mathf.Cos(angulo) * r;
            float y = Mathf.Sin(angulo) * r;
            float orientacion = angulo * Mathf.Rad2Deg;
            return new Static(new Vector2(x, y), orientacion);
        }

        public Static GetDriftOffset(SlotAssignment[] slots)
        {
            ultimoNumSlots = slots?.Length ?? 0;
            return new Static();
        }

        public Static GetAnchorPoint() => anclaPorDefecto;

        public bool SupportsSlots(int numSlots) => numSlots >= 1;
    }
}
