using aeroporto.Enum;

namespace aeroporto.Models;

public class Voo
{
    public Voo(string codigoVoo, CompanhiaAerea companhiaAerea, string aeroportoOrigem, string aeroportoDestino, DateTime dataHoraPartida, int duracaoEstimada, StatusVooEnum status)
    {
        Id = Guid.NewGuid();
        CodigoVoo = codigoVoo;
        CompanhiaAerea = companhiaAerea;
        AeroportoOrigem = aeroportoOrigem;
        AeroportoDestino = aeroportoDestino;
        DataHoraPartida = dataHoraPartida;
        DuracaoEstimada = duracaoEstimada;
        Status = status;
    }

    public Guid Id { get; }
    public string CodigoVoo { get; }
    public CompanhiaAerea CompanhiaAerea { get; private set; }
    public string AeroportoOrigem { get; private set; }
    public string AeroportoDestino { get; private set; }
    public DateTime DataHoraPartida { get; private set; }
    public int DuracaoEstimada { get; private set; }
    public StatusVooEnum Status { get; private set; }

    public void AlterarStatusVoo(StatusVooEnum status)
    {
        Status = status;
    }

    public void AlterarDadosVoo(string aeroportoOrigem, string aeroportoDestino, DateTime dataHoraPartida, int duracaoEstimada)
    {
        AeroportoOrigem = aeroportoOrigem;
        AeroportoDestino = aeroportoDestino;
        DataHoraPartida = dataHoraPartida;
        DuracaoEstimada = duracaoEstimada;
    }

    public override string ToString() => $"Voo: {CodigoVoo} | Origem: {AeroportoOrigem} | Destino: {AeroportoDestino} | Partida: {DataHoraPartida} | Duração: {DuracaoEstimada} Minutos| Status: {Status}";
}

