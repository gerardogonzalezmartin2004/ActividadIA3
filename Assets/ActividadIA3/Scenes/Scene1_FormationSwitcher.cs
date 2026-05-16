using System.Collections.Generic;
using UnityEngine;
using ActividadIA3.Core;
using ActividadIA3.Agents;
using ActividadIA3.Formations;
using ActividadIA3.Formations.Patterns;
using ActividadIA3.Experts;

namespace ActividadIA3.Scenes
{
    public class Scene1_FormationSwitcher : MonoBehaviour
    {
        public BlackboardHost blackboardHost;
        public FormationManager formationManager;
        public List<FormationAgent> agentes = new List<FormationAgent>();

        [Header("Patron inicial")]
        public string patronInicial = "line";

        private FormationExpert formationExpert;

        private void Start()
        {
            formationManager.SetPattern(new LinePattern());
            foreach (var a in agentes)
            {
                formationManager.AddAgent(a);
                a.companeros = agentes;
            }

            formationExpert = new FormationExpert(formationManager);
            blackboardHost.pizarra.AddExpert(formationExpert);
            blackboardHost.pizarra.SetData(FormationExpert.KEY_ACTIVE_FORMATION, patronInicial);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                blackboardHost.pizarra.SetData(FormationExpert.KEY_ACTIVE_FORMATION, "line");

            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {

                blackboardHost.pizarra.SetData(FormationExpert.KEY_ACTIVE_FORMATION, "circle");
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                blackboardHost.pizarra.SetData(FormationExpert.KEY_ACTIVE_FORMATION, "triangle");

            }
        }
    }
}
