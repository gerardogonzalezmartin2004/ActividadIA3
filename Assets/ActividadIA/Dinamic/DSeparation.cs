using UnityEngine;
namespace IA26.Movement.Dinamic
{
    
    public class DSeparation : MovementBehavior
    {
        [SerializeField] private Rigidbody2D agente;
        [SerializeField] private float aceleracionMaxima;
        [SerializeField] private float radioDeSatisfaccion;
        [SerializeField] private float coeciDeFrenada;
        [SerializeField] private bool aplicarEnUpdate = true;

        public override SteeringOutput GetSteering()
        {
            SteeringOutput sOut = new SteeringOutput();
            Collider2D[] obstaculos = Physics2D.OverlapCircleAll(agente.position, radioDeSatisfaccion);

            foreach (Collider2D obstaculo in obstaculos)
            {
                Vector2 posicionObstaculo = obstaculo.transform.position;
                Vector2 direccion = agente.position - posicionObstaculo;
                float distancia = direccion.magnitude;
                if (distancia < radioDeSatisfaccion)
                {
                    float fuerzaDeRepulsion = aceleracionMaxima * (radioDeSatisfaccion - distancia) / radioDeSatisfaccion;
                    sOut.linear += fuerzaDeRepulsion * direccion.normalized;
                }
            }
            if (sOut.linear.magnitude > aceleracionMaxima)
            {
                sOut.linear = sOut.linear.normalized * aceleracionMaxima;
            }
            return sOut;
        }

        private void Update()
        {
            if (!aplicarEnUpdate) return;
            SteeringOutput sOut = GetSteering();
            agente.linearVelocity += sOut.linear * Time.deltaTime;
        }
    }
}
