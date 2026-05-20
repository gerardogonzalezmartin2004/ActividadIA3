using UnityEngine;

namespace ActividadIA3.Core
{
    // este script define la clase Static, que es una clase simple que almacena la posicion y orientacion de un agente o un slot de formacion. Se usa para facilitar el manejo de estos datos en el sistema de formaciones y en el blackboard. La clase tiene un constructor, un metodo de clonacion y es serializable para poder usarla en el inspector de Unity.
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
