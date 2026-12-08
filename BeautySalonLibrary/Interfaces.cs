namespace BeautySalonLibrary
{
    public interface IHaircut
    {
        string GetDescription();
        decimal GetPrice();
    }

    public interface IManicure
    {
        string GetDescription();
        decimal GetPrice();
    }

    public interface IMassage
    {
        string GetDescription();
        decimal GetPrice();
    }

    public interface IBeautySalonFactory
    {
        string SalonType { get; }
        IHaircut CreateHaircut();
        IManicure CreateManicure();
        IMassage CreateMassage();
    }
}