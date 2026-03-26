using System.Runtime.CompilerServices;

namespace BancoDigital.Domain.Entities;

public class ClienteAdulto : Cliente
{
    public ClienteAdulto(string nome, string cpf, int idade, decimal salario) 
        : base(nome,cpf,idade, salario)
    {
        if (idade < 18)
            throw new Exception("Cliente adulto deve ter 18 anos !");
    }
    public override string TipoCliente()
    {
        return "Cliente Adulto.";
    }
        
}
