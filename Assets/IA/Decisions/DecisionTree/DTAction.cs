namespace IA.Decisions.DecisionTree
{
    public class DTAction : DTNode
    {
        public DTAction()
        {
        }
        public override DTNode Evaluate()
            {
            return this;
        }
    }
}
