namespace aeroporto.Models;

public class Passageiro
{
    public Passageiro(string nomeCompleto, DateTime dataNascimento, string cpf, string numeroPassaporte)
    {
        Id = Guid.NewGuid();
        NomeCompleto = nomeCompleto;
        DataNascimento = dataNascimento;
        CPF = cpf;
        NumeroPassaporte = numeroPassaporte;
    }
    public Guid Id { get; }
    public string NomeCompleto { get; private set; }
    public DateTime DataNascimento { get; private set; }
    public string CPF { get; private set; }
    public string NumeroPassaporte { get; private set; }

    public void AlterarCadastro(string nomeCompleto, DateTime dataNascimento)
    {
        NomeCompleto = nomeCompleto;
        DataNascimento = dataNascimento;
    }

    public override string ToString() => $"Passageiro: {NomeCompleto} | Passaporte: {NumeroPassaporte} | CPF: {CPF}";

}
