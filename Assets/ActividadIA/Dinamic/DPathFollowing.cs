using UnityEngine;
namespace IA26.Movement.Dinamic
{
    public class DPathFollowing : SeekDinamic
    {
        [SerializeField] private PATH path;
        [SerializeField] private float faseAlObjetivo;

        private float parametroActual = 0f;
        private Transform targetAuxiliar;
        private bool haTerminado = false;

        private void Awake()
        {
            GameObject go = new GameObject("PathTarget");
            targetAuxiliar = go.transform;
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            target = rb;
        }

        public override SteeringOutput GetSteering()
        {
            if (haTerminado)
            {
                agent.linearVelocity = Vector2.zero;
                return new SteeringOutput { linear = Vector2.zero };
            }

            float nuevoParametro = path.GetParam(agent.position, parametroActual);

            // Solo avanzamos, nunca retrocedemos
            if (nuevoParametro > parametroActual)
            {

                parametroActual = nuevoParametro;
            }

            float parametroObjetivo = parametroActual + faseAlObjetivo;
            float parametroMaximo = path.vertices.Length - 1;

            // Si hemos llegado al final, parar
            if (parametroActual >= parametroMaximo - 0.1f)
            {
                haTerminado = true;
                agent.linearVelocity = Vector2.zero;
                return new SteeringOutput { linear = Vector2.zero };
            }

            // Limitar para no pasarse del último vértice
            parametroObjetivo = Mathf.Min(parametroObjetivo, parametroMaximo);

            targetAuxiliar.position = (Vector3)path.GetPosition(parametroObjetivo);
            return base.GetSteering();
        }

        private void OnDrawGizmos()
        {
            if (targetAuxiliar == null)
            {
              return;

            }
            if (haTerminado)
            {
                Gizmos.color = Color.red;
            }
            else
            {
                Gizmos.color = Color.white;
            }
            Gizmos.DrawSphere(targetAuxiliar.position, 0.15f);
        }
    }
}