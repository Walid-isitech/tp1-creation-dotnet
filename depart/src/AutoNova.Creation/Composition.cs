using AutoNova.Creation.Configurateur;
using AutoNova.Creation.Financement;
using AutoNova.Creation.Parametres;
using Microsoft.Extensions.DependencyInjection;

namespace AutoNova.Creation;

/// <summary>Le seul endroit où l'on choisit les classes concrètes et leur durée de vie.</summary>
public static class Composition
{
    // Partie C.2
    public static IServiceCollection AjouterAutoNova(this IServiceCollection services)
    {
        // une seule instance pour toute l'application
        services.AddSingleton<IParametresVente, ParametresVente>();

        // un builder a un état (modèle, couleur, options) : un nouveau à chaque demande
        services.AddTransient<ConfigurationBuilder>();

        // le directeur n'a aucun état : on peut le partager
        services.AddSingleton<Packs>();

        services.AddTransient<ConseillerSociete>();

        return services;
    }
}
