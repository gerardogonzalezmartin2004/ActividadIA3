using ActividadIA3.Core;

namespace ActividadIA3.Formations
{
    public interface FormationPattern
    {
        Static GetDriftOffset(SlotAssignment[] slots);
        Static GetAnchorPoint();
        Static GetSlotTransform(int indice);
        bool SupportsSlots(int numSlots);
    }
}
