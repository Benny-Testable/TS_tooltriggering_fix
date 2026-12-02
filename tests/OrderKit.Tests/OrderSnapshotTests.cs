using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderSnapshotTests
    {
        [Test]
        public void ASnapshotIsACopyOfTheLines()
        {
            Order o = new Order("S-1", null);
            o.AddLine(new OrderLine("A", 1, 100L, "general"));
            IList<OrderLine> snap = o.Snapshot();
            o.AddLine(new OrderLine("B", 1, 100L, "general"));
            Assert.AreEqual(1, snap.Count);
            Assert.AreEqual(2, o.LineCount());
        }

        [Test]
        public void ChangingASnapshotDoesNotChangeTheOrder()
        {
            Order o = new Order("S-2", null);
            o.AddLine(new OrderLine("A", 1, 100L, "general"));
            o.Snapshot().Clear();
            Assert.AreEqual(1, o.LineCount());
        }
    }
}
