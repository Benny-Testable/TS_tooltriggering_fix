using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class BulkEligibilityTests
    {
        private static Order Bulk()
        {
            Order o = new Order("B-1", null);
            o.AddLine(new OrderLine("A", 10, 100L, "fragile"));
            return o;
        }

        [Test]
        public void AnOrderAtTheThresholdIsEligible()
        {
            Assert.IsTrue(new PricingService().IsBulkEligible(Bulk(), new BulkRule("fragile", 10, 10)));
        }

        [Test]
        public void AnOrderBelowTheThresholdIsNot()
        {
            Assert.IsFalse(new PricingService().IsBulkEligible(Bulk(), new BulkRule("fragile", 11, 10)));
        }
    }
}
