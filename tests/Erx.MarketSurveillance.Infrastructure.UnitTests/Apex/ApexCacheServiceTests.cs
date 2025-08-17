using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac.Extras.Moq;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Infrastructure.Apex;
using FluentAssertions;
using Moq;
using NUnit.Framework;

namespace Erx.MarketSurveillance.Infrastructure.UnitTests.Apex
{
    internal class ApexCacheServiceTests
    {
        private AutoMock _mock;
        private ApexCacheService _sut;
        private Mock<ICache> _cacheMock;
        private Mock<IApexService> _apexServiceMock;

        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<ApexCacheService>();
            _cacheMock = _mock.Mock<ICache>();
            _apexServiceMock = _mock.Mock<IApexService>();
        }

        [TearDown]
        public void TearDown()
        {
            _mock.Dispose();
        }

        [Test]
        public async Task GetInstrumentsAsync_Cache_Exists()
        {
            // Arrange
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetInstrumentsAsync)}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key)).ReturnsAsync(true);
            var expectedResults = new List<Instrument>
            {
                new() { InstrumentId = 1 },
                new() { InstrumentId = 2 },
            };
            _cacheMock.Setup(e => e.GetRecordAsync<List<Instrument>>(key)).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetInstrumentsAsync();

            // Assert
            actual.Should().NotBeNullOrEmpty();
            _apexServiceMock.Verify(e => e.GetInstrumentsAsync(), Times.Never);
            _cacheMock.Verify(e => e.SetRecordAsync(It.IsAny<string>(), It.IsAny<List<Instrument>>(), It.IsAny<TimeSpan>()), Times.Never);
            for (var i = 0; i < actual.Count; i++)
            {
                expectedResults[i].InstrumentId.Should().Be(actual[i].InstrumentId);
            }
        }

        [Test]
        public async Task GetInstrumentsAsync_Cache_Doesnt_Exist()
        {
            // Arrange
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetInstrumentsAsync)}";
            var expectedResults = new List<Instrument>
            {
                new() { InstrumentId = 1 },
                new() { InstrumentId = 2 },
            };
            _cacheMock.Setup(e => e.KeyExistsAsync(key)).ReturnsAsync(false);
            _cacheMock.Setup(e => e.SetRecordAsync<List<Instrument>>(It.IsAny<string>(), It.IsAny<List<Instrument>>(), It.IsAny<TimeSpan>())).Returns(Task.CompletedTask);
            _apexServiceMock.Setup(e => e.GetInstrumentsAsync()).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetInstrumentsAsync();

            // Assert
            actual.Should().NotBeNullOrEmpty();
            _cacheMock.Verify(e => e.GetRecordAsync<List<Instrument>>(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(e => e.SetRecordAsync(It.IsAny<string>(), It.IsAny<List<Instrument>>(), It.IsAny<TimeSpan>()), Times.Once);
            _apexServiceMock.Verify(e => e.GetInstrumentsAsync(), Times.Once);
            for (var i = 0; i < actual.Count; i++)
            {
                expectedResults[i].InstrumentId.Should().Be(actual[i].InstrumentId);
            }
        }

        [Test]
        public async Task GetLevel1Async_Cache_Exists()
        {
            // Arrange
            var instrumentId = 1;
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetLevel1Async)}.{instrumentId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key)).ReturnsAsync(true);
            var expectedResult = new GetLevel1()
            {
                OMSId = 1,
                InstrumentId = instrumentId
            };
            _cacheMock.Setup(e => e.GetRecordAsync<GetLevel1>(key)).ReturnsAsync(expectedResult);

            // Act
            var actual = await _sut.GetLevel1Async(instrumentId);

            // Assert
            actual.Should().NotBeNull();
            actual.OMSId.Should().Be(expectedResult.OMSId);
            actual.InstrumentId.Should().Be(expectedResult.InstrumentId);
            _cacheMock.Verify(e => e.GetRecordAsync<GetLevel1>(It.IsAny<string>()), Times.Once);
            _apexServiceMock.Verify(e => e.GetLevel1Async(It.IsAny<int>()), Times.Never);
            _cacheMock.Verify(e => e.SetRecordAsync(It.IsAny<string>(), It.IsAny<GetLevel1>(), It.IsAny<TimeSpan>()), Times.Never);            
        }

        [Test]
        public async Task GetLevel1Async_Cache_Doesnt_Exist()
        {
            // Arrange
            var instrumentId = 1;
            var expectedResult = new GetLevel1()
            {
                OMSId = 1,
                InstrumentId = instrumentId
            };
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetLevel1Async)}.{instrumentId}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key)).ReturnsAsync(false);
            _cacheMock.Setup(e => e.SetRecordAsync<GetLevel1>(It.IsAny<string>(), It.IsAny<GetLevel1>(), It.IsAny<TimeSpan>())).Returns(Task.CompletedTask);
            _apexServiceMock.Setup(e => e.GetLevel1Async(instrumentId)).ReturnsAsync(expectedResult);
      
            // Act
            var actual = await _sut.GetLevel1Async(instrumentId);

            // Assert
            actual.Should().NotBeNull();
            actual.OMSId.Should().Be(expectedResult.OMSId);
            actual.InstrumentId.Should().Be(expectedResult.InstrumentId);
            _cacheMock.Verify(e => e.GetRecordAsync<GetLevel1>(It.IsAny<string>()), Times.Never);
            _apexServiceMock.Verify(e => e.GetLevel1Async(It.IsAny<int>()), Times.Once);
            _cacheMock.Verify(e => e.SetRecordAsync(It.IsAny<string>(), It.IsAny<GetLevel1>(), It.IsAny<TimeSpan>()), Times.Once);
        }

        [Test]
        public async Task GetAccountPositionsAsync_Cache_Exists()
        {
            // Arrange
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetAccountPositionsAsync)}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key)).ReturnsAsync(true);
            var expectedResults = new List<Position>
            {
                new() { AccountId = 1, AccountName = "Admin1" },
                new() { AccountId = 2, AccountName = "Admin2" },
            };
            _cacheMock.Setup(e => e.GetRecordAsync<List<Position>>(key)).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetAccountPositionsAsync();

            // Assert
            actual.Should().NotBeNullOrEmpty();
            _apexServiceMock.Verify(e => e.GetAccountPositionsAsync(), Times.Never);
            _cacheMock.Verify(e => e.GetRecordAsync<List<Position>>(It.IsAny<string>()), Times.Once);
            _cacheMock.Verify(e => e.SetRecordAsync(It.IsAny<string>(), It.IsAny<List<Position>>(), It.IsAny<TimeSpan>()), Times.Never);
            for (var i = 0; i < actual.Count; i++)
            {
                expectedResults[i].AccountId.Should().Be(actual[i].AccountId);
                expectedResults[i].AccountName.Should().Be(actual[i].AccountName);
            }
        }


        [Test]
        public async Task GetAccountPositionsAsync_Cache_Doesnt_Exist()
        {
            // Arrange
            var key = $"{nameof(ApexCacheService)}.{nameof(ApexCacheService.GetAccountPositionsAsync)}";
            _cacheMock.Setup(e => e.KeyExistsAsync(key)).ReturnsAsync(false);
            var expectedResults = new List<Position>
            {
                new() { AccountId = 1, AccountName = "Admin1" },
                new() { AccountId = 2, AccountName = "Admin2" },
            };
            _apexServiceMock.Setup(e => e.GetAccountPositionsAsync()).ReturnsAsync(expectedResults);
            _cacheMock.Setup(e => e.SetRecordAsync<List<Position>>(It.IsAny<string>(), It.IsAny<List<Position>>(), It.IsAny<TimeSpan>())).Returns(Task.CompletedTask);

            // Act
            var actual = await _sut.GetAccountPositionsAsync();

            // Assert
            actual.Should().NotBeNullOrEmpty();
            _apexServiceMock.Verify(e => e.GetAccountPositionsAsync(), Times.Once);
            _cacheMock.Verify(e => e.GetRecordAsync<List<Position>>(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(e => e.SetRecordAsync(It.IsAny<string>(), It.IsAny<List<Position>>(), It.IsAny<TimeSpan>()), Times.Once);
            for (var i = 0; i < actual.Count; i++)
            {
                expectedResults[i].AccountId.Should().Be(actual[i].AccountId);
                expectedResults[i].AccountName.Should().Be(actual[i].AccountName);
            }
        }

        [Test]
        public async Task GetAccountNamesDictionaryAsync()
        {
            // Arrange
            _mock = AutoMock.GetStrict();
            var accounts = new int[2] { 1, 2 };
            var expectedResults = new Dictionary<int, string>
            {
                { 1, "Admin1" },
                { 2, "Admin2" }
            };
            _apexServiceMock.Setup(e => e.GetAccountNamesDictionaryAsync(accounts)).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetAccountNamesDictionaryAsync(accounts);

            // Assert
            _apexServiceMock.Verify(e => e.GetAccountNamesDictionaryAsync(It.IsAny<int[]>()), Times.Once);
        }

        [Test]
        public async Task GetTradeVolumeByUtcDateAsync()
        {
            // Arrange
            _mock = AutoMock.GetStrict();
            var fromDateUtc = DateTime.UtcNow.AddDays(-1);
            var toDateUtc = DateTime.UtcNow;
            var expectedResults = new List<TradeVolume>();
            _apexServiceMock.Setup(e => e.GetTradeVolumeByUtcDateAsync(fromDateUtc, toDateUtc)).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetTradeVolumeByUtcDateAsync(fromDateUtc, toDateUtc);

            // Assert 
            _apexServiceMock.Verify(e => e.GetTradeVolumeByUtcDateAsync(It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Once);
        }
    }
}
