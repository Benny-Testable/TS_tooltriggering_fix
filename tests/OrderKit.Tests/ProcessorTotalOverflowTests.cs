using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class ProcessorTotalOverflowTests
    {
        private static Order Huge(string id)
        {
            Order o = new Order(id, null);
            o.AddLine(new OrderLine("S", 1, long.MaxValue / 2 + 1, "general"));
            return o;
        }

        [Test]
        public void TheAcceptedTotalStopsAtTheLargestLong()
        {
            DuplicateProcessorA a = new DuplicateProcessorA();
            DuplicateProcessorB b = new DuplicateProcessorB();
            a.Process(new[] { Huge("H-1"), Huge("H-2") }, long.MaxValue);
            b.Process(new[] { Huge("H-1"), Huge("H-2") }, long.MaxValue);
            Assert.AreEqual(long.MaxValue, a.AcceptedTotalCents());
            Assert.AreEqual(a.AcceptedTotalCents(), b.AcceptedTotalCents());
        }
    }
}
