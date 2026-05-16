using System;

namespace IA.BlackBoard
{
    public class BlackboardData
    {
        public string clave;
        public Type tipo;
        public object valor;

        public BlackboardData(string clave, object valor)
        {
            this.clave = clave;
            this.valor = valor;
            this.tipo = valor?.GetType();
        }

        public T GetValue<T>() => valor is T t ? t : default;
    }
}
