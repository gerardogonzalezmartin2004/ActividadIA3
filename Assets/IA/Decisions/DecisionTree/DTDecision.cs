using UnityEngine;

namespace IA.Decisions.DecisionTree
{
    public class DTDecision : DTNode 
    {
       [SerializeField] private DTNode trueNode;
        [SerializeField] private DTNode falseNode;
        protected float value;
        public DTDecision(DTNode trueNode, DTNode falseNode, float value)
        {
            this.trueNode = trueNode;
            this.falseNode = falseNode;
            this.value = value;
        }
        public override DTNode Evaluate()
        {
            if(Check())
            {
                return trueNode.Evaluate();
            }
            else
            {
                return falseNode.Evaluate();
            }
        }
        protected virtual bool Check()
        {
            return true;
        }
    }
}

