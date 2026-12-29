using SudokuSolverWebApp.Models;

namespace SudokuSolverWebApp.Logic;

public partial class SudokuSolver
{
    /// <summary>
    /// Function to apply strategy to a puzzle's state
    /// </summary>
    /// <param name="state"></param>
    /// <returns>True if state changed during execution</returns>
    private delegate bool Strategy(SudokuSolvingState state);
    private static readonly Strategy[] strategies = [
        EliminateOptionsSimple,
        CheckOnlyOneOption,
    ];

    private static bool EliminateOptionsSimple(SudokuSolvingState state)
    {
        bool changed = false;
        foreach ((int row, int col)[] group in SudokuPuzzle.AllGroups)
        {
            int[] allNumbers = [.. group.Select(rc => state.Puzzle[rc.row, rc.col]).OfType<int>().Distinct()];
            foreach ((int row, int col) in group.Where(rc => state.Puzzle[rc.row, rc.col] is null))
                foreach (int numberToEliminate in allNumbers)
                    if (state.RemoveOption(row, col, numberToEliminate))
                        changed = true;
        }
        return changed;
    }

    private static bool CheckOnlyOneOption(SudokuSolvingState state)
    {
        bool changed = false;
        foreach ((int row, int col, int? val) in state.Puzzle.AllCellValues)
        {
            if (val is not null)
                continue;
            switch (state.GetAllowedValuesAtCell(row, col).ToArray())
            {
                case [int singleVal]:
                    changed = true;
                    state.Puzzle[row, col] = singleVal;
                    break;
            }
        }
        return changed;
    }
}