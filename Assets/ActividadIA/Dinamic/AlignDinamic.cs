using UnityEngine;

namespace IA26.Movement.Dinamic
{
    public class AlignDinamic : MovementBehavior
{
    [SerializeField] protected Rigidbody2D agente;
    [SerializeField] protected Rigidbody2D objetivo;
    [SerializeField] protected float rotacionMaxima;
    [SerializeField] protected float aceleracionMaximaAngular;
    [SerializeField] protected float margenDeEntrada;
    [SerializeField] protected float margenDeDesaceleracion;
    [SerializeField] protected float tiempoAlObjetivo;
    [SerializeField] protected bool aplicarEnUpdate = true;

    public override SteeringOutput GetSteering()
    {
        float errorAngular = objetivo.rotation - agente.rotation;// elerror_angular es la resta de la orientación del agente a la orientación del objetivo
            errorAngular = Mathf.Repeat(errorAngular + 180, 360) - 180;// se mapea el error_angular a un rango entre -180º y 180º (-π y π)
            float magnitudDeRotacion = Mathf.Abs(errorAngular);// el valor absoluto del error_angular, por lo tanto, será la magnitud_de_rotación
            float rotacionObjetivo;
            if (magnitudDeRotacion< margenDeEntrada)
            {
                return new SteeringOutput { linear = Vector2.zero, angular = 0 }; // si lamagnitud_de_rotaciónes menor que el margen_de_entrada, no devolver nada

            }

            if(magnitudDeRotacion < margenDeDesaceleracion)// si lamagnitud_de_rotaciónes menor que el margen_de_desaceleración,
            {
                 rotacionObjetivo = (rotacionMaxima / margenDeDesaceleracion) * magnitudDeRotacion;// la rotación_objetivo es proporcional a la magnitud_de_rotación
            }
            else
            {
                rotacionObjetivo = rotacionMaxima;// la rotación_objetivo será igual a la rotación_máxima

            }
           rotacionObjetivo *= Mathf.Sign(errorAngular);// aplicar a la rotación_objetivo el mismo símbolo (positivo o negativo) que el error_angular
            SteeringOutput sOut = new SteeringOutput();//se crea un objeto sOut = new SteeringOutput()
            sOut.angular = (rotacionObjetivo - agente.angularVelocity) / tiempoAlObjetivo;// sOut.angular = rotación_objetivo. Diferencia con la rotación del agente,ajustada para llegar en el tiempo_al_objetivo
            float magnitudDeAceleracionIdeal = Mathf.Abs(sOut.angular);//magnitud de la aceleración ideal
            if (magnitudDeAceleracionIdeal > aceleracionMaximaAngular)//si la magnitud de la aceleración ideal es mayor que la aceleración_angular_máxima,
            {
                sOut.angular = Mathf.Sign(sOut.angular) * aceleracionMaximaAngular;// mantengo el símbolo de la rotación y luego se multiplica por laaceleración_angular_máxima
            }
            return sOut;
        
    }
    public void Update()
    {
        if (!aplicarEnUpdate) return;
        SteeringOutput sOut = GetSteering();
        agente.angularVelocity += sOut.angular * Time.deltaTime;
    }
    }
}
