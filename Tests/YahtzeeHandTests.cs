using NUnit.Framework;

namespace Yahtzee.Tests
{
    [TestFixture]
    public class YahtzeeHandTests
    {
        [Test]
        public void CanCreateHandWithFiveDice()
        {
            // Arrange & Act
            var hand = new YahtzeeHand(new int[] { 1, 2, 3, 4, 5 });

            // Assert
            Assert.That(hand, Is.Not.Null);
            Assert.That(hand.Dice.Length, Is.EqualTo(5));
        }

        [Test]
        public void CanDetectYahtzee()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 5, 5, 5, 5, 5 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("Yahtzee"));
        }

        [Test]
        public void CanDetectFourOfAKind()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 4, 4, 4, 4, 2 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("Four of a kind"));
        }

        [Test]
        public void CanDetectFullHouse()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 3, 3, 3, 6, 6 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("Full house"));
        }

        [Test]
        public void CanDetectThreeOfAKind()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 2, 2, 2, 4, 5 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("Three of a kind"));
        }

        [Test]
        public void CanDetectTwoPair()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 1, 1, 3, 3, 5 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("Two pair"));
        }

        [Test]
        public void CanDetectOnePair()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 1, 1, 2, 3, 4 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("One pair"));
        }

        [Test]
        public void CanDetectOneOfAKind()
        {
            // Arrange
            var hand = new YahtzeeHand(new int[] { 1, 2, 3, 4, 5 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("One of a kind"));
        }

        [Test]
        public void HandTypePriorityIsCorrect()
        {
            // Arrange - Four of a kind should not be detected as three of a kind
            var hand = new YahtzeeHand(new int[] { 6, 6, 6, 6, 1 });

            // Act
            string handType = hand.GetHandType();

            // Assert
            Assert.That(handType, Is.EqualTo("Four of a kind"));
        }

        [Test]
        public void ValidatesExactlyFiveDice()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new YahtzeeHand(new int[] { 1, 2, 3, 4 }));
            Assert.Throws<ArgumentException>(() => new YahtzeeHand(new int[] { 1, 2, 3, 4, 5, 6 }));
        }

        [Test]
        public void ValidatesDiceValuesInRange()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentException>(() => new YahtzeeHand(new int[] { 0, 2, 3, 4, 5 }));
            Assert.Throws<ArgumentException>(() => new YahtzeeHand(new int[] { 1, 2, 3, 4, 7 }));
        }
    }
}