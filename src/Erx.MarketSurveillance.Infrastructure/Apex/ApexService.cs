using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.ApexDataFeed;
using Serilog;

namespace Erx.MarketSurveillance.Infrastructure.Apex
{
    internal class ApexService : IApexService, IDisposable
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger _logger;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IDbConnection _connection;
        private static readonly SemaphoreSlim SemaphoreSlim = new(1);

        public ApexService(
            IHttpClientFactory httpClientFactory,
            ILogger logger,
            IJsonSerializer jsonSerializer,
            IDbConnection connection)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _jsonSerializer = jsonSerializer;
            _connection = connection;
        }

        public async Task<List<Instrument>> GetInstrumentsAsync()
        {
            var instruments = await ApexRequestAsync<List<Instrument>>("GetInstruments", new
            {
                OMSId = 1
            });
            return instruments;
        }

        public async Task<GetLevel1> GetLevel1Async(int instrumentId)
        {
            var value = await ApexRequestAsync<GetLevel1>("GetLevel1", new
            {
                OMSId = 1,
                InstrumentId = instrumentId
            });
            return value;
        }

        public async Task<List<NegativeBalance>> GetNegativeBalancesAsync()
        {
            var balances = await ApexRequestAsync<List<NegativeBalance>>("GetAllNegativeBalances", new
            {
                OMSId = 1
            });
            return balances;
        }

        public async Task<List<Position>> GetAccountPositionsAsync()
        {
            try
            {
                await SemaphoreSlim.WaitAsync();
                const string query =
                    @"SELECT 
	                 t.account_id
	                ,a.account_name
                    ,t.product_id
                    ,p.symbol
                    ,sum(t.credit_amount) credit
                    ,sum(t.debit_amount) debit
                    ,sum(t.credit_amount) - sum(t.debit_amount) amount
                FROM apex.account_transactions t
                inner join apex.products p on t.product_id = p.product_id
                inner join apex.accounts a on t.account_id = a.account_id
                group by account_id, account_name, product_id
                order by account_id";
                var queryResult = await _connection.QueryAsync(query);
                var result = queryResult.Select(e => new Position
                {
                    AccountId = (int)e.account_id,
                    AccountName = e.account_name,
                    ProductId = (int)e.product_id,
                    Symbol = e.symbol,
                    CreditAmount = (decimal)e.credit,
                    DebitAmount = (decimal)e.debit,
                    Amount = (decimal)e.amount
                }).ToList();
                return result;
            }
            catch (Exception e)
            {
                _logger.Error(e, "MySQL Error");
                throw;
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        public async Task<List<TradeVolume>> GetTradeVolumeByUtcDateAsync(DateTime fromDateUtc, DateTime toDateUtc)
        {
            try
            {
                await SemaphoreSlim.WaitAsync();
                const string query =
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
                var queryResult = await _connection.QueryAsync(query, new { from = fromDateUtc.Ticks, to = toDateUtc.Ticks });
                var result = queryResult.Select(e => new TradeVolume
                {
                    Side = (Side)e.side,
                    Total = (decimal)e.total,
                    InstrumentId = (int)e.instrument_id,
                    InstrumentSymbol = e.venue_symbol,
                    Product1Id = (int)e.p1id,
                    Product1Symbol = e.p1symbol,
                    Product2Id = (int)e.p2id,
                    Product2Symbol = e.p2symbol
                }).ToList();
                return result;
            }
            catch (Exception e)
            {
                _logger.Error(e, "MySQL Error");
                throw;
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        public async Task<Dictionary<int, string>> GetAccountNamesDictionaryAsync(params int[] accountIds)
        {
            try
            {
                await SemaphoreSlim.WaitAsync();
                const string query =
                    @"SELECT
	                     m.account_id
                        ,u.username
                    FROM apex.user_account_map m
                    inner join apex.users u on m.user_id = u.user_id;";
                var queryResult = await _connection.QueryAsync(query, new { ids = accountIds });
                var result = queryResult.Select(e => new
                {
                    Id = (int)e.account_id,
                    AccountName = (string)e.username
                }).ToList();

                var dictionary = new Dictionary<int, string>();
                foreach (var r in result)
                {
                    if (dictionary.ContainsKey(r.Id)) continue;

                    dictionary.Add(r.Id, r.AccountName);
                }
                return dictionary;
            }
            catch (Exception e)
            {
                _logger.Error(e, "MySQL Error");
                throw;
            }
            finally
            {
                SemaphoreSlim.Release();
            }
        }

        private async Task<T> ApexRequestAsync<T>(string function, object request)
        {
            var jsonRequest = _jsonSerializer.Serialize(request);
            var stringContent = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            using var client = _httpClientFactory.CreateClient("ApexService");
            using var response = await client.PostAsync(function, stringContent);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(json)
                ? default
                : json.ToLowerInvariant().Contains("endpoint not found")
                    ? default
                    : _jsonSerializer.Deserialize<T>(json);
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
