using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1 : l'adaptateur traduit IServicePaiement (la cible) vers PayFluxClient (l'adapté)
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
{
    private const int CodeAccepte = 0;
    private const int CodePlafondDepasse = 51;

    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        // Unités : euros (decimal) -> centimes (long), arrondi au centime
        var centimes = (long)Math.Round(montantEuros * 100m, MidpointRounding.AwayFromZero);

        int code;
        try
        {
            code = payFlux.Debit(moyen, centimes, "EUR");
        }
        catch (PayFluxException)
        {
            // Gestion des erreurs : l'exception propre à PayFlux ne doit pas fuiter vers la Caisse
            return new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible");
        }

        // Forme de la réponse : code entier -> ResultatPaiement
        return code switch
        {
            CodeAccepte => new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté"),
            CodePlafondDepasse => new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé"),
            _ => new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})"),
        };
    }
}
