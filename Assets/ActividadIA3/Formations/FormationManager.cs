using System.Collections.Generic;
using UnityEngine;
using ActividadIA3.Core;
using ActividadIA3.Agents;

namespace ActividadIA3.Formations
{
    public class FormationManager : MonoBehaviour
    {
        public List<SlotAssignment> slots = new List<SlotAssignment>();
        public FormationPattern patron;
        public Static ajusteDeFormacion = new Static();
        public Transform anchorTransform;
        public Vector2 anchorPosition = Vector2.zero;
        public float anchorOrientation = 0f;

        public void UpdateSlotAssignments()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].indice = i;
            }
            if (patron != null)
            {
                ajusteDeFormacion = patron.GetDriftOffset(slots.ToArray());
            }
        }

        public bool AddAgent(FormationAgent agente)
        {
            if (patron == null)
            {
                return false;
            }
            if (patron.SupportsSlots(slots.Count + 1))
            {
                var slot = new SlotAssignment(agente, slots.Count);
                slots.Add(slot);
                UpdateSlotAssignments();
                return true;
              
            }
            return false;


        }

        public bool RemoveAgent(FormationAgent agente)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (ReferenceEquals(slots[i].agente, agente))
                {
                    slots.RemoveAt(i);
                    UpdateSlotAssignments();
                    return true;
                }
            }
            return false;
        }

        public void SetPattern(FormationPattern nuevoPatron)
        {
            patron = nuevoPatron;
            UpdateSlotAssignments();
        }

        private void Update()
        {
            if (patron == null)
            {
                                return;
            }
            if (slots.Count < 2) 
                {
                return;
            }

            Static anchor = ResolveAnchor();

            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                Static transformacionEnPatron = patron.GetSlotTransform(slot.indice);

                Static localizacion = new Static();
                localizacion.posicion = transformacionEnPatron.posicion + anchor.posicion;
                localizacion.orientacion = transformacionEnPatron.orientacion + anchor.orientacion;

                localizacion.posicion -= ajusteDeFormacion.posicion;
                localizacion.orientacion -= ajusteDeFormacion.orientacion;

                slot.agente.SetSlotTarget(localizacion);
            }
        }

        private Static ResolveAnchor()
        {
            if (anchorTransform != null)
            {
                return new Static(anchorTransform.position, anchorTransform.eulerAngles.z);
            }
            if (patron != null)
            {
                var anchorFromPattern = patron.GetAnchorPoint();
                if (anchorFromPattern != null)
                {
                    return anchorFromPattern;
                }
            }
            return new Static(anchorPosition, anchorOrientation);
        }
    }
}
