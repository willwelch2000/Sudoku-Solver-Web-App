using SudokuSolverWebApp.Models;

namespace SudokuSolverWebApp.Logic;

public partial class SudokuSolver : ISudokuSolver
{
    public bool Solve(SudokuPuzzle puzzle)
    {
        if (puzzle.IsComplete())
            return true;
        SudokuSolvingState state = new(puzzle);
        return RecurseSolve(state);
    }

    private static bool RecurseSolve(SudokuSolvingState state)
    {
        if (!state.IsValid())
            return false;

        // Apply strategies until no change
        bool stateChanged = true;
        while (stateChanged)
        {
            stateChanged = false;
            foreach (Strategy strategy in strategies)
                if (strategy(state))
                    stateChanged = true;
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