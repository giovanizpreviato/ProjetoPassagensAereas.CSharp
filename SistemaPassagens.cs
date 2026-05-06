using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projetoPassagensAereas
{
    public class SistemaPassagens
    {
        private List<Passagem> passagens = new List<Passagem>();

        public void Executar()
        {
            int opcao;

            do
            {
                ExibirMenu();
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Cadastrar();
                        break;

                    case 2:
                        Listar();
                        break;

                    case 0:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

            } while (opcao != 0);
        }

        private void ExibirMenu()
        {
            Console.WriteLine("   SISTEMA DE PASSAGENS    ");
            Console.WriteLine("1 - Cadastrar passagem");
            Console.WriteLine("2 - Listar passagens");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");
        }

        private void Cadastrar()
        {
            if (passagens.Count >= 2)
            {
                Console.WriteLine("Limite de 2 passageiros atingido!");
                return;
            }

            Passagem p = new Passagem();

            Console.Write("Nome: ");
            p.Nome = Console.ReadLine();

            Console.Write("Origem: ");
            p.Origem = Console.ReadLine();

            Console.Write("Destino: ");
            p.Destino = Console.ReadLine();

            Console.Write("Data da viagem: ");
            p.DataViagem = Console.ReadLine();

            passagens.Add(p);

            Console.WriteLine("Passagem cadastrada com sucesso!");
        }

        private void Listar()
        {
            if (passagens.Count == 0)
            {
                Console.WriteLine("Nenhuma passagem cadastrada.");
                return;
            }

            foreach (var p in passagens)
            {
                p.Exibir();
            }
        }
    }
}