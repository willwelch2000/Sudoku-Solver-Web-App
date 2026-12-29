using SudokuSolverWebApp.Models;

namespace SudokuSolverWebApp.Logic;

/// <summary>
/// Interface for a class that can solve a <see cref="SudokuPuzzle"/>
/// </summary>
public interface ISudokuSolver
{
    /// <summary>
    /// Attempts to solve the given puzzle
    /// </summary>
    /// <param name="puzzle"></param>
    /// <returns>True if completed successfully, false otherwise</returns>
    public bool Solve(SudokuPuzzle puzzle);
}