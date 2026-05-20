using ActividadIA3.Agents;

namespace ActividadIA3.Formations
{
    // este script es una clase simple que asigna un agente a un indice de slot en la formacion. El indice de slot se usa para calcular la posicion del slot en el patron de formacion, y el agente es el que se movera hacia esa posicion usando arrive y separation. Esta clase se usa en el FormationManager para mantener un registro de que agente esta asignado a cada slot de la formacion.
    public class SlotAssignment
    {
        public FormationAgent agente;
        public int indice;

        public SlotAssignment(FormationAgent agente, int indice = 0)
        {
            this.agente = agente;
            this.indice = indice;
        }
    }
}
