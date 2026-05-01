using System;
using System.Collections.Generic;

namespace LicenseApp.Logic
{
    public class LicenseService
    {
        private readonly ILicenseRepository _repository;
        private Dictionary<string, (bool allowsCommercial, bool allowsModify, bool requiresOpenSource)> _licenseDb;

        /// <summary>
        /// Конструктор принимает репозиторий лицензий.
        /// В реальном коде — FtpRepository, в тестах — Dummy.
        /// </summary>
        public LicenseService(ILicenseRepository repository)
        {
            _repository = repository;
            _licenseDb = _repository.LoadLicenses();
        }

        public bool CheckCompatibility(string licenseName, bool isCommercial, bool allowModify, bool isOpenSource)
        {
            if (string.IsNullOrEmpty(licenseName))
            {
                throw new Exception(ExceptionStrings.EmptyLicense);
            }

            if (!_licenseDb.ContainsKey(licenseName))
            {
                throw new Exception(string.Format(ExceptionStrings.UnknownLicense, licenseName));
            }

            var licenseInfo = _licenseDb[licenseName];

            if (!licenseInfo.allowsCommercial && isCommercial)
            {
                throw new Exception(string.Format(ExceptionStrings.NonCommercial, licenseName));
            }

            if (!licenseInfo.allowsModify && allowModify)
            {
                throw new Exception(string.Format(ExceptionStrings.NoDerivatives, licenseName));
            }

            if (licenseInfo.requiresOpenSource && !isOpenSource)
            {
                throw new Exception(string.Format(ExceptionStrings.Copyleft, licenseName));
            }

            return true;
        }
    }
}