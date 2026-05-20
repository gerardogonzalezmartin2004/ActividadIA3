using System.Collections.Generic;
using UnityEngine;
using ActividadIA3.Core;

namespace ActividadIA3.Agents
{
    // este scriopt hace que el agente se mueva hacia un objetivo usando arrive, y ademas se separe de sus companeros usando separation. El objetivo puede ser un slot de formacion o un punto de rally libre, dependiendo del modo en que este el agente
    [RequireComponent(typeof(Rigidbody2D))]
    public class FormationAgent : MonoBehaviour
    {
        public Static staticData = new Static();

        public Rigidbody2D rb;
        public Transform targetSlot;

        public float maxAcceleration = 6f;
        public float maxSpeed = 4f;
        public float targetRadius = 0.15f;
        public float slowRadius = 1.0f;
        public float timeToTarget = 0.1f;

        public float separationRadius = 0.8f;
        public float separationStrength = 8f;
        public List<FormationAgent> companeros = new List<FormationAgent>();

        public enum Modo
        { 
            Formacion, 
            RallyLibre 
        }
        public Modo modo = Modo.Formacion;
        public Vector2 rallyTarget;

        private bool dibujarGizmos = true;

        private void Awake()
        {
            if (rb == null) 
            {
                rb = GetComponent<Rigidbody2D>();
            }
            if (targetSlot == null)
            {
                var go = new GameObject(name + "_SlotTarget");
                go.transform.SetParent(transform.parent);
                targetSlot = go.transform;
                targetSlot.position = transform.position;
            }
            SincronizarStatic();
        }

        public void SetSlotTarget(Static localizacion)
        {
            if (modo != Modo.Formacion)
            {
                return;
            }
            targetSlot.position = new Vector3(localizacion.posicion.x, localizacion.posicion.y, targetSlot.position.z);
        }

        public void SetRallyTarget(Vector2 punto)
        {
            modo = Modo.RallyLibre;
            rallyTarget = punto;
        }

        public void VolverAFormacion()
        {
            modo = Modo.Formacion;
        }

        private void FixedUpdate()
        {
            Vector2 destino = modo == Modo.RallyLibre ? rallyTarget : (Vector2)targetSlot.position;

            Vector2 totalAcc = Vector2.ClampMagnitude(CalcularArrive(destino) + CalcularSeparation(), maxAcceleration);

            rb.linearVelocity += totalAcc * Time.fixedDeltaTime;
            if (rb.linearVelocity.magnitude > maxSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

            SincronizarStatic();
        }

        private Vector2 CalcularArrive(Vector2 target)
        {
            Vector2 toTarget = target - rb.position;
            float distance = toTarget.magnitude;

            if (distance < targetRadius)
            {
                rb.linearVelocity *= 0.85f;
                return Vector2.zero;
            }

            float targetSpeed = distance > slowRadius ? maxSpeed : maxSpeed * (distance / slowRadius);
            Vector2 desiredVelocity = toTarget.normalized * targetSpeed;
            return Vector2.ClampMagnitude((desiredVelocity - rb.linearVelocity) / timeToTarget, maxAcceleration);
        }

        private Vector2 CalcularSeparation()
        {
            Vector2 acc = Vector2.zero;
            foreach (var otro in companeros)
            {
                if (otro == null || otro == this) continue;
                Vector2 dir = rb.position - otro.rb.position;
                float dist = dir.magnitude;
                if (dist > 0 && dist < separationRadius)
                {
                    float fuerza = separationStrength * (separationRadius - dist) / separationRadius;
                    acc += dir.normalized * fuerza;
                }
            }
            return acc;
        }

        private void SincronizarStatic()
        {
            staticData.posicion = rb.position;
            staticData.orientacion = rb.rotation;
        }

        private void OnDrawGizmos()
        {
            if (!dibujarGizmos || targetSlot == null) return;
            Gizmos.color = modo == Modo.RallyLibre ? Color.yellow : Color.cyan;
            Gizmos.DrawWireSphere(targetSlot.position, 0.15f);
            Gizmos.DrawLine(transform.position, targetSlot.position);

            Gizmos.color = new Color(1f, 0f, 0f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, separationRadius);
        }
    }
}
