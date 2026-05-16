using UnityEngine;
using UnityEngine.AI;

public class NavMeshPathFollower : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private Transform destination;
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float maxAcceleration = 10f;
    [SerializeField] private float faseAlObjetivo = 0.5f;
    [SerializeField] private float distanciaParada = 0.3f;

    [SerializeField] private Transform[] vertices;

    private Vector3[] corners;
    private float parametroActual = 0f;
    private bool haTerminado = false;
    private Vector3 puntoObjetivo;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (vertices != null && vertices.Length >= 2)
        {
           
            corners = new Vector3[vertices.Length];

            
            for (int i = 0; i < vertices.Length; i++)
            {
                corners[i] = vertices[i].position;
            }
        }
        else
        {
            NavMeshPath navPath = new NavMeshPath();
            NavMesh.CalculatePath(transform.position, destination.position, NavMesh.AllAreas, navPath);
            corners = navPath.corners;
        }
    }

    float GetParam(Vector3 pos, float ultimoParametro)
    {
        float distanciaMasCercana = Mathf.Infinity;
        float parametroMasCercano = 0f;
        int desde = (int)ultimoParametro;

        for (int i = desde; i < corners.Length - 1; i++)
        {
            Vector3 dir = corners[i + 1] - corners[i];
            float proy = Mathf.Clamp01(Vector3.Dot(pos - corners[i], dir) / Vector3.Dot(dir, dir));
            Vector3 punto = corners[i] + proy * dir;
            float dist = Vector3.Distance(pos, punto);
            if (dist < distanciaMasCercana)
            {
                distanciaMasCercana = dist;
                parametroMasCercano = i + proy;
            }
        }
        return parametroMasCercano;
    }

    Vector3 GetPosition(float parametro)
    {
        int idx = Mathf.FloorToInt(parametro);
        if (idx >= corners.Length - 1) 
        {
            return corners[corners.Length - 1];
        }
        return Vector3.Lerp(corners[idx], corners[idx + 1], parametro - idx);
    }

    void Update()
    {
        if (corners == null || corners.Length < 2) 
        {
            return;
        }

        if (Vector3.Distance(transform.position, corners[corners.Length - 1]) < distanciaParada)
        {
            haTerminado = true;
        }

        if (haTerminado)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float nuevoParam = GetParam(transform.position, parametroActual);
        if (nuevoParam > parametroActual) 
        {
            parametroActual = nuevoParam;
        }
        float maxParam = corners.Length - 1;

      
        float siguienteVertice = Mathf.Floor(parametroActual) + 1f;
        float limiteObjetivo = Mathf.Min(siguienteVertice, maxParam);
        float paramObj = Mathf.Min(parametroActual + faseAlObjetivo, limiteObjetivo);

        puntoObjetivo = GetPosition(paramObj);

        rb.linearVelocity += (puntoObjetivo - transform.position).normalized * maxAcceleration * Time.deltaTime;
        if (rb.linearVelocity.magnitude > maxSpeed)
        {

            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }
    

    void OnDrawGizmos()
    {
        if (corners == null) return;

        // Path 
        Gizmos.color = Color.cyan;
        for (int i = 0; i < corners.Length - 1; i++)
        {

            Gizmos.DrawLine(corners[i], corners[i + 1]);
        }

        for (int i = 0; i < corners.Length; i++)
        {
            
            if (i == 0)
            {
                Gizmos.color = Color.green;
            }           
            else if (i == corners.Length - 1)
            {
                Gizmos.color = Color.red;
            }          
            else
            {
                Gizmos.color = Color.yellow;
            }

            Gizmos.DrawSphere(corners[i], 0.15f);
        }


        Gizmos.color = Color.white;
        Gizmos.DrawSphere(puntoObjetivo, 0.2f);
       
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, puntoObjetivo);
    }
}