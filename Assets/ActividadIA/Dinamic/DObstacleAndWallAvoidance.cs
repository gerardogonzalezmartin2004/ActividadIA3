using UnityEngine;

namespace IA26.Movement.Dinamic
{
    public class DObstacleAndWallAvoidance : SeekDinamic
    {
        [SerializeField] private DCollisionDetector detectorDeColisiones;
        [SerializeField] private float distanciaDeEvasion;
        [SerializeField] private float longitudDeRaycast;

        // Pa los Gizmos
        private Vector2 lastRayStart;
        private Vector2 lastRayEnd;
        private Vector2 lastCollisionPoint;
        private Vector2 lastNormal;
        private bool huboColision;

        public override SteeringOutput GetSteering()
        {
            // Si no hay velocidad, usamos la dirección hacia el target como raycast
            Vector2 direccionRaycast;

            if (agent.linearVelocity != Vector2.zero)
            {
                direccionRaycast = agent.linearVelocity;
            }
            else
            {
                direccionRaycast = ((Vector2)target.position - agent.position).normalized;
            }

            Vector2 raycastVectorVelocidad = direccionRaycast.normalized * longitudDeRaycast;

            // Guardamos para Gizmos
            lastRayStart = agent.position;
            lastRayEnd = agent.position + raycastVectorVelocidad;

            DCollision collision = detectorDeColisiones.GetCollision(agent.position, raycastVectorVelocidad);

            if (collision == null)
            {
                huboColision = false;
                return base.GetSteering();
            }

            // Guardamos para Gizmos
            huboColision = true;
            lastCollisionPoint = collision.posicion;
            lastNormal = collision.normal;

            // Cambiamos el target temporalmente al punto de evasión
            Vector2 targetOriginal = target.position;
            target.position = collision.posicion + collision.normal * distanciaDeEvasion;

            SteeringOutput steering = base.GetSteering();

            target.position = targetOriginal; // Restauramos

            return steering;
        }

        private void OnDrawGizmos()
        {
            
            if (huboColision)
            {
                Gizmos.color = Color.red;
            }
            else
            {
                Gizmos.color = Color.green;
            }

            Gizmos.DrawLine(lastRayStart, lastRayEnd);

            if (huboColision)
            {
                // punto de colisión
                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(lastCollisionPoint, 0.1f);

                Gizmos.color = Color.blue;
                Gizmos.DrawLine(lastCollisionPoint, lastCollisionPoint + lastNormal * distanciaDeEvasion);

                // el de evasión
                Gizmos.color = Color.magenta;
                Gizmos.DrawSphere(lastCollisionPoint + lastNormal * distanciaDeEvasion, 0.15f);
            }
        }
    }
}