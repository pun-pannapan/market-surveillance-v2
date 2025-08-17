using Autofac.Extras.Moq;
using Dapper;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Erx.MarketSurveillance.Infrastructure.Apex;
using FluentAssertions;
using Moq;
using Moq.Dapper;
using Moq.Protected;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Infrastructure.UnitTests.Apex
{
    internal class ApexServiceTests
    {
        private AutoMock _mock;
        private ApexService _sut;
        private Mock<IJsonSerializer> _jsonSerializer;
        private Mock<IHttpClientFactory> _httpClientFactory;
        private Mock<IDbConnection> _dbConnection;
        private Mock<HttpMessageHandler> _handler;
        [SetUp]
        public void Setup()
        {
            _mock = AutoMock.GetLoose();
            _sut = _mock.Create<ApexService>();
            _jsonSerializer = _mock.Mock<IJsonSerializer>();
            _httpClientFactory = _mock.Mock<IHttpClientFactory>();

            _handler = new Mock<HttpMessageHandler>();
            _httpClientFactory.Setup(_ => _.CreateClient(It.IsAny<string>()))
                .Returns(new HttpClient(_handler.Object)
                {
                    BaseAddress = new Uri("http://localhost://2020")
                });

            _dbConnection = _mock.Mock<IDbConnection>();
            _dbConnection.Setup(e => e.Close());
            _dbConnection.Setup(e => e.Dispose());      
        }


        [TearDown]
        public void TearDown()
        {
            _mock.Dispose();
        }

        [Test]
        public async Task GetInstrumentsAsync()
        {
            // Arrange
            var instruments = new List<Instrument>
            {
                new(){ OMSId = 1, InstrumentId = 1}
            };
            var jsonInstruments = Serialize(instruments);
            _handler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(jsonInstruments)
                });
            _jsonSerializer.Setup(e => e.Serialize(It.IsAny<object>())).Returns("{ 'OMSId': 1 }");
            _jsonSerializer.Setup(e => e.Deserialize<List<Instrument>>(jsonInstruments)).Returns(instruments);
  
            // Act
            var actual = await _sut.GetInstrumentsAsync();

            // Assert
            actual.Should().NotBeNull();
            actual.Should().HaveCount(1);
        }


        [Test]
        public async Task GetInstrumentsAsync_Endpoint_Not_Found()
        {
            // Arrange
            var instruments = new List<Instrument>
            {
                new(){ OMSId = 1, InstrumentId = 1}
            };
            var jsonInstruments = Serialize(instruments);
            _handler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("endpoint not found")
                });
            _jsonSerializer.Setup(e => e.Serialize(It.IsAny<object>())).Returns("{ 'OMSId': 1 }");

            // Act
            var actual = await _sut.GetInstrumentsAsync();

            // Assert
            actual.Should().BeEquivalentTo(default);

        }

        [Test]
        public async Task GetLevel1Async()
        {
            // Arrange
            var instrumentId = 1;
            var getLevel1 = new GetLevel1()
            {
                OMSId = 1,
                InstrumentId = instrumentId
            };
            var jsonGetLevel1 = Serialize(getLevel1);
            _handler.Protected()
             .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
             .ReturnsAsync(new HttpResponseMessage
             {
                 StatusCode = HttpStatusCode.OK,
                 Content = new StringContent(jsonGetLevel1)
             });
            _jsonSerializer.Setup(e => e.Serialize(It.IsAny<object>())).Returns(jsonGetLevel1);
            _jsonSerializer.Setup(e => e.Deserialize<GetLevel1>(jsonGetLevel1)).Returns(getLevel1);

            // Act
            var actual = _sut.GetLevel1Async(instrumentId);

            // Assert
            actual.Should().NotBeNull();
        }


        [Test]
        public async Task GetTradeVolumeByUtcDateAsync()
        {
            // Arrange
            var fromDateUtc = DateTime.UtcNow.AddDays(-1);
            var toDateUtc = DateTime.UtcNow;
            var expectedResults = new List<TempTradeVolume>()
            {
                new() { instrument_id = 1, total = 1000m, p1id = 1, p2id = 1 },
                new() { instrument_id = 2, total = 2000m, p1id = 2, p2id = 1 }
            };
            var query =
                    @"SELECT 
                     t.instrument_id
	                ,i.venue_symbol
                    ,p1.product_id p1id
                    ,p1.symbol p1symbol
                    ,p2.product_id p2id
                    ,p2.symbol p2symbol
                    ,t.side
                    ,sum(t.quantity) total
                FROM apex.oms_trades t
                inner join apex.instruments i on t.instrument_id = i.instrument_id
                inner join apex.products p1 on i.product_1_id = p1.product_id
                inner join apex.products p2 on i.product_2_id = p2.product_id
                where t.time_stamp between @from and @to
                group by 
	                t.instrument_id
	                ,i.venue_symbol
                    ,p1.product_id
                    ,p1.symbol
                    ,p2.product_id
                    ,p2.symbol
                    ,t.side";
            _dbConnection.SetupDapperAsync(e => e.QueryAsync<TempTradeVolume>(query,
                 It.IsAny<object>(),
                 It.IsAny<IDbTransaction>(),
                 It.IsAny<int?>(),
                 It.IsAny<CommandType?>())).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetTradeVolumeByUtcDateAsync(fromDateUtc, toDateUtc);

            // Assert
            actual.Should().NotBeNull();
            actual.Should().HaveCount(expectedResults.ToList().Count);
            for(int i = 0; i < actual.Count; i++)
            {
                actual[i].InstrumentId.Should().Be((int)expectedResults.ToList()[i].instrument_id);
                actual[i].Total.Should().Be((decimal)expectedResults.ToList()[i].total);
            }
        }

        [Test]
        public async Task GetAccountNamesDictionaryAsync()
        {
            // Arrange
            var accountIds = new int[2] { 1, 2 };
            var expectedResults = new List<TempAccount>()
            {
                new() {account_id = 1, account_name = "Account1"},
                new() { account_id = 2, account_name = "Account2"}
            };
            var query = "SELECT  account_id, account_name FROM apex.accounts WHERE account_id IN @ids;";
            _dbConnection.SetupDapperAsync(e => e.QueryAsync<TempAccount>(query,
              It.IsAny<object>(),
              It.IsAny<IDbTransaction>(),
              It.IsAny<int?>(),
              It.IsAny<CommandType?>())).ReturnsAsync(expectedResults);

            // Act
            var actual = await _sut.GetAccountNamesDictionaryAsync(accountIds);

            // Assert
            actual.Should().NotBeNull();
            actual.Should().HaveCount(expectedResults.Count);
            for(int i = 0; i < expectedResults.Count; i++)
            {
                actual.TryGetValue((int)expectedResults[i].account_id, out string value);
                value.Should().Be((string)expectedResults[i].account_name);
            }
        }


        private string Serialize(object obj)
        {
            return System.Text.Json.JsonSerializer.Serialize(obj);
        }
    }

    #region Temp model

    public class TempTradeVolume
    {
        public int instrument_id { get; set; }
        public decimal total { get; set; }
        public Side side { get; set; } = new Side();
        public int p1id { get; set; }
        public int p2id { get; set; }
    }

    public class TempAccount
    {
        public int account_id { get; set; }
        public string account_name { get; set; }
    }

    #endregion
}
