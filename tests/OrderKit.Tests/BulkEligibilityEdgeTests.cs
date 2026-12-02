using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class BulkEligibilityEdgeTests
    {
        [Test]
        public void NullArgumentsAreNotEligible()
        {
            PricingService p = new PricingService();
            Assert.IsFalse(p.IsBulkEligible(null, new BulkRule("fragile", 1, 10)));
            Assert.IsFalse(p.IsBulkEligible(new Order("E-1", null), null));
        }

        [Test]
        public void AnInvalidRuleIsNotEligible()
        {
            Order o = new Order("E-2", null);
            o.AddLine(new OrderLine("A", 10, 100L, "fragile"));
            Assert.IsFalse(new PricingService().IsBulkEligible(o, new BulkRule("fragile", 1, 99)));
        }
    }
}
