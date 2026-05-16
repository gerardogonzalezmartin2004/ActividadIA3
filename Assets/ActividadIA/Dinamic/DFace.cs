using UnityEngine;
namespace IA26.Movement.Dinamic
{

    public class DFace : AlignDinamic
    {
        
        public override SteeringOutput GetSteering()
        {
            Vector2 direccion = objetivo.position - agente.position;// el vector dirección es la resta de la posición del agente a la posición del Face.objetivo
            if (direccion.magnitude == 0) //la distanciaentre agentes es la longitud del vector dirección
            {
                return new SteeringOutput { linear = Vector2.zero, angular = 0 };// si la distanciaes igual a cero, no devolver nada
            }
            float orientacionObjetivo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;// la orientación_objetivo del agente es el arco tangente del vector dirección; un ángulo. El acrt me da un valor en radianes, por lo que se multiplica por Rad2Deg para convertirlo a grados
            objetivo.rotation = orientacionObjetivo;// Align.objetivo.orientación = orientación_objetivo
            return base.GetSteering();
        }
    }
}
