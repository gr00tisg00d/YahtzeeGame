using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client;
using NUnit.Framework;

namespace Yahtzee.Tests
{
    [TestFixture]
    public class DieTests
    {
        private Die die = null!;
        private List<Die> dieSet = null!;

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
            Assert.That(values.Count, Is.EqualTo(5));
            Assert.That(values.All(v => v >= 1 && v <= 6), Is.True);
        }

        [Test]
        public void CanHoldDiceAfterRollingOthers()
        {
            List<Die> heldHand = new List<Die>();
            foreach (var die in dieSet)
            {
                // After the dice are rolled, Move the selected dice from the list to the heldHand.
                die.Roll();
                die.DisplayRoll();
            }
            heldHand.Add(dieSet[2]);
            heldHand.Add(dieSet[4]);
            dieSet.RemoveAt(4);
            dieSet.RemoveAt(2);

            Assert.That(heldHand.Count, Is.EqualTo(2));
            Assert.That(dieSet.Count, Is.EqualTo(3));
        }
    }
}