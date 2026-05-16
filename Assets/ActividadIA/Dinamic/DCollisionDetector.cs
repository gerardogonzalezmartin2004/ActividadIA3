using UnityEngine;
namespace IA26.Movement.Dinamic
{
    public class DCollisionDetector : MonoBehaviour
    {
        [SerializeField] private LayerMask capaObstaculos; 

        public DCollision GetCollision(Vector2 position, Vector2 direccion)
        {
            if (direccion == Vector2.zero) return null; // Evita raycast con dirección cero

            RaycastHit2D raycast = Physics2D.Raycast(position,direccion.normalized,direccion.magnitude,capaObstaculos);

            if (raycast.collider != null)
            {
                DCollision collisionOut = new DCollision();
                collisionOut.posicion = raycast.point;
                collisionOut.normal = raycast.normal;
                return collisionOut;
            }
            return null;
        }
    }
}
