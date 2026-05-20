using ActividadIA3.Core;

namespace ActividadIA3.Formations
{
    // este script define la interfaz que deben implementar los patrones de formacion, para que el sistema de formaciones pueda usarlos
    public interface FormationPattern
    {
        Static GetDriftOffset(SlotAssignment[] slots);
        Static GetAnchorPoint();
        Static GetSlotTransform(int indice);
        bool SupportsSlots(int numSlots);
    }
}
