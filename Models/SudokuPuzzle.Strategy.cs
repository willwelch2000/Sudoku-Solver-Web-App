namespace SudokuSolverWebApp.Models;

public partial class SudokuPuzzle
{
    /// <summary>
    /// Class designed to store information about the solving state of the puzzle
    /// and to answer questions about the next steps
    /// </summary>
    private class SudokuSolvingState
    {
        /// <summary>Maps cell to bitmap of allowed values</summary>
        private readonly Dictionary<(int row, int col), int> allowedValues = [];

        public required SudokuPuzzle Puzzle { get; set; }

        public bool IsValid() => throw new NotImplementedException();

        public IEnumerable<int> GetAllowedValuesAtCell(int row, int col) => throw new NotImplementedException();

        public bool IsAllowedValueAtCell(int val) => throw new NotImplementedException();
    
        // public void MakeGuess() => throw new NotImplementedException();

        public Guess GetNextGuess() => throw new NotImplementedException();

        public void AccountForFailedGuess(Guess failedGuess) => throw new NotImplementedException();

        public SudokuSolvingState Clone() => throw new NotImplementedException();

        // Add to backup stack
        public void Backup() => throw new NotImplementedException();

        // Pop from backup stack
        public void Restore() => throw new NotImplementedException();

        public void RestoreFrom(SudokuSolvingState other) => throw new NotImplementedException();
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
        SudokuSolvingState state = new() { Puzzle = this };
        return RecurseSolve(state);
        // while (true)
        // {
        //     bool stateChanged = true;
        //     while (stateChanged)
        //     {
        //         stateChanged = false;
        //         foreach (Strategy strategy in strategies)
        //         {
        //             bool strategyChangedState = strategy(state);
        //             stateChanged = stateChanged || strategyChangedState;
        //         }
        //     }
        //     if (IsComplete())
        //         return true;
        //     if (!state.IsValid())
        //         return false;
        //     Guess guess = state.GetNextGuess();
        // }
    }

    private static bool RecurseSolve(SudokuSolvingState state)
    {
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
        if (!state.IsValid())
            return false;
        // Loop through all guesses
        while (state.IsValid())
        {
            SudokuSolvingState backupState = state.Clone();
            Guess guess = state.GetNextGuess();
            state.Puzzle[guess.Row, guess.Column] = guess.Value;
            if (RecurseSolve(state))
                return true;
            state.RestoreFrom(backupState);
            state.AccountForFailedGuess(guess);
        }
        return false;
    }

    private static bool Strategy1()
    {
        return false;
    }
}