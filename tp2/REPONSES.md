# TP 2 · Réponses

Binôme : aucun (travail individuel)

## Partie A · Adapter

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Caisse
  class IServicePaiement {
    <<interface>>
    +Payer(moyen, montantEuros) ResultatPaiement
  }
  class AdaptateurPayFlux
  class AdaptateurStripo
  class PayFluxClient {
    +Debit(cardToken, amountCents, currency) int
  }
  class StripoGateway {
    +CreateCharge(ChargeRequest) ChargeResponse
  }
  Caisse --> IServicePaiement
  IServicePaiement <|.. AdaptateurPayFlux
  IServicePaiement <|.. AdaptateurStripo
  AdaptateurPayFlux --> PayFluxClient
  AdaptateurStripo --> StripoGateway
```

| Participant | Classe(s) |
|---|---|
| Target | `IServicePaiement` |
| Client | `Caisse` |
| Adaptee | `PayFluxClient`, `StripoGateway` |
| Adapter | `AdaptateurPayFlux`, `AdaptateurStripo` |

2. Sinon la Caisse devrait connaître `PayFluxException`, donc dépendre de PayFlux. L'adaptateur transforme la panne en résultat `Indisponible` et la Caisse reste indépendante du prestataire.

3. Un double ne représente pas exactement les montants décimaux, ce qui provoque des erreurs d'arrondi. On garde du decimal partout et on convertit seulement dans l'adaptateur Stripo, juste avant l'appel.

## Partie B · Decorator

4. Par héritage : 2⁴ = 16 combinaisons × 3 modèles = 48 classes. Avec le Decorator, on en a écrit 5 (`Option` + les 4 options).

5. La garantie fait +5 % sur ce qu'elle enveloppe. En dernier, elle s'applique aussi au GPS (26 617,50 €) ; en premier, non (26 595 €). Il faut la mettre en dernier, et le Configurateur doit l'imposer en appliquant toujours GAR5 à la fin.

6. On ajoute une classe `Jantes19` dans Options.cs et une ligne dans le dictionnaire du Configurateur.

## Partie C · Composite

7. Dans `Lot` : `PrixHt`, `NombreVehicules`, `Lignes` et `Contient` appellent la même méthode sur leurs enfants. Sans C.4, un lot qui se contient ferait une boucle infinie, donc une StackOverflowException.

8. Avantage : on ne peut pas appeler `Ajouter` sur un véhicule (c'est plus sûr). Inconvénient : le client doit avoir un `Lot`, et non un `IElementVendable`, pour ajouter des éléments.

9. Le Decorator : `VehiculeVendu` contient un `IVehicule` qui peut être décoré avec des options.

## Bonus · Proxy

10. On injecte une fausse horloge (`TimeProvider`) qu'on avance à la main dans le test. Avec `DateTime.Now`, il aurait fallu attendre vraiment une heure ou changer l'heure du PC.
