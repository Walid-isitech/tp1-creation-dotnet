using Stripo.Api;

namespace AutoNova.Structure.Paiement;

// Partie A.2 : l'adaptateur traduit IServicePaiement (la cible) vers StripoGateway (l'adapté)
public class AdaptateurStripo(StripoGateway stripo) : IServicePaiement
{
    private const string StatutSucces = "succeeded";

    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        // Conversion decimal -> double faite ici, au dernier moment, à la frontière avec Stripo
        var requete = new ChargeRequest((double)montantEuros, moyen, "Commande AutoNova");
        var reponse = stripo.CreateCharge(requete);

        return reponse.Status == StatutSucces
            ? new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté")
            : new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé ({reponse.FailureCode})");
    }
}
