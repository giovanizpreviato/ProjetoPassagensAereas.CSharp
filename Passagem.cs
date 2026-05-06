namespace projetoPassagensAereas
{
    public class Passagem
    {
        public string Nome { get; set; }
        public string Origem { get; set; }
        public string Destino { get; set; }
        public string DataViagem { get; set; }

        public void Exibir()
        {
            System.Console.WriteLine($"Nome: {Nome}");
            System.Console.WriteLine($"Origem: {Origem}");
            System.Console.WriteLine($"Destino: {Destino}");
            System.Console.WriteLine($"Data: {DataViagem}");
        }
    }
}