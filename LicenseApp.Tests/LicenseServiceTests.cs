using LicenseApp.Logic;

namespace LicenseApp.Tests
{
    [TestFixture]
    public class LicenseServiceTests
    {
        private LicenseService _service;

        [SetUp]
        public void Setup()
        {
            _service = new LicenseService(new DummyLicenseRepository());
        }

        /// <summary>
        /// Т001: Основной поток — лицензия MIT, все условия соблюдены.
        /// Ожидается true без исключений.
        /// </summary>
        [Test]
        public void T001_CheckLicense_BaseFlow_Compatible()
        {
            string license = "MIT";
            bool isCommercial = true;
            bool allowModify = true;
            bool isOpenSource = false;

            bool expectedResult = true;
            bool actualResult = false;

            Assert.DoesNotThrow(() =>
            {
                actualResult = _service.CheckCompatibility(license, isCommercial, allowModify, isOpenSource);
            });

            Assert.That(actualResult, Is.EqualTo(expectedResult));
        }

        /// <summary>
        /// Т002: Пустая строка вместо названия лицензии.
        /// Ожидается исключение.
        /// </summary>
        [Test]
        public void T002_CheckLicense_EmptyLicenseName()
        {
            string license = "";

            var exception = Assert.Throws<Exception>(() =>
            {
                _service.CheckCompatibility(license, true, true, false);
            });

            Assert.That(exception.Message, Is.EqualTo(ExceptionStrings.EmptyLicense));
        }

        /// <summary>
        /// Т003: Лицензия CC BY-NC запрещает коммерческое использование.
        /// </summary>
        [Test]
        public void T003_CheckLicense_NonCommercialConflict()
        {
            string license = "CC BY-NC";
            bool isCommercial = true;

            var exception = Assert.Throws<Exception>(() =>
            {
                _service.CheckCompatibility(license, isCommercial, true, false);
            });

            Assert.That(exception.Message, Does.Contain("запрещает коммерческое использование"));
        }

        /// <summary>
        /// Т004: Лицензия CC BY-ND запрещает модификацию.
        /// </summary>
        [Test]
        public void T004_CheckLicense_NoDerivativesConflict()
        {
            string license = "CC BY-ND";
            bool allowModify = true;

            var exception = Assert.Throws<Exception>(() =>
            {
                _service.CheckCompatibility(license, false, allowModify, false);
            });

            Assert.That(exception.Message, Does.Contain("запрещает модификацию"));
        }

        /// <summary>
        /// Т005: GPL требует открытия исходного кода.
        /// </summary>
        [Test]
        public void T005_CheckLicense_CopyleftConflict()
        {
            string license = "GPL-3.0";
            bool isOpenSource = false;

            var exception = Assert.Throws<Exception>(() =>
            {
                _service.CheckCompatibility(license, true, true, isOpenSource);
            });

            Assert.That(exception.Message, Does.Contain("требует раскрытия исходного кода"));
        }
        [TestCase("MIT", false, false, false, true)]    // MIT, всё без ограничений — PASS
        [TestCase("MIT", true, true, true, true)]       // MIT, всё можно — PASS
        [TestCase("CC BY-NC", false, false, false, true)] // NC-лицензия, но проект некоммерческий — PASS
        [TestCase("MIT", true, true, false, true)]      // MIT, закрытый код (MIT это разрешает) — PASS
        public void T006_CheckLicense_MultipleCases(string name, bool comm, bool mod, bool open, bool expected)
        {
            bool actualResult = false;

            Assert.DoesNotThrow(() =>
            {
                actualResult = _service.CheckCompatibility(name, comm, mod, open);
            });

            Assert.That(actualResult, Is.EqualTo(expected));
        }
    }
}