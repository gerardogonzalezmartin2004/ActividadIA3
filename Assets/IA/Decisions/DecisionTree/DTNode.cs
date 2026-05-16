using UnityEngine;

namespace IA.Decisions.DecisionTree
{
    public abstract class DTNode : ScriptableObject
    {
        public abstract DTNode Evaluate();
    }
}