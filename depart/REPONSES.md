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
| Builder | |
| ConcreteBuilder | |
| Director | |
| Product | |

5.

6.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

7.

8.

## Bonus · Abstract Factory

9.
