namespace BeautySalonLibrary
{
    public class EconomySalonFactory : IBeautySalonFactory
    {
        public string SalonType => "Перукарня «Економ»";

        public IHaircut CreateHaircut() => new EconomyHaircut();
        public IManicure CreateManicure() => new EconomyManicure();
        public IMassage CreateMassage() => new EconomyMassage();
    }

    public class StandardSalonFactory : IBeautySalonFactory
    {
        public string SalonType => "Салон краси «Стандарт»";

        public IHaircut CreateHaircut() => new StandardHaircut();
        public IManicure CreateManicure() => new StandardManicure();
        public IMassage CreateMassage() => new StandardMassage();
    }

    public class VipSalonFactory : IBeautySalonFactory
    {
        public string SalonType => "Б'юті-студія «VIP Преміум»";

        public IHaircut CreateHaircut() => new VipHaircut();
        public IManicure CreateManicure() => new VipManicure();
        public IMassage CreateMassage() => new VipMassage();
    }
}