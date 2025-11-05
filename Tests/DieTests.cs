using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using NUnit.Framework;

namespace Yahtzee.Tests
{
    [TestFixture]
    public class DieTests
    {
        private Die die;
        private List<Die> dieSet;

        [SetUp]
        public void SetUp()
        {
            die = new Die();
            dieSet = new List<Die>
            {
                new Die(),
                new Die(),
                new Die(),
                new Die(),
                new Die()
            };
        }

        [Test]
        public void CanCreateASingleDie()
        {
            Assert.That(die, Is.Not.Null);
        }

        [Test]
        public void DieRangeTest()
        {
            die.Roll();
            Assert.That(die.Value, Is.GreaterThanOrEqualTo(1));
            Assert.That(die.Value, Is.LessThanOrEqualTo(6));
        }

        [Test]
        public void DieCanBeRolledMultipleTimes()
        {
            var values = new List<int>();
            for (int i = 0; i < 20; i++)
            {
                die.Roll();
                values.Add(die.Value);
            }
            Assert.That(values.Distinct().Count(), Is.GreaterThan(1));
        }

        [Test]
        public void CanCreateASetOfFiveDice()
        {
            Assert.That(dieSet.Count, Is.EqualTo(5));
            Assert.That(dieSet.All(d => d != null), Is.True);
        }

        [Test]
        public void CanRollAllFiveDiceAtOnce()
        {
            var values = new List<int>();
            for (int i = 0; i < dieSet.Count; i++)
            {
                dieSet[i].Roll();
                values.Add(dieSet[i].Value);
            }
            Assert.That(values.Count(v => v > 1), Is.EqualTo(5));
            Assert.That(values.All(v => v >= 1 && v <= 6), Is.True);
        }
    }
}