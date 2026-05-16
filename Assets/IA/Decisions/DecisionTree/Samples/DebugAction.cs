using UnityEngine;
namespace IA.Decisions.DecisionTree.Samples
{
    [CreateAssetMenu(fileName = "DebugAction", menuName = "IA/Decisions/Actions/Debug")]

    public class DebugAction : DTAction
{
       [SerializeField] private  string message;
        public DebugAction(string message):base()
        {
            this.message = message;
        }
        public override DTNode Evaluate()
        {
            Debug.Log(message);
            return base.Evaluate();
        }
        // utilizar interfaces para las distancias con execute y por parametro con lainterfaz
        
}
}
