using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class ProcessorRejectedIdsTests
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
        public void RejectedIdsListsTheOversizedAndEmptyOrders()
        {
            DuplicateProcessorA a = new DuplicateProcessorA();
            DuplicateProcessorB b = new DuplicateProcessorB();
            a.Process(Batch(), 50000L);
            b.Process(Batch(), 50000L);
            CollectionAssert.AreEqual(new[] { "D-2", "empty" }, a.RejectedIds());
            CollectionAssert.AreEqual(a.RejectedIds(), b.RejectedIds());
        }

        [Test]
        public void RejectedIdsIsACopy()
        {
            DuplicateProcessorA a = new DuplicateProcessorA();
            a.Process(Batch(), 50000L);
            a.RejectedIds().Clear();
            Assert.AreEqual(2, a.RejectedCount());
        }
    }
}
