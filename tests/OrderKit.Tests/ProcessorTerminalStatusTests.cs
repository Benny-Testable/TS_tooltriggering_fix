using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class ProcessorTerminalStatusTests
    {
        [Test]
        public void ATerminalOrderIsRejectedByBothProcessors()
        {
            Order done = new Order("X-1", null) { Status = OrderStatus.Fulfilled };
            done.AddLine(new OrderLine("S", 1, 100L, "general"));
            DuplicateProcessorA a = new DuplicateProcessorA();
            DuplicateProcessorB b = new DuplicateProcessorB();
            a.Process(new[] { done }, 50000L);
            b.Process(new[] { done }, 50000L);
            Assert.AreEqual(0, a.AcceptedCount());
            Assert.AreEqual(1, a.RejectedCount());
            Assert.AreEqual(a.RejectedCount(), b.RejectedCount());
        }

        [Test]
        public void ANegativeCeilingIsRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DuplicateProcessorA().Process(new Order[0], -1L));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DuplicateProcessorB().Process(new Order[0], -1L));
        }
    }
}
