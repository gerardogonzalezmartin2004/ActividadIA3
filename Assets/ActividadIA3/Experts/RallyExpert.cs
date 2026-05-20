using System;
using System.Collections.Generic;
using UnityEngine;
using IA.BlackBoard;
using ActividadIA3.Agents;

namespace ActividadIA3.Experts
{
    // este expert se encarga de manejar el rally point de los agentes. Si hay un punto de rally activo en la pizarra, los agentes se moveran hacia ese punto usando el modo RallyLibre. Si no hay un punto de rally activo, los agentes volveran a su formacion usando el modo Formacion. El expert tiene una insistencia alta cuando se activa un rally point o cuando se desactiva un rally point, para asegurar que los agentes respondan rapidamente a estos cambios.
    public class RallyExpert : Expert
    {
        public const string KEY_RALLY_TARGET = "rallyTarget";

        private readonly List<FormationAgent> agentes;
        private bool rallyActivoUltimaIteracion = false;
        private Vector2 ultimoPunto;

        public RallyExpert(List<FormationAgent> agentes)
        {
            this.agentes = agentes;
        }

        public override float GetInsistence(Blackboard pizarra)
        {
            var data = pizarra.GetDataByKey(KEY_RALLY_TARGET);
            bool hayRally = data != null && data.valor is Vector2;

            if (hayRally)
            {
                Vector2 punto = (Vector2)data.valor;
                if (!rallyActivoUltimaIteracion || punto != ultimoPunto)
                {
                    return 0.9f;
                }
                  
                return 0f;
            }
            else
            {
                return rallyActivoUltimaIteracion ? 0.85f : 0f;
            }
        }

        public override Action[] Run(Blackboard pizarra)
        {
            var data = pizarra.GetDataByKey(KEY_RALLY_TARGET);
            bool hayRally = data != null && data.valor is Vector2;

            if (hayRally)
            {
                Vector2 punto = (Vector2)data.valor;
                ultimoPunto = punto;
                rallyActivoUltimaIteracion = true;

                return new Action[]
                {
                    () => { foreach (var a in agentes) if (a != null) a.SetRallyTarget(punto); }
                };
            }
            else
            {
                rallyActivoUltimaIteracion = false;
                return new Action[]
                {
                    () => { foreach (var a in agentes) if (a != null) a.VolverAFormacion(); }
                };
            }
        }
    }
}
