namespace AutoNova.Creation.Parametres;

// Partie C.1 : version NAÏVE (étape 1) — pas thread-safe
public class ParametresVenteGlobaux : IParametresVente
{
    private static int _nombreInstancesCreees;

    private static ParametresVenteGlobaux? _instance;

    // Si l'instance n'existe pas encore, on la crée
    public static ParametresVenteGlobaux Instance => _instance ??= new ParametresVenteGlobaux();

    /// <summary>Compteur de diagnostic, utilisé par les tests. Ne pas modifier.</summary>
    public static int NombreInstancesCreees => _nombreInstancesCreees;

    private ParametresVenteGlobaux()
    {
        Thread.Sleep(50);   // simule le chargement des paramètres depuis la base de données
        Interlocked.Increment(ref _nombreInstancesCreees);
    }

    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}
