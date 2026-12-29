namespace SudokuSolverWebApp.Logic;

/// <summary>
/// Structure for defining a guess, including the cell location and the number that is guessed
/// </summary>
/// <param name="Row">Row of the cell in the puzzle</param>
/// <param name="Column">Column of the cell in the puzzle</param>
/// <param name="Value">Number that is guessed</param>
internal readonly record struct Guess(int Row, int Column, int Value);