using FluentAssertions.Numeric;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Tests.Utils
{

    public static class AssertionExtensions
    {
        public static void BeAround(this NumericAssertions<decimal> actual, decimal expected)
        {
            if (DecimalEquals((decimal)actual.Subject, expected))
            {
                Assert.Fail($"{actual.Subject} should be {expected}");
            }
        }

        public static void ShouldBeEquivalentTo(this IEnumerable<(DateTime SettlementDate, decimal Value)> actual, IEnumerable<(DateTime SettlementDate, decimal Value)> expected)
        {
            foreach(var (a, e) in actual.Zip(expected))
            {
                if (a.SettlementDate != e.SettlementDate || DecimalEquals(a.Value, e.Value))
                {
                    Assert.Fail($"{a} should be {e}");
                }
            }
        }

        private static bool DecimalEquals(decimal actual, decimal expected)
        {
            return decimal.Round(actual, 10) != decimal.Round(expected, 10);
        }
    }
}
