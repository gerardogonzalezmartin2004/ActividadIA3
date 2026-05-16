using System;
using UnityEngine;
using IA.BlackBoard;
using ActividadIA3.Formations;
using ActividadIA3.Formations.Patterns;

namespace ActividadIA3.Experts
{
    public class FormationExpert : Expert
    {
        public const string KEY_ACTIVE_FORMATION = "activeFormation";

        private readonly FormationManager manager;
        private string ultimoPatron = "";

        public float spacingLinea = 1.5f;
        public float radioCirculo = 2f;
        public float ladoTriangulo = 3f;
        public float separacionMinima = 1.2f;

        public FormationExpert(FormationManager manager)
        {
            this.manager = manager;
        }

        public override float GetInsistence(Blackboard pizarra)
        {
            var data = pizarra.GetDataByKey(KEY_ACTIVE_FORMATION);
            if (data == null || !(data.valor is string))
            {
                return 0f;
            }
            string nombre = (string)data.valor;
            return nombre != ultimoPatron ? 0.2f : 0f;
        }

        public override Action[] Run(Blackboard pizarra)
        {
            var data = pizarra.GetDataByKey(KEY_ACTIVE_FORMATION);
            if (data == null)
            {
                return null;
            }
            string nombre = (string)data.valor;

            return new Action[]
            {
                () =>
                {
                    FormationPattern nuevo = CrearPatron(nombre);
                    if (nuevo == null) return;
                    manager.SetPattern(nuevo);
                    ultimoPatron = nombre;
                }
            };
        }

        private FormationPattern CrearPatron(string nombre)
        {
            switch (nombre.ToLowerInvariant())
            {
                case "line":     return new LinePattern(spacingLinea);
                case "circle":   return new DefensiveCirclePattern(radioCirculo, separacionMinima, escalarRadio: true);
                case "triangle": return new EquilateralTrianglePattern(ladoTriangulo, separacionMinima);
                default:         return null;
            }
        }
    }
}
