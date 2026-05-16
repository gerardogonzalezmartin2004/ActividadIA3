using System;
using System.Collections.Generic;
using UnityEngine;
using IA.BlackBoard;
using ActividadIA3.Agents;

namespace ActividadIA3.Experts
{
    public class ObstacleAvoidanceExpert : Expert
    {
        public const string KEY_OBSTACLES = "obstacles";

        private readonly List<FormationAgent> agentes;
        public float radioInfluencia = 1.8f;
        public float fuerzaEvasion = 6f;

        private readonly HashSet<FormationAgent> enEvasion = new HashSet<FormationAgent>();

        public ObstacleAvoidanceExpert(List<FormationAgent> agentes)
        {
            this.agentes = agentes;
        }

        public override float GetInsistence(Blackboard pizarra)
        {
            var data = pizarra.GetDataByKey(KEY_OBSTACLES);
            if (data != null && data.valor is List<Vector2> lista && lista.Count > 0)
            {
                foreach (var a in agentes)
                {
                    if (a == null) 
                    {
                        continue;
                    }

                    foreach (var obs in lista)
                    {
                        if (Vector2.Distance(a.rb.position, obs) <= radioInfluencia) return 0.7f;
                    }
                }
            }
            return enEvasion.Count > 0 ? 0.35f : 0f;
        }

        public override Action[] Run(Blackboard pizarra)
        {
            var data = pizarra.GetDataByKey(KEY_OBSTACLES);
            var obstaculos = (data?.valor is List<Vector2> lst) ? new List<Vector2>(lst) : new List<Vector2>();

            return new Action[]
            {
                () =>
                {
                    foreach (var a in agentes)
                    {
                         if (a == null)
                         {
                               continue;
                         }

                        Vector2 empuje = Vector2.zero;
                        foreach (var obs in obstaculos)
                        {
                            Vector2 dir = a.rb.position - obs;
                            float dist = dir.magnitude;
                            if (dist > 0 && dist < radioInfluencia)
                            {
                                float fuerza = fuerzaEvasion * (radioInfluencia - dist) / radioInfluencia;
                                empuje += dir.normalized * fuerza;
                            }
                        }

                        if (empuje != Vector2.zero)
                        {
                            Vector2 bypass = a.rb.position + empuje.normalized * radioInfluencia * 1.5f;
                            a.SetRallyTarget(bypass);
                            enEvasion.Add(a);
                        }
                        else if (enEvasion.Contains(a))
                        {
                            a.VolverAFormacion();
                            enEvasion.Remove(a);
                        }
                    }
                }
            };
        }
    }
}
