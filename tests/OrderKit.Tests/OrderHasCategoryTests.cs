using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderHasCategoryTests
    {
        [Test]
        public void HasCategoryFindsALineCategory()
        {
            Order o = new Order("C-1", null);
            o.AddLine(new OrderLine("A", 1, 100L, "fragile"));
            Assert.IsTrue(o.HasCategory("fragile"));
            Assert.IsFalse(o.HasCategory("perishable"));
        }

        [Test]
        public void AnEmptyOrderHasNoCategory()
        {
            Assert.IsFalse(new Order("C-2", null).HasCategory("general"));
        }
    }
}
