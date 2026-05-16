using System.Collections.Generic;
using UnityEngine;
using ActividadIA3.Core;
using ActividadIA3.Agents;
using ActividadIA3.Formations;
using ActividadIA3.Formations.Patterns;
using ActividadIA3.Experts;

namespace ActividadIA3.Scenes
{
    public class Scene3_ObstacleEvasion : MonoBehaviour
    {
        public BlackboardHost blackboardHost;
        public FormationManager formationManager;
        public List<FormationAgent> agentes = new List<FormationAgent>();

        [Header("Movimiento de la formacion")]
        public Transform anchorMovil;
        public Vector2 direccionMovimiento = Vector2.right;
        public float velocidadMovimiento = 1.5f;

        [Header("Deteccion de obstaculos")]
        public List<Transform> obstaculos = new List<Transform>();
        public float radioDeteccionAgente = 2.5f;
        public string patronInicial = "triangle";

        private FormationExpert formationExpert;
        private ObstacleAvoidanceExpert obstacleExpert;

        private void Start()
        {
            if (anchorMovil != null) 
            {
                formationManager.anchorTransform = anchorMovil;
            }

            formationManager.SetPattern(new EquilateralTrianglePattern());
            foreach (var a in agentes)
            {
                formationManager.AddAgent(a);
                a.companeros = agentes;
            }

            formationExpert = new FormationExpert(formationManager);
            obstacleExpert = new ObstacleAvoidanceExpert(agentes);

            blackboardHost.pizarra.AddExpert(formationExpert);
            blackboardHost.pizarra.AddExpert(obstacleExpert);
            blackboardHost.pizarra.SetData(FormationExpert.KEY_ACTIVE_FORMATION, patronInicial);
        }

        private void Update()
        {
            if (anchorMovil != null)
            {
                anchorMovil.position += (Vector3)(direccionMovimiento.normalized * velocidadMovimiento * Time.deltaTime);
            }

            var detectados = new List<Vector2>();
            foreach (var a in agentes)
            {
                if (a == null) continue;
                foreach (var obs in obstaculos)
                {
                    if (obs == null) continue;
                    Vector2 obsPos = obs.position;
                    if (Vector2.Distance(a.rb.position, obsPos) <= radioDeteccionAgente)
                    {
                        if (!detectados.Contains(obsPos)) 
                        {
                            detectados.Add(obsPos);
                        }
                    }
                }
            }

            if (detectados.Count > 0)
              
            {
                blackboardHost.pizarra.SetData(ObstacleAvoidanceExpert.KEY_OBSTACLES, detectados);
            }
            else
            {

                blackboardHost.pizarra.RemoveData(ObstacleAvoidanceExpert.KEY_OBSTACLES);
            }
        }

        private void OnDrawGizmos()
        {
            if (obstaculos == null) 
            {
                return;

            }
            Gizmos.color = Color.red;
            foreach (var o in obstaculos)
            {
                if (o == null) 
                {
                    continue;
                }
                Gizmos.DrawWireSphere(o.position, 0.4f);
            }
            if (anchorMovil != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(anchorMovil.position, 0.3f);
                Gizmos.DrawLine(anchorMovil.position,anchorMovil.position + (Vector3)(direccionMovimiento.normalized * 2f));
            }
        }
    }
}
