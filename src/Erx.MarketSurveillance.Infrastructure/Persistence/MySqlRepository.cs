using Dapper;
using Erx.MarketSurveillance.Application.Interfaces;
using Erx.MarketSurveillance.Domain.Enum;
using Erx.MarketSurveillance.Domain.Models.MySql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Erx.MarketSurveillance.Infrastructure.Persistence
{
    public class MySqlRepository : IMySqlRepository
    {
        private readonly IDbConnection _connection;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IDateTimeProvider _dateTimeProvider;

        public MySqlRepository(
            IDbConnection connection,
            IJsonSerializer jsonSerializer,
            IDateTimeProvider dateTimeProvider)
        {
            _connection = connection;
            _jsonSerializer = jsonSerializer;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<IEnumerable<Transaction>> GetDailyDepositsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
        {
            const string query =
                @"SELECT 
	                 d.deposit_ticket_id
                    ,d.account_id
                    ,a.account_name
                    ,d.asset_id
                    ,d.asset_name
                    ,p.symbol 'symbol'
                    ,d.created_on_ticks
                    ,d.request_code
                    ,d.status
                    ,d.updated_on_ticks
                    ,d.amount
                    ,d.fee_amount
                FROM apex.deposit_tickets d
                INNER JOIN apex.products p ON d.asset_id = p.product_id
                INNER JOIN apex.accounts a ON d.account_id = a.account_id
                where d.updated_on_ticks >= @from and d.updated_on_ticks < @to and d.status = 5;";
            var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
            var results = queryResults.Select(e => new Transaction
            {
                AccountId = (int)e.account_id,
                TransactionId = (int)e.deposit_ticket_id,
                OktaId = e.account_name,
                ProductId = (int)e.asset_id,
                ProductName = e.asset_name,
                Symbol = e.symbol,
                Amount = (decimal)e.amount,
                CreatedOnTicks = (long)e.created_on_ticks,
                TransactionType = TransactionType.Deposit
            });

            return results;
        }

        public async Task<IEnumerable<Transaction>> GetDailyTransfersAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
        {
            const string query =
                @"SELECT
                    t.transfer_id
                    ,a.account_id
                    ,t.product_id
                    ,p.symbol
                    ,t.amount
                    ,a.transaction_id
                    ,t.created_time_ticks
                    ,ac.account_name
                    ,p.full_name
                FROM apex.transfers t
                INNER JOIN apex.account_transactions a on t.transfer_id = a.transaction_reference_id
                INNER JOIN apex.accounts ac ON a.account_id = ac.account_id
                INNER JOIN apex.products p ON t.product_id = p.product_id
                where a.transaction_reference_type = 4 AND t.last_updated_time_ticks >= @from and t.last_updated_time_ticks < @to;";
            var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
            var results = queryResults.Select(e => new Transaction
            {
                AccountId = (int)e.account_id,
                TransactionId = (int)e.transfer_id,
                OktaId = e.account_name,
                ProductId = (int)e.product_id,
                ProductName = e.full_name,
                Symbol = e.symbol,
                Amount = (decimal)e.amount,
                CreatedOnTicks = (long)e.created_time_ticks,
                TransactionType = TransactionType.Transfer
            });

            return results;
        }

        public async Task<IEnumerable<Transaction>> GetDailyWithdrawsAsync(DateTime fromDateTimeUtc, DateTime toDateTimeUtc)
        {
            const string query =
                @"SELECT 
	                 d.withdraw_ticket_id
                    ,d.account_id
                    ,a.account_name
                    ,d.asset_id
                    ,d.asset_name
                    ,p.symbol 'symbol'
                    ,d.created_on_ticks
                    ,d.request_code
                    ,d.status
                    ,d.last_updated_ticks
                    ,d.amount
                    ,d.fee_amount
                FROM apex.withdraw_tickets d
                INNER JOIN apex.products p ON d.asset_id = p.product_id
                INNER JOIN apex.accounts a ON d.account_id = a.account_id
                where d.last_updated_ticks >= @from and d.last_updated_ticks < @to and d.status = 5;";
            var queryResults = await _connection.QueryAsync(query, new { from = fromDateTimeUtc.Ticks, to = toDateTimeUtc.Ticks });
            var results = queryResults.Select(e => new Transaction
            {
                AccountId = (int)e.account_id,
                TransactionId = (int)e.withdraw_ticket_id,
                OktaId = e.account_name,
                ProductId = (int)e.asset_id,
                ProductName = e.asset_name,
                Symbol = e.symbol,
                Amount = (decimal)e.amount,
                CreatedOnTicks = (long)e.created_on_ticks,
                TransactionType = TransactionType.Withdraw
            });

            return results;
        }
    }
}
