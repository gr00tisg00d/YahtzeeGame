# Yahtzee Hand Ranking - Test-Driven Development

## Assignment Overview

Create an application that will rank a "hand" of dice in Yahtzee and tell you what type it is. The application should be able to distinguish between different hand types but does not need to calculate scores or implement a complete game.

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

## Implementation Strategy

1. Create a `YahtzeeHand` class to represent five dice
2. Implement hand ranking methods using LINQ for grouping and counting
3. Create tests for each hand type with known dice combinations
4. Use TDD cycle: Red (failing test) → Green (minimal implementation) → Refactor

## Commit Strategy

Following TDD principles, commit after each test passes with descriptive messages like:
- "Can detect Yahtzee"
- "Can detect four of a kind"
- "Can detect full house"
- "Can detect two pair"

Each commit represents a working increment of functionality.