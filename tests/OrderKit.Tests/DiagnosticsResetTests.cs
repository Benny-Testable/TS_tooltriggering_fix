using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using OrderKit;

namespace OrderKit.Tests
{
    [TestFixture]
    public class DiagnosticsResetTests
    {
        [Test]
        public void ResetForgetsNotesAndCounters()
        {
            Diagnostics d = new Diagnostics();
            d.Note("first");
            d.Bump(0);
            d.Reset();
            Assert.AreEqual(0, d.Count());
            Assert.AreEqual(0, d.CounterValue(0));
        }

        [Test]
        public void ResetLetsTheNextNoteBeTheFirstAgain()
        {
            Diagnostics d = new Diagnostics();
            d.Note("one");
            d.Reset();
            d.Note("two");
            Assert.AreEqual(1, d.Count());
        }
    }
}
