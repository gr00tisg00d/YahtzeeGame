# Yahtzee Hand Ranking - Test-Driven Development

## Hand Types to Detect

- **Yahtzee** (Five of a kind) - All five dice show the same value
- **Four of a kind** - Four dice show the same value
- **Full house** - Three of a kind plus a pair
- **Three of a kind** - Three dice show the same value
- **Two pair** - Two different pairs of dice
- **One pair** - Two dice show the same value
- **One of a kind** - All dice show different values

## Test List

### Hand Ranking Tests
- [x] Can create a hand with five dice values
- [x] Can detect Yahtzee (five of a kind) - e.g. [5,5,5,5,5]
- [x] Can detect four of a kind - e.g. [4,4,4,4,2]
- [x] Can detect full house - e.g. [3,3,3,6,6]
- [x] Can detect three of a kind - e.g. [2,2,2,4,5]
- [x] Can detect two pair - e.g. [1,1,3,3,5]
- [x] Can detect one pair - e.g. [1,1,2,3,4]
- [x] Can detect one of a kind (no pairs) - e.g. [1,2,3,4,5]

### Edge Cases
- [x] Handle duplicate detection correctly (e.g. four of a kind is not also three of a kind)
- [x] Handle different arrangements of same hand type
- [x] Validate input has exactly five dice
- [x] Validate dice values are between 1 and 6