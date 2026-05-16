using IA.Decisions.DecisionTree.Samples;
using IA.Decisions.DecisionTree;
using UnityEngine;

public class Mike : MonoBehaviour
{
  [SerializeField]  private DTNode root;
    private void Awake()
    {
      
       root.Evaluate();
    }
    private void Update()
    {
        root.Evaluate();
    }
}
