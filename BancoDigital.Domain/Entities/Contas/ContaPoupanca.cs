namespace BancoDigital.Domain.Entities.Contas
{
    public class ContaPoupanca : Conta
    {
        public ContaPoupanca(int numero, Cliente cliente)
            :base(numero, cliente)
        {
            
        }
        public override void Sacar(decimal valor)
        {
            if (Saldo < valor)
                throw new Exception("Saldo baixo para saque");

            Saldo -= valor;
        }
        
    }
}