namespace aeroporto.Models;

public class CompanhiaAerea
{
    public CompanhiaAerea(string codigoIata, string nome, string paisOrigem)
    {
        Id = Guid.NewGuid();
        CodigoIata = codigoIata;
        Nome = nome;
        PaisOrigem = paisOrigem;
    }
    public Guid Id { get; }
    public string CodigoIata { get; }
    public string Nome { get; private set; }
    public string PaisOrigem { get; }

    public void EditarCadastro(string nome) => Nome = nome;
    public override string ToString() => $"Companhia Aérea: {Nome} | IATA: {CodigoIata} | País: {PaisOrigem}";
}
