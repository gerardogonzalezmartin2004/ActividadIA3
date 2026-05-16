using System;
using System.Collections.Generic;

namespace IA.BlackBoard
{
    public class Blackboard
    {
        public List<BlackboardData> entradas = new List<BlackboardData>();
        public List<Expert> expertos = new List<Expert>();

        public BlackboardData GetDataByKey(string clave)
        {
            foreach (var entrada in entradas)
            {
                if (entrada.clave == clave) 
                {
                    return entrada;
                }
            }
            return null;
        }

        public void SetData(string clave, object valor)
        {
            var existente = GetDataByKey(clave);
            if (existente != null)
            {
                existente.valor = valor;
                existente.tipo = valor?.GetType();
                return;
            }
            entradas.Add(new BlackboardData(clave, valor));
        }

        public bool RemoveData(string clave)
        {
            for (int i = 0; i < entradas.Count; i++)
            {
                if (entradas[i].clave == clave)
                {
                    entradas.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public void AddExpert(Expert experto)
        {
            if (experto != null && !expertos.Contains(experto)) 
            {
                expertos.Add(experto);
            }
        }

        public void RemoveExpert(Expert experto) => expertos.Remove(experto);

        public Action[] Update()
        {
            Expert mejorExperto = null;
            float mayorInsistencia = float.NegativeInfinity;

            foreach (var experto in expertos)
            {
                if (experto == null) continue;
                float insistencia = experto.GetInsistence(this);
                if (insistencia > mayorInsistencia)
                {
                    mayorInsistencia = insistencia;
                    mejorExperto = experto;
                }
            }

            if (mejorExperto == null || mayorInsistencia <= 0f) 
            {
                return null;
            }
            return mejorExperto.Run(this);
        }
    }
}
