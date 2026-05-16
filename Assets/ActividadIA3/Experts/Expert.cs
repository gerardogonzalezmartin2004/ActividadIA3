using System;

namespace IA.BlackBoard
{
    public abstract class Expert
    {
        public abstract float GetInsistence(Blackboard pizarra);
        public abstract Action[] Run(Blackboard pizarra);
    }
}
