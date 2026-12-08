namespace BeautySalonLibrary
{
    //Стрижки
    public class EconomyHaircut : IHaircut
    {
        public string GetDescription() => "Звичайна стрижка машинкою або підрівнювання кінчиків";
        public decimal GetPrice() => 200m;
    }

    public class StandardHaircut : IHaircut
    {
        public string GetDescription() => "Модельна стрижка з миттям голови та укладкою";
        public decimal GetPrice() => 550m;
    }

    public class VipHaircut : IHaircut
    {
        public string GetDescription() => "Авторська стрижка від топ-майстра + професійний догляд";
        public decimal GetPrice() => 1400m;
    }

    //Манікюр
    public class EconomyManicure : IManicure
    {
        public string GetDescription() => "Класичний обрізний манікюр без покриття";
        public decimal GetPrice() => 250m;
    }

    public class StandardManicure : IManicure
    {
        public string GetDescription() => "Апаратний манікюр з покриттям гель-лаком";
        public decimal GetPrice() => 650m;
    }

    public class VipManicure : IManicure
    {
        public string GetDescription() => "Комплексний SPA-манікюр, укріплення та авторський дизайн";
        public decimal GetPrice() => 1300m;
    }

    //Масаж
    public class EconomyMassage : IMassage
    {
        public string GetDescription() => "Експрес-масаж шийно-комірцевої зони (15 хв)";
        public decimal GetPrice() => 200m;
    }

    public class StandardMassage : IMassage
    {
        public string GetDescription() => "Класичний оздоровчий масаж спини (45 хв)";
        public decimal GetPrice() => 700m;
    }

    public class VipMassage : IMassage
    {
        public string GetDescription() => "Релакс-масаж всього тіла з аромаоліями та гарячим камінням (90 хв)";
        public decimal GetPrice() => 1800m;
    }
}