using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderTotalUnitsTests
    {
        [Test]
        public void TotalUnitsSumsEveryLine()
        {
            Order o = new Order("U-1", null);
            o.AddLine(new OrderLine("A", 2, 100L, "general"));
            o.AddLine(new OrderLine("B", 5, 100L, "fragile"));
            Assert.AreEqual(7, o.TotalUnits());
        }

        [Test]
        public void AnEmptyOrderHasNoUnits()
        {
            Assert.AreEqual(0, new Order("U-2", null).TotalUnits());
        }
    }
}
