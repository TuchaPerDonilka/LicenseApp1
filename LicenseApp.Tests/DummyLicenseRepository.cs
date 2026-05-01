using System.Collections.Generic;
using LicenseApp.Logic;

namespace LicenseApp.Tests
{
    /// <summary>
    /// Тестовый двойник (Dummy) — всегда возвращает один и тот же набор лицензий.
    /// Заменяет реальный FTP-репозиторий в тестах.
    /// </summary>
    public class DummyLicenseRepository : ILicenseRepository
    {
        public Dictionary<string, (bool allowsCommercial, bool allowsModify, bool requiresOpenSource)> LoadLicenses()
        {
            return new Dictionary<string, (bool, bool, bool)>
            {
                { "MIT", (true, true, false) },
                { "GPL-3.0", (true, true, true) },
                { "CC BY-NC", (false, true, false) },
                { "CC BY-ND", (true, false, false) }
            };
        }
    }
}