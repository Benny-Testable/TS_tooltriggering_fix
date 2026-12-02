using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class OrderTagsTests
    {
        [Test]
        public void TagsStartWithTheTierAndTheStatus()
        {
            Order o = new Order("T-1", "gold");
            CollectionAssert.AreEqual(new[] { "gold", "draft" }, o.Tags());
        }

        [Test]
        public void ExtraTagsAreSpliced()
        {
            Order o = new Order("T-2", "gold");
            CollectionAssert.AreEqual(new[] { "gold", "draft", "gift", "rush" }, o.Tags("gift", "rush"));
        }

        [Test]
        public void NullExtraTagsAreIgnored()
        {
            Order o = new Order("T-3", null);
            CollectionAssert.AreEqual(new[] { "standard", "draft" }, o.Tags(null));
        }
    }
}
