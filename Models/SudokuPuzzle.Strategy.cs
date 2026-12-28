namespace SudokuSolverWebApp.Models;

public partial class SudokuPuzzle
{
    /// <summary>
    /// Class designed to store information about the solving state of the puzzle
    /// and to answer questions about the next steps.
    /// Assumes that the associated <see cref="Puzzle"/> object will only have numbers
    /// added to the puzzle during its lifetime, not removed. The puzzle should only
    /// be changed by solving it during the state object's lifetime.
    /// </summary>
    private class SudokuSolvingState
    {
        private static readonly int everyNumberAllowedBitMap = Enumerable.Range(1, 9).Sum(GetBitMapValue);
        private readonly Random random = new();

        /// <summary>
        /// Maps cell to bitmap of allowed values.
        /// Every not-filled-in cell should have an item in the dictionary.
        /// A 0 value means that no numbers fit.
        /// </summary>
        private Dictionary<(int row, int column), int> allowedValues = [];

        public SudokuSolvingState(SudokuPuzzle puzzle)
        {
            Puzzle = puzzle;
            allowedValues = puzzle.AllCellValues.Where(cell => cell.value is null)
                .Select(cell => ((cell.row, cell.column), everyNumberAllowedBitMap)).ToDictionary();
        }

        private SudokuSolvingState(SudokuPuzzle puzzle, Dictionary<(int row, int column), int> allowedValues)
        {
            Puzzle = puzzle;
            this.allowedValues = allowedValues;
        }

        public SudokuPuzzle Puzzle { get; set; }

        public bool IsValid() => Puzzle.IsValid() && !allowedValues.Values.Any(x => x == 0);

        public IEnumerable<int> GetAllowedValuesAtCell(int row, int column) =>
            allowedValues.TryGetValue((row, column), out int bitmap)
                ? Enumerable.Range(1, 9).Where(x => (bitmap & GetBitMapValue(x)) > 0)
                : [Puzzle[row, column] ?? throw new Exception(nameof(allowedValues) + " dictionary should have entry for an empty cell")];

        public bool IsAllowedValueAtCell(int row, int column, int value) => 
            allowedValues.TryGetValue((row, column), out int bitmap)
                ? (bitmap & GetBitMapValue(value)) > 0
                : Puzzle[row, column] == value;
    
        public Guess GetNextGuess()
        {
            // Pick first empty cell
            (int row, int column, _) = Puzzle.AllCellValues.First(cv => cv.value is null);
            int[] allowedValuesAtCell = [.. GetAllowedValuesAtCell(row, column)];
            return new(row, column, allowedValuesAtCell[random.NextInt64(0, allowedValuesAtCell.Length)]);
        }

        // TODO maybe make guess type
        public void RemoveOption(int row, int column, int value)
        {
            if (allowedValues.TryGetValue((row, column), out int bitmap))
            {
                int newMask = everyNumberAllowedBitMap - GetBitMapValue(value);
                allowedValues[(row, column)] = bitmap & newMask;
            }
            else if (Puzzle[row, column] != value)
                throw new Exception($"Tried to remove allowed value from cell without entry in {nameof(allowedValues)} dictionary");
        }

        // TODO change slightly to get rid of unnecessary dictionary values (puzzle has cells filled in)--maybe in constructor
        public SudokuSolvingState Clone() => new(Puzzle.Clone(), new(allowedValues));

        /// <summary>
        /// Ensures that the original <see cref="Puzzle"/> object matches the copied version
        /// </summary>
        /// <param name="other"></param>
        public void RestoreFrom(SudokuSolvingState other)
        {
            foreach ((int row, int column) in AllCells)
            {
                Puzzle[row, column] = other.Puzzle[row, column];
                allowedValues = new(other.allowedValues);
            }
        }

        private static int GetBitMapValue(int x) => x switch
        {
            >= 1 and <= 9 => 1 << (x - 1),
            _ => throw new Exception("Outside of allowed range"),
        };
    }

    private readonly record struct Guess(int Row, int Column, int Value);

    /// <summary>
    /// Function to apply strategy to a puzzle's state
    /// </summary>
    /// <param name="state"></param>
    /// <returns>True if state changed during execution</returns>
    private delegate bool Strategy(SudokuSolvingState state);
    private static readonly Strategy[] strategies = [];

    public bool Solve()
    {
        if (IsComplete())
            return true;
        SudokuSolvingState state = new(this);
        return RecurseSolve(state);
    }

    private static bool RecurseSolve(SudokuSolvingState state)
    {
        // Apply strategies until no change
        bool stateChanged = true;
        while (stateChanged)
        {
            stateChanged = false;
            foreach (Strategy strategy in strategies)
            {
                bool strategyChangedState = strategy(state);
                stateChanged = stateChanged || strategyChangedState;
            }
        }

        if (state.Puzzle.IsComplete())
            return true;

        // Loop through all possible guesses
        while (state.IsValid())
        {
            SudokuSolvingState backupState = state.Clone();
            Guess guess = state.GetNextGuess();
            state.Puzzle[guess.Row, guess.Column] = guess.Value;
            if (RecurseSolve(state))
                return true;
            state.RestoreFrom(backupState);
            state.RemoveOption(guess.Row, guess.Column, guess.Value);
        }
        return false;
    }
}