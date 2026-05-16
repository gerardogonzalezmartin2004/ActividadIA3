using System.Collections.Generic;
using UnityEngine;
using ActividadIA3.Core;
using ActividadIA3.Agents;
using ActividadIA3.Formations;
using ActividadIA3.Formations.Patterns;
using ActividadIA3.Experts;

namespace ActividadIA3.Scenes
{
    public class Scene2_ClickAndConverge : MonoBehaviour
    {
        public BlackboardHost blackboardHost;
        public FormationManager formationManager;
        public List<FormationAgent> agentes = new List<FormationAgent>();
        public Camera camara;

        [Header("Configuracion")]
        public float umbralProximidad = 2.5f;
        public float duracionRally = 5f;
        public string patronInicial = "circle";

        private FormationExpert formationExpert;
        private RallyExpert rallyExpert;
        private float tiempoRallyRestante = 0f;

        private void Start()
        {
            if (camara == null) 
            {
                camara = Camera.main;
            }

            formationManager.SetPattern(new DefensiveCirclePattern());
            foreach (var a in agentes)
            {
                formationManager.AddAgent(a);
                a.companeros = agentes;
            }

            formationExpert = new FormationExpert(formationManager);
            rallyExpert = new RallyExpert(agentes);

            blackboardHost.pizarra.AddExpert(formationExpert);
            blackboardHost.pizarra.AddExpert(rallyExpert);
            blackboardHost.pizarra.SetData(FormationExpert.KEY_ACTIVE_FORMATION, patronInicial);
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mundo3D = camara.ScreenToWorldPoint(new Vector3(
                    Input.mousePosition.x, Input.mousePosition.y, -camara.transform.position.z));
                Vector2 punto = new Vector2(mundo3D.x, mundo3D.y);
                EvaluarClick(punto);
            }

            if (tiempoRallyRestante > 0f)
            {
                tiempoRallyRestante -= Time.deltaTime;
                if (tiempoRallyRestante <= 0f)
                {

                    blackboardHost.pizarra.RemoveData(RallyExpert.KEY_RALLY_TARGET);
                }
            }
        }

        private void EvaluarClick(Vector2 punto)
        {
            foreach (var a in agentes)
            {
                if (a == null) 
                {
                    continue;
                }
                if (Vector2.Distance(a.rb.position, punto) <= umbralProximidad)
                {
                    blackboardHost.pizarra.SetData(RallyExpert.KEY_RALLY_TARGET, punto);
                    tiempoRallyRestante = duracionRally;
                    return;
                }
            }
        }

        private void OnDrawGizmos()
        {
            var pizarra = blackboardHost != null ? blackboardHost.pizarra : null;
            if (pizarra == null) 
            {
                return;
            }
            var data = pizarra.GetDataByKey(RallyExpert.KEY_RALLY_TARGET);
            if (data == null || !(data.valor is Vector2 punto))
            {
                return;
            }
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(new Vector3(punto.x, punto.y, 0f), 0.5f);
        }
    }
}
