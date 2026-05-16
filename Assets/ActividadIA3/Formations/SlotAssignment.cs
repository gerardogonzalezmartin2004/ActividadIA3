using ActividadIA3.Agents;

namespace ActividadIA3.Formations
{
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
