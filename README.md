# Yahtzee Game - Test-Driven Development

## Test List

### Dice Component Tests
- [x] Can create a single die
- [x] Die has a value between 1 and 6 when rolled
- [x] Die can be rolled multiple times with different results
- [x] Can create a set of 5 dice
- [ ] Can roll all 5 dice at once
- [ ] Can hold/keep specific dice while rolling others
- [ ] Can get the current values of all dice

### Scoring Engine Tests

#### Basic Scoring Categories
- [ ] Can score Ones (sum of all 1s)
- [ ] Can score Twos (sum of all 2s)
- [ ] Can score Threes (sum of all 3s)
- [ ] Can score Fours (sum of all 4s)
- [ ] Can score Fives (sum of all 5s)
- [ ] Can score Sixes (sum of all 6s)

#### Pattern Recognition Tests
- [ ] Can detect three of a kind
- [ ] Can score three of a kind (sum of all dice)
- [ ] Can detect four of a kind
- [ ] Can score four of a kind (sum of all dice)
- [ ] Can detect full house (3 of one + 2 of another)
- [ ] Can score full house (25 points)
- [ ] Can detect small straight (sequence of 4)
- [ ] Can score small straight (30 points)
- [ ] Can detect large straight (sequence of 5)
- [ ] Can score large straight (40 points)
- [ ] Can detect Yahtzee (all 5 dice same)
- [ ] Can score Yahtzee (50 points)
- [ ] Can score chance (sum of all dice)

#### Advanced Scoring Rules
- [ ] Upper section bonus (35 points if sum >= 63)
- [ ] Multiple Yahtzees (100 points each after first)
- [ ] Joker rules (using Yahtzee as wildcard)

### Score Card Tests
- [ ] Can create empty scorecard
- [ ] Can record score in a category
- [ ] Cannot record score in already used category
- [ ] Can calculate upper section total
- [ ] Can calculate lower section total
- [ ] Can calculate grand total
- [ ] Can determine if upper section bonus earned
- [ ] Can track which categories are used/available

### Game Flow Tests
- [ ] Can start a new game
- [ ] Player gets 3 rolls per turn
- [ ] Player can choose which dice to keep between rolls
- [ ] Must score in a category after 3 rolls
- [ ] Game ends after all 13 categories are filled
- [ ] Can calculate final score

### Input/Output Tests
- [ ] Can display current dice values
- [ ] Can display current scorecard
- [ ] Can get player input for dice to keep
- [ ] Can get player input for scoring category
- [ ] Can display final score and game summary

### Edge Cases and Validation
- [ ] Handle invalid dice keep selections
- [ ] Handle invalid category selections
- [ ] Handle scoring zero in a category
- [ ] Validate dice values are in range 1-6
- [ ] Handle case when no valid scoring options exist

## Implementation Strategy

1. Start with the Dice component (simplest, foundational)
2. Build basic scoring for number categories (1s through 6s)
3. Add pattern recognition (pairs, straights, etc.)
4. Implement ScoreCard to track game state
5. Add game flow and turn management
6. Implement user interface and input handling
7. Add advanced scoring rules and edge cases

## Commit Strategy

Following TDD principles, commit after each test passes with descriptive messages like:
- "Can create and roll a single die"
- "Can score ones correctly"
- "Can detect three of a kind"
- "Can calculate upper section bonus"

Each commit represents a working increment of functionality.