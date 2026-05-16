
using UnityEngine;
namespace IA26.Movement.Dinamic
{
    public class DWander : DFace
    {
        [SerializeField] private float distanciaDelCirculo;
        [SerializeField] private float radioDelCirculo;
        [SerializeField] private float aceleracionMaxima;
        [SerializeField] private float variacionAngularMaxima;
        [SerializeField] private float desviacionAngularAcumulada;

        public override SteeringOutput GetSteering()
        {
            float variacionAngular = Random.Range(-variacionAngularMaxima, variacionAngularMaxima);
            desviacionAngularAcumulada += variacionAngular;
            float orientacionObjetivo = desviacionAngularAcumulada + agente.rotation;

            float agentRad = agente.rotation * Mathf.Deg2Rad;
            Vector2 centroDelCirculo = agente.position + new Vector2(Mathf.Cos(agentRad), Mathf.Sin(agentRad)) * distanciaDelCirculo;

            float orientacionRad = orientacionObjetivo * Mathf.Deg2Rad;
            Vector2 nuevaPosicionObjetivo = centroDelCirculo + new Vector2(Mathf.Cos(orientacionRad), Mathf.Sin(orientacionRad)) * radioDelCirculo;

            objetivo.position = nuevaPosicionObjetivo;
            SteeringOutput sOut = base.GetSteering();
            sOut.linear = new Vector2(Mathf.Cos(agentRad), Mathf.Sin(agentRad)) * aceleracionMaxima;

            return sOut;
        }
        public new void Update()
        {
            SteeringOutput sOut = GetSteering();
            agente.angularVelocity += sOut.angular * Time.deltaTime;
            agente.linearVelocity += sOut.linear * Time.deltaTime;
        }

    }
}
