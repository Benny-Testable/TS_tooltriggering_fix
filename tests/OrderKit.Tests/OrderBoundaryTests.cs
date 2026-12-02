using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderBoundaryTests
    {
        private static Order WithLines(int count)
        {
            Order o = new Order("N-1", null);
            for (int i = 0; i < count; i++) o.AddLine(new OrderLine("S" + i, 1, 100L, "general"));
            return o;
        }

        [Test]
        public void LastLineOfAnEmptyOrderIsNull()
        {
            Assert.IsNull(WithLines(0).LastLine());
        }

        [Test]
        public void FirstTwoOfAShortOrderReturnsAllOfIt()
        {
            Assert.AreEqual(1, WithLines(1).FirstTwo().Count);
            Assert.AreEqual(2, WithLines(2).FirstTwo().Count);
        }

        [Test]
        public void FirstTwoOfALongOrderStopsAtTwo()
        {
            Assert.AreEqual("S1", WithLines(5).FirstTwo()[1].Sku);
            Assert.AreEqual(2, WithLines(5).FirstTwo().Count);
        }
    }
}
