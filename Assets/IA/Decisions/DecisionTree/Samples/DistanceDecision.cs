using UnityEngine;
namespace IA.Decisions.DecisionTree.Samples
{
    [CreateAssetMenu(fileName = "DTNode", menuName = "IA/Decisions/DecisionTree/Node")]
    public class DistanceDecision : DTDecision
    {

        [SerializeField] private float minDistance;
        public DistanceDecision(DTNode trueNode, DTNode falseNode, float value, float minDistance) : base(trueNode, falseNode, value)
        {
            this.minDistance = minDistance;
           

        }
        protected override bool Check()
        {
            return value < minDistance;
        }

    }
}
