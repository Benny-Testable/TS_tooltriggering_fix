using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderLineIdentityTests
    {
        [Test]
        public void IdentityKeyJoinsTheSkuAndTheQuantity()
        {
            Assert.AreEqual("A#3", new OrderLine("A", 3, 10L, null).IdentityKey());
        }

        [Test]
        public void DeconstructReturnsTheThreeCoreValues()
        {
            (string sku, int quantity, long unit) = new OrderLine("A", 3, 10L, null);
            Assert.AreEqual("A", sku);
            Assert.AreEqual(3, quantity);
            Assert.AreEqual(10L, unit);
        }

        [Test]
        public void ToStringNamesTheLine()
        {
            Assert.AreEqual("A x3 @ 10", new OrderLine("A", 3, 10L, null).ToString());
        }
    }
}
