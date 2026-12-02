using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderLineIsFreeTests
    {
        [Test]
        public void AZeroPricedLineIsFree()
        {
            Assert.IsTrue(new OrderLine("A", 3, 0L, null).IsFree());
        }

        [Test]
        public void AZeroQuantityLineIsFree()
        {
            Assert.IsTrue(new OrderLine("A", 0, 100L, null).IsFree());
        }

        [Test]
        public void APricedLineIsNotFree()
        {
            Assert.IsFalse(new OrderLine("A", 1, 100L, null).IsFree());
        }
    }
}
