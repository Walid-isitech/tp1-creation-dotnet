namespace AutoNova.Structure.Options;

// Partie B.1 : le décorateur abstrait. Il EST un IVehicule et il CONTIENT un IVehicule.
public abstract class Option(IVehicule vehicule) : IVehicule
{
    /// <summary>Le véhicule enveloppé, avec ou sans options.</summary>
    protected IVehicule Vehicule { get; } = vehicule;

    // Par défaut, le décorateur délègue tout au véhicule enveloppé
    public virtual string Description => Vehicule.Description;
    public virtual decimal PrixHt => Vehicule.PrixHt;
}

// Partie B.2 : les décorateurs concrets
public class Gps(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + GPS";
    public override decimal PrixHt => Vehicule.PrixHt + 450m;
}

public class ToitOuvrant(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + toit ouvrant";
    public override decimal PrixHt => Vehicule.PrixHt + 900m;
}

public class Attelage(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + attelage";
    public override decimal PrixHt => Vehicule.PrixHt + 650m;
}

// Partie B.3 : 105 % du prix de ce qu'elle enveloppe, arrondi au centime
public class ExtensionGarantie(IVehicule vehicule) : Option(vehicule)
{
    public override string Description => $"{Vehicule.Description} + garantie 5 ans";
    public override decimal PrixHt => Math.Round(Vehicule.PrixHt * 1.05m, 2, MidpointRounding.AwayFromZero);
}
