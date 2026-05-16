using System;
using UnityEngine;
using IA.BlackBoard;

namespace ActividadIA3.Core
{
    [DisallowMultipleComponent]
    public class BlackboardHost : MonoBehaviour
    {
        public Blackboard pizarra { get; private set; } = new Blackboard();

        [SerializeField] private bool ejecutarEnUpdate = true;

        private void Update()
        {
            if (!ejecutarEnUpdate)
            {
                return;
            }
            EjecutarIteracion();
        }

        public void EjecutarIteracion()
        {
            Action[] acciones = pizarra.Update();
            if (acciones == null)
            {
                return;
            }
            foreach (var accion in acciones) accion?.Invoke();
        }
    }
}
