using UnityEngine;

namespace IA26.Movement.Kinematic
{
    public class KArrive : MovementBehavior 
    {
        [SerializeField] private Transform target;
        [SerializeField] private float maxVelocity;
        [SerializeField] private float targetRadius;
        [SerializeField] private float timeToTarget;

        public override SteeringOutput GetSteering()  
        {
            SteeringOutput sOut = new SteeringOutput();//se crea un objeto sOut = new SteeringOutput()
            sOut.linear = target.position - transform.position;//sOut.lineal = resta posición del agente a posición del objetivo

            if (sOut.linear.magnitude < targetRadius)
            {
                return new SteeringOutput();  // si el agente se encuentra dentro del radio_de_satisfacción, no devolver nada
            }

            sOut.linear /= timeToTarget;// dividir el vector entre el tiempo_al_objetivo// suaviza el cambio de velocidad

            if (sOut.linear.magnitude > maxVelocity)
            {
                sOut.linear = sOut.linear.normalized * maxVelocity; //si el vector supera la velocidad_máxima, se normaliza el vector y luego se multiplica por lavelocidad_máxima
            }

            return sOut;
        }
    }
}