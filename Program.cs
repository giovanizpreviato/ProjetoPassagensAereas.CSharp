using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projetoPassagensAereas
{
    class Program
    {
        static void Main(string[] args)
        {
            Autenticacao auth = new Autenticacao();

            if (!auth.Login())
            {
                Console.WriteLine("Acesso negado!");
                return;
            }

            SistemaPassagens sistema = new SistemaPassagens();
            sistema.Executar();
        }
    }
}