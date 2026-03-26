namespace BancoDigital.Domain.Entities
{
    public abstract class Cliente
    {
        public string Nome { get; protected set; }
        public string CPF { get; protected set; }
        public int Idade { get; protected set; }
        public decimal Salario { get; protected set; }

        public Cliente(string nome, string cpf, int idade, decimal salario)
        {
            ValidarIdade(idade);

            Nome = nome;
            CPF = cpf;
            Idade = idade;
            Salario = salario;
        }

        private void ValidarIdade(int idade)
        {
            if (idade < 0)
                throw new Exception("Idade inválida");
        }

        public abstract string TipoCliente();
    }
}