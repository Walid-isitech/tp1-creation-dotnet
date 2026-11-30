using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Configurateur;

/// <summary>Les étapes de configuration d'un véhicule (le Builder). TResultat : ce que produit le builder.</summary>
public interface IConfigurateur<out TResultat>
{
    void PourModele(Modele modele);
    void EnCouleur(string couleur);
    void AvecOption(Option option);
    TResultat Resultat();
}

public sealed record Configuration(Modele Modele, string Couleur, IReadOnlyList<Option> Options,
    decimal PrixHt, decimal PrixTtc);

// Partie B.1 : le builder qui produit une Configuration validée et chiffrée
#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public class ConfigurationBuilder(IParametresVente parametres) : IConfigurateur<Configuration>
#pragma warning restore CS9113
{
    public void PourModele(Modele modele) => throw new NotImplementedException();
    public void EnCouleur(string couleur) => throw new NotImplementedException();
    public void AvecOption(Option option) => throw new NotImplementedException();
    public Configuration Resultat() => throw new NotImplementedException();
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    public void PourModele(Modele modele) => throw new NotImplementedException();
    public void EnCouleur(string couleur) => throw new NotImplementedException();
    public void AvecOption(Option option) => throw new NotImplementedException();
    public string Resultat() => throw new NotImplementedException();
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele) =>
        throw new NotImplementedException();

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele) =>
        throw new NotImplementedException();
}
