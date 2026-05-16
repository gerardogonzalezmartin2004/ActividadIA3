using IA.Movement.Combination;
using IA26.Movement.Kinematic;
using UnityEngine;

public class TestBlending : MonoBehaviour
{
    [SerializeField] private BlendedSteering batidora;
   
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            //Seek al 100%
            batidora.SetWeight<KSeek>( 1f);
            //Flee al 0%
            batidora.SetWeight<KFlee>(0f);
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            //Seek al 0%
            batidora.SetWeight<KSeek>(0f);
            //Flee al 100%
            batidora.SetWeight<KFlee>(1f);
        }
    }
}

