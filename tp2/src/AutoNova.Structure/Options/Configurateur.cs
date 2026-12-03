namespace AutoNova.Structure.Options;

// Partie B.4 : appliquer les options choisies sur le site, à partir de leurs codes
public static class Configurateur
{
    // Un code -> une fonction qui enveloppe le véhicule. Ajouter une option = ajouter une ligne.
    private static readonly Dictionary<string, Func<IVehicule, IVehicule>> Options = new()
    {
        ["GPS"] = v => new Gps(v),
        ["TOIT"] = v => new ToitOuvrant(v),
        ["ATT"] = v => new Attelage(v),
        ["GAR5"] = v => new ExtensionGarantie(v),
    };

    public static IVehicule Appliquer(IVehicule vehicule, IEnumerable<string> codes) =>
        codes.Aggregate(vehicule, (courant, code) => Decorateur(code)(courant));

    private static Func<IVehicule, IVehicule> Decorateur(string code) =>
        Options.TryGetValue(code, out var decorer)
            ? decorer
            : throw new ArgumentException($"Code d'option inconnu : {code}", nameof(code));
}
