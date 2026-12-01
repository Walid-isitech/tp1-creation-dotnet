# TP 1 · Réponses

Binôme :

## Partie A · Factory Method

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Conseiller {
    <<abstract>>
    +Proposer(client, montantTtc) Proposition
    #CreerFinancement()* IFinancement
  }
  class IFinancement {
    <<interface>>
    +Nom
    +DureeMois
    +Mensualite(montantTtc)
    +CoutTotal(montantTtc)
  }
  Conseiller <|-- ConseillerParticulier
  Conseiller <|-- ConseillerSociete
  Conseiller <|-- ConseillerLoa
  IFinancement <|.. PaiementComptant
  IFinancement <|.. CreditClassique
  IFinancement <|.. LocationAvecOptionAchat
  Conseiller ..> IFinancement : utilise
  ConseillerParticulier ..> PaiementComptant : crée
  ConseillerSociete ..> CreditClassique : crée
  ConseillerLoa ..> LocationAvecOptionAchat : crée
```

| Participant | Classe(s) |
|---|---|
| Creator | `Conseiller` |
| ConcreteCreator | `ConseillerParticulier`, `ConseillerSociete`, `ConseillerLoa` |
| Product | `IFinancement` |
| ConcreteProduct | `PaiementComptant`, `CreditClassique`, `LocationAvecOptionAchat` |

2. On a seulement ajouté du code : la classe `LocationAvecOptionAchat` dans `Financements.cs` et la classe `ConseillerLoa` dans `Conseillers.cs`. On n'a pas touché à `Conseiller` ni à `Proposer`, ni aux autres conseillers. C'est le principe ouvert / fermé (le O de SOLID) : ouvert à l'extension, fermé à la modification.

3. La méthode de fabrique sert seulement à `Proposer`, c'est un détail interne. Elle doit être visible par les sous-classes (pour qu'elles la redéfinissent), mais pas par le client. Si elle était `public`, le client pourrait créer le financement lui-même et ne plus passer par `Proposer`.

## Partie B · Builder

4.

| Participant | Classe(s) |
|---|---|
| Builder | `IConfigurateur<TResultat>` |
| ConcreteBuilder | `ConfigurationBuilder`, `FicheTexteBuilder` |
| Director | `Packs` |
| Product | `Configuration` (et la fiche `string` pour `FicheTexteBuilder`) |

5. Rien. `Packs` ne connaît que l'interface `IConfigurateur<TResultat>`, il appelle les étapes dans l'ordre sans savoir ce que le builder produit. Pour avoir une fiche texte, on lui passe juste un autre builder (`FicheTexteBuilder`). Le directeur connaît l'ordre des étapes, le builder connaît le format.

6. C'est `ConfigurationBuilder` qui le refuse, dans `Resultat()`, parce que l'attelage est réservé aux automobiles et que le Zip est un scooter. Ce n'est pas au directeur de le faire : son rôle est seulement d'enchaîner les étapes. La règle de validation fait partie de la construction de la `Configuration`. D'ailleurs `FicheTexteBuilder`, avec le même directeur, ne vérifie rien : chaque builder décide de ses règles.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

Avec `??=`, le test des 8 threads a obtenu **8 instances différentes** (le constructeur a été appelé 8 fois au lieu d'une). `_instance ??= new ...` fait deux choses : il regarde si `_instance` est null, puis il crée l'objet. Ce n'est pas atomique. Les 8 threads démarrent en même temps, ils voient tous `_instance` à null, et ils font tous `new`. Le `Thread.Sleep(50)` du constructeur rallonge le moment où `_instance` est encore null, donc le problème se voit à chaque fois.

Correction : `Lazy<T>` est thread-safe par défaut, le constructeur n'est appelé qu'une fois. On met aussi `sealed` pour empêcher l'héritage, et le constructeur en `private` pour que personne ne fasse `new`.

7. Le builder garde un état (modèle, couleur, liste d'options). En singleton, tout le monde partagerait le même builder : deux clients qui configurent en même temps mélangeraient leurs options, et une option ajoutée par l'un se retrouverait chez l'autre. Le directeur `Packs`, lui, n'a aucun champ : il reçoit le builder en paramètre. On peut donc le partager sans risque.

8. Non. Si `ConfigurationBuilder` lisait `ParametresVenteGlobaux.Instance.TauxTva`, la TVA serait toujours 20 % et on ne pourrait pas la remplacer par une fausse TVA à 10 % dans le test. La dépendance serait cachée (on ne la voit pas dans le constructeur). Avec l'injection, le builder reçoit un `IParametresVente` et on peut lui passer ce qu'on veut. Dans une application ASP.NET Core, on choisirait la deuxième version : l'injection avec `AddSingleton<IParametresVente, ParametresVente>()`. On a quand même une seule instance, mais c'est le conteneur qui la gère.

## Bonus · Abstract Factory

9.
