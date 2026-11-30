
/*
 * Serviço REST
 * Desenvolvido em aula
 * */

namespace CalcRest.Model
{
    /// <summary>
    /// Model para transportar resultados
    /// </summary>
    public class Res
    {
        int soma;
        int sub;

        public Res() { }

        public int Soma
        {
            get { return soma; }
            set { soma = value; }
        }

        public int Sub
        {
            get { return sub; }
            set { sub = value; }
        }
    }
}
