namespace AutoNova.Creation.Parametres;

// Partie C.1 : Singleton thread-safe avec Lazy<T>
// sealed : personne ne peut hériter de la classe
public sealed class ParametresVenteGlobaux : IParametresVente
{
    private static int _nombreInstancesCreees;

    // Version naïve (étape 1), pas thread-safe : 8 threads => 8 instances
    // private static ParametresVenteGlobaux? _instance;
    // public static ParametresVenteGlobaux Instance => _instance ??= new ParametresVenteGlobaux();

    // Lazy<T> est thread-safe par défaut : le constructeur n'est appelé qu'une seule fois
    private static readonly Lazy<ParametresVenteGlobaux> _instance =
        new(() => new ParametresVenteGlobaux());

    public static ParametresVenteGlobaux Instance => _instance.Value;

    /// <summary>Compteur de diagnostic, utilisé par les tests. Ne pas modifier.</summary>
    public static int NombreInstancesCreees => _nombreInstancesCreees;

    // privé : personne d'autre ne peut faire new
    private ParametresVenteGlobaux()
    {
        Thread.Sleep(50);   // simule le chargement des paramètres depuis la base de données
        Interlocked.Increment(ref _nombreInstancesCreees);
    }

    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}
