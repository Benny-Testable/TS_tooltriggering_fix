using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class ProcessorDuplicateIdTests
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
        public void ProcessingTheSameOrderTwiceAcceptsItOnce()
        {
            DuplicateProcessorA a = new DuplicateProcessorA();
            DuplicateProcessorB b = new DuplicateProcessorB();
            a.Process(Batch(), 50000L);
            a.Process(Batch(), 50000L);
            b.Process(Batch(), 50000L);
            b.Process(Batch(), 50000L);
            Assert.AreEqual(1, a.AcceptedCount());
            Assert.AreEqual(a.AcceptedCount(), b.AcceptedCount());
            Assert.AreEqual(a.RejectedCount(), b.RejectedCount());
        }

        [Test]
        public void ResetForgetsWhichIdsWereSeen()
        {
            DuplicateProcessorA a = new DuplicateProcessorA();
            a.Process(Batch(), 50000L);
            a.Reset();
            a.Process(Batch(), 50000L);
            Assert.AreEqual(1, a.AcceptedCount());
        }
    }
}
