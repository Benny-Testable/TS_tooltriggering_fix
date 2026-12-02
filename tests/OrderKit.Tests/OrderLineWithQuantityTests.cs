using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderLineWithQuantityTests
    {
        [Test]
        public void WithQuantityKeepsEverythingElse()
        {
            OrderLine line = new OrderLine("A", 2, 300L, "fragile");
            OrderLine more = line.WithQuantity(5);
            Assert.AreEqual(5, more.Quantity);
            Assert.AreEqual("A", more.Sku);
            Assert.AreEqual(300L, more.UnitCents);
            Assert.AreEqual("fragile", more.Category);
            Assert.AreEqual(2, line.Quantity);
        }

        [Test]
        public void WithQuantityRejectsANegativeQuantity()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new OrderLine("A", 1, 1L, null).WithQuantity(-1));
        }
    }
}
