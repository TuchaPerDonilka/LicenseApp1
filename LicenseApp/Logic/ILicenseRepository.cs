using System.Collections.Generic;

namespace LicenseApp.Logic
{
    /// <summary>
    /// Интерфейс для загрузки данных о лицензиях.
    /// В реальном проекте — загружает с FTP.
    /// В тестах — заменяется двойником.
    /// </summary>
    public interface ILicenseRepository
    {
        Dictionary<string, (bool allowsCommercial, bool allowsModify, bool requiresOpenSource)> LoadLicenses();
    }
}