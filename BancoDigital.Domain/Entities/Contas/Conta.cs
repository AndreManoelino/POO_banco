namespace BancoDigital.Domain.Entities.Contas;

public abstract class Conta
{
    public int Numero { get; protected set;}
    public decimal Saldo { get; protected set;}

    public Cliente Cliente { get; protected set;}

    public Conta(int numero, Cliente cliente)
    {
        Numero = numero;
        Cliente = cliente;
        Saldo = 0;
    }        

    public void Depositar(decimal valor)
    {
        if (valor <= 0)
            throw new Exception("Valor inválido!");
        Saldo += valor;
    }
    public abstract void Sacar(decimal valor);
}
