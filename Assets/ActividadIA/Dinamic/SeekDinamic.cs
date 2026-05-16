using IA26.Movement;
using UnityEngine;


public class SeekDinamic : MovementBehavior
{
    [SerializeField] protected Rigidbody2D target;
    [SerializeField] protected float maxAcceleration;
    [SerializeField] protected float maxSpeed = 5f;
    [SerializeField] protected Rigidbody2D agent;

    
    [SerializeField] protected bool aplicarEnUpdate = true;

    public override SteeringOutput GetSteering()
    {
        SteeringOutput sOut = new SteeringOutput();
        sOut.linear = (target.position - agent.position).normalized * maxAcceleration;
        return sOut;
    }

    public void Update()
    {
        if (!aplicarEnUpdate) return;

        SteeringOutput sOut = GetSteering();
        agent.linearVelocity += sOut.linear * Time.deltaTime;

        if (agent.linearVelocity.magnitude > maxSpeed)
            agent.linearVelocity = agent.linearVelocity.normalized * maxSpeed;
    }
}