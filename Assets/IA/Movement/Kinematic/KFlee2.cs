using UnityEngine;

namespace IA26.Movement.Kinematic
{
    public class KFlee2 : KSeek
    {
        /*
      private void Update()
      {
          SteeringOutput sOut = GetSteering();
          transform.Translate(sOut.linear * -Time.deltaTime);
      }
        */
        public override SteeringOutput GetSteering()
        {
            return base.GetSteering() * -1;
        }
    }
}


