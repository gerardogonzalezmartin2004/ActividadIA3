using UnityEngine;

namespace ActividadIA3.Core
{
    [System.Serializable]
    public class Static
    {
        public Vector2 posicion;
        public float orientacion;

        public Static() { }

        public Static(Vector2 posicion, float orientacion = 0f)
        {
            this.posicion = posicion;
            this.orientacion = orientacion;
        }

        public Static Clone() => new Static(posicion, orientacion);
    }
}
