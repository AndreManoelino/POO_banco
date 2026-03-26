namespace BancoDigital.Domain.Entities.Contas
{
    public class ContaCorrente : Conta
    {
        public decimal Limite { get; private set;}

        public ContaCorrente(int numero, Cliente cliente, decimal limite)
            :base(numero, cliente)
        {
            Limite = limite;
        }
        public override void Sacar(decimal valor)
        {
            if (Saldo + Limite < valor)
                throw new Exception("Saldo insuficiente para saque.");

            Saldo -= valor;
        }
    }
}