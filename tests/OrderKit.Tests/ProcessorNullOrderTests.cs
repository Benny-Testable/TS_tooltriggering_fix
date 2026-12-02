using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class ProcessorNullOrderTests
    {
        private static IList<Order> Batch()
        {
            Order ok = new Order("D-1", null);
            ok.AddLine(new OrderLine("S", 1, 100L, "general"));
            Order big = new Order("D-2", null);
            big.AddLine(new OrderLine("S", 1000, 100L, "general"));
            return new List<Order> { ok, big, new Order("D-3", null) };
        }

        [Test]
        public void ANullOrderIsRejectedNotDropped()
        {
            IList<Order> batch = Batch();
            batch.Insert(1, null);
            DuplicateProcessorA a = new DuplicateProcessorA();
            DuplicateProcessorB b = new DuplicateProcessorB();
            a.Process(batch, 50000L);
            b.Process(batch, 50000L);
            Assert.AreEqual(3, a.RejectedCount());
            Assert.AreEqual(a.RejectedCount(), b.RejectedCount());
            CollectionAssert.Contains(a.RejectedIds(), "null");
        }
    }
}
