using UnityEngine;
namespace IA26.Movement.Dinamic
{
    public class PATH : MonoBehaviour
    {
        public Transform[] vertices; 

        public float GetParam(Vector2 posicionDelAgente, float ultimoParametro)
        {
            float distanciaMasCercana = Mathf.Infinity;
            float parametroMasCercano = 0f;
            int ultimoparametro = (int)ultimoParametro;

            for (int i = ultimoparametro; i < vertices.Length - 1; i++)
            {
                Vector2 vertice = vertices[i].position;
                Vector2 vertice1 = vertices[i + 1].position;
                Vector2 direccion = vertice1 - vertice;

                float proyeccion = Vector2.Dot(posicionDelAgente - vertice, direccion)/ Vector2.Dot(direccion, direccion);
                proyeccion = Mathf.Clamp01(proyeccion);

                Vector2 puntoEnSegmento = vertice + proyeccion * direccion;
                float distancia = Vector2.Distance(posicionDelAgente, puntoEnSegmento);

                if (distancia < distanciaMasCercana)
                {
                    distanciaMasCercana = distancia;
                    parametroMasCercano = i + proyeccion;
                }
            }
            return parametroMasCercano;
        }
       
        public Vector2 GetPosition(float parametro)
        {
            int indice = Mathf.FloorToInt(parametro);
            if (indice >= vertices.Length - 1)
            { 
            
                return vertices[vertices.Length - 1].position;
            }

            Vector2 verticeA = vertices[indice].position;
            Vector2 verticeB = vertices[indice + 1].position;
            float parteDecimal = parametro - indice;
            return Vector2.Lerp(verticeA, verticeB, parteDecimal);
        }

        private void OnDrawGizmos()
        {
            if (vertices == null || vertices.Length < 2) 
            {
                return;
            }

            for (int i = 0; i < vertices.Length; i++)
            {
                if (vertices[i] == null)
                {
                  continue;
                }

                if (i == 0)
                {
                    Gizmos.color = Color.green; 
                }
                else if (i == vertices.Length - 1)
                {
                    Gizmos.color = Color.red;
                }
                else
                {
                    Gizmos.color = Color.yellow; 
                } 
                Gizmos.DrawSphere(vertices[i].position, 0.15f);

                // Línea entre vértices
                if (i < vertices.Length - 1 && vertices[i + 1] != null)
                {
                    Gizmos.color = Color.cyan;
                    Gizmos.DrawLine(vertices[i].position, vertices[i + 1].position);
                }
            }
        }
    }
}