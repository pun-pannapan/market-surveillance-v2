using System;
using Erx.MarketSurveillance.Application.Interfaces;

namespace Erx.MarketSurveillance.Infrastructure.Services
{
    internal class CalculatorService : ICalculator
    {
        public decimal PercentageDifference(decimal original, decimal value)
        {
            if (original == 0 || value == 0) return default;
            var diff = Math.Abs(original - value);
            return diff / original * (original >= value ? -1 : 1);
        }
    }
}
