using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projetoPassagensAereas
{
    public class Autenticacao
    {
        private const string senhaCorreta = "123456";

        public bool Login()
        {
            Console.Write("Digite a senha: ");
            string senha = Console.ReadLine();

            return senha == senhaCorreta;
        }
    }
}