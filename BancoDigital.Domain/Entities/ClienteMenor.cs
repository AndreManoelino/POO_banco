namespace BancoDigital.Domain.Entities
{
    public class ClienteMenor : Cliente
    {
        public string Responsavel { get; private set; } = string.Empty;

        public ClienteMenor(string nome, string cpf, int idade, decimal salario, string responsavel)
            : base(nome, cpf, idade, salario)
        {
            if (idade >= 18)
                throw new Exception("Cliente menor deve ter menos de 18");

            if (string.IsNullOrWhiteSpace(responsavel))
                throw new Exception("Responsável é obrigatório");

            Responsavel = responsavel;
        }

        public override string TipoCliente()
        {
            return "Cliente Menor";
        }
    }
}