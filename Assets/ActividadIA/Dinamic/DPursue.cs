using UnityEngine;

namespace IA26.Movement.Dinamic
{
    public class DPursue : SeekDinamic
    {
     [SerializeField] private float limitePrediccion;
        [SerializeField] private Rigidbody2D objetive;


        public override SteeringOutput GetSteering()
        {
         
            Vector2 direction = objetive.position - agent.position;// el vector dirección es la resta de la posición del agente a la posición del Pursue.objetivo
            float distance = direction.magnitude;//la distanciaentre agentes es la longitud del vector dirección
            float moduloVelocidad = agent.linearVelocity.magnitude;// el modulo_de_velocidad es la longitud de la velocidad actual del agente


            float tiempoPrediccion;
            if (moduloVelocidad > 0)// si el modulo_de_velocidad es un valor por encima de cero,
            {
                 tiempoPrediccion = distance / moduloVelocidad;// el tiempo_de_predicción debe ser la proporción de distanciasobre el modulo_de_velocidad
                tiempoPrediccion = Mathf.Min(tiempoPrediccion, limitePrediccion);// y en caso de que el tiempo_de_predicción sea superior al límite_predicción, restringirlo



            }
            else      
            {
                tiempoPrediccion = limitePrediccion;// el tiempo_de_predicción será exactamente igual que el límite_predicción
            }
            target.position = objetive.position + objetive.linearVelocity * tiempoPrediccion;// Seek.objetivo.posición= la posición del Pursue.objetivo + + la velocidad del Pursue.objetivo×tiempo_de_predicción
            return base.GetSteering();
        }
        
    }
}
