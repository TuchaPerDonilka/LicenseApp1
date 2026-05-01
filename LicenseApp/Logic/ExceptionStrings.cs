namespace LicenseApp.Logic
{
    public static class ExceptionStrings
    {
        public const string EmptyLicense = "Название лицензии не может быть пустым.";
        public const string NonCommercial = "Лицензия '{0}' запрещает коммерческое использование.";
        public const string NoDerivatives = "Лицензия '{0}' запрещает модификацию.";
        public const string Copyleft = "Лицензия '{0}' требует раскрытия исходного кода.";
        public const string UnknownLicense = "Лицензия '{0}' не найдена в базе.";
    }
}