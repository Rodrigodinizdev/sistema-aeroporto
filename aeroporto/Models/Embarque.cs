using aeroporto.Enum;

namespace aeroporto.Models;

public class Embarque
{
    public Embarque(Passageiro passageiro, Voo voo, ClasseVooEnum classe, string poltrona, DateTime dataEmissaoBilhete)
    {
        Id = Guid.NewGuid();
        Passageiro = passageiro;
        Voo = voo;
        Classe = classe;
        Poltrona = poltrona;
        DataEmissãoBilhete = dataEmissaoBilhete;
    }

    public Guid Id { get; }
    public Passageiro Passageiro { get; private set; }
    public Voo Voo { get; private set; }
    public ClasseVooEnum Classe { get; private set; }
    public string Poltrona { get; private set; }
    public DateTime DataEmissãoBilhete { get; private set; }

    public void AlterarEmbarque(Passageiro passageiro, Voo voo, ClasseVooEnum classe, string poltrona, DateTime dataEmissaoBilhete)
    {
        Passageiro = passageiro;
        Voo = voo;
        Classe = classe;
        Poltrona = poltrona;
        DataEmissãoBilhete = dataEmissaoBilhete;
    }

    public override string ToString() => $"Id: {Id} | Passageiro: {Passageiro} | Voo: {Voo.CodigoVoo}|| {Voo.CompanhiaAerea} || {Voo.AeroportoOrigem} para: {Voo.AeroportoDestino} | Classe: {Classe} | Poltrona: {Poltrona} | Data Bilhete: {DataEmissãoBilhete}";

}
