using SudokuSolverWebApp.Models;

namespace SudokuSolverWebApp.Logic;

/// <summary>
/// Interface for a class that can solve a <see cref="SudokuPuzzle"/>
/// </summary>
public interface ISudokuSolver
{
    /// <summary>
    /// Attempts to solve the given puzzle. Only changes the passed-in
    /// puzzle object if it can be fully solved.
    /// </summary>
    /// <param name="puzzle">Input puzzle to solve</param>
    /// <returns>True if completed successfully, false otherwise</returns>
    public bool Solve(SudokuPuzzle puzzle);
}