using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using NUnit.Framework;

namespace Yahtzee.Tests
{
    [TestFixture]
    public class DieTests
    {
        private Die die;

        [SetUp]
        public void SetUp()
        {
            die = new Die();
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
            var die1 = new Die();
            var die2 = new Die();
            var die3 = new Die();
            var die4 = new Die();
            var die5 = new Die();

            List<Die> dieSet = new List<Die> { die1, die2, die3, die4, die5 };

            Assert.That(dieSet.Count, Is.EqualTo(5));
            Assert.That(dieSet.All(d => d != null), Is.True);
        }
    }
}