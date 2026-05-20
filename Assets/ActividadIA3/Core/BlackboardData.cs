using System;

namespace IA.BlackBoard
{
    // este script define la clase que se usara para almacenar los datos en el blackboard. Cada dato tiene una clave, un tipo y un valor. El tipo se infiere del valor, pero se almacena por separado para facilitar su uso. La clase tambien tiene un metodo generico para obtener el valor con el tipo correcto.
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
