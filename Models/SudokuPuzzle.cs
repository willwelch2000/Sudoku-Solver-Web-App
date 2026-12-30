namespace SudokuSolverWebApp.Models;

/// <summary>
/// Class to represent a playable Sudoku puzzle
/// </summary>
public partial class SudokuPuzzle
{
    private readonly int?[,] cellValues;

    public SudokuPuzzle()
    {
        cellValues = new int?[9,9];
        foreach ((int r, int c) in AllCells)
            cellValues[r, c] = null;
    }

    public SudokuPuzzle(int?[,] cellValues)
    {
        this.cellValues = new int?[9,9];
        foreach ((int r, int c) in AllCells)
            this.cellValues[r, c] = cellValues[r, c];
    }

    /// <summary>
    /// Accessor for the cells in the puzzle
    /// </summary>
    /// <param name="row">Row of the cell</param>
    /// <param name="column">Column of the cell</param>
    /// <returns><see cref="null"/> to represent blank or the number value (1-9) otherwise</returns>
    public int? this[int row, int column]
    {
        get => cellValues[row, column];
        set
        {
            if (row < 0 || row > 8 || column < 0 || column > 8)
                throw new Exception("Row and column must be between 0 and 8");
            if (value < 1 || value > 9)
                throw new Exception("Value must be between 1 and 9");
            cellValues[row, column] = value;
        }
    }

    /// <summary>
    /// All row/column combinations allowed for any Sudoku puzzle
    /// </summary>
    public static IEnumerable<(int row, int column)> AllCells { get; } =
        Enumerable.Range(0, 9).SelectMany(r => Enumerable.Range(0, 9).Select(c => (r, c)));

    /// <summary>
    /// Array of groups, where each group is a 9-array of row/column combinations
    /// </summary>
    public static (int row, int column)[][] AllGroups { get; } = [.. CalculateAllGroups().Select(grp => grp.ToArray())];

    /// <summary>
    /// Iterate through all cells and get their values
    /// </summary>
    public IEnumerable<(int row, int column, int? value)> AllCellValues => 
        AllCells.Select(rc => (rc.row, rc.column, this[rc.row, rc.column]));

    /// <summary>
    /// Create a clone of this puzzle
    /// </summary>
    /// <returns>Duplicate <see cref="SudokuPuzzle"/> object</returns>
    public SudokuPuzzle Clone() => new(cellValues);

    /// <summary>
    /// Checks if the puzzle is completed
    /// </summary>
    /// <returns>True if completed, false otherwise</returns>
    public bool IsComplete() => AllCellValues.All(x => x.value is not null) && IsValid();

    /// <summary>
    /// Checks that the puzzle is not obviously invalid--no group has duplicate numbers
    /// </summary>
    /// <returns>True if valid, false otherwise</returns>
    public bool IsValid() => AllGroups.All(group => 
        group.Select(cell => this[cell.row, cell.column]).OfType<int>()
            .GroupBy(val => val).Select(x => x.Count()).DefaultIfEmpty(0).Max() <= 1);

    public void CopyFrom(SudokuPuzzle other)
    {
        foreach ((int row, int col, int? val) in other.AllCellValues)
            this[row, col] = val;
    }

    /// <summary>
    /// Create puzzle from string, using 1-9 or a space to represent a blank cell.
    /// Order is top row left-to-right, then second row, and so on.
    /// </summary>
    /// <param name="input"></param>
    /// <returns><see cref="SudokuPuzzle"/> object based on the <paramref name="input"/> string</returns>
    public static SudokuPuzzle FromString(string input)
    {
        SudokuPuzzle puzzle = new();
        if (input.Length != 81)
            throw new Exception("Input string must be 81 characters long");
        foreach (((int row, int col), char c) in AllCells.Zip(input))
        {
            puzzle[row, col] = c switch
            {
                >= '1' and <= '9' => c - '0',
                ' ' => null,
                _ => throw new Exception($"Unrecognized character: {c}"),
            };
        }
        return puzzle;
    }

    private static IEnumerable<IEnumerable<(int row, int column)>> CalculateAllGroups()
    {
        for (int row = 0; row < 9; row++)
            yield return Enumerable.Range(0, 9).Select(c => (row, c));
        for (int col = 0; col < 9; col++)
            yield return Enumerable.Range(0, 9).Select(r => (r, col));
        for (int row = 0; row < 9; row += 3)
            for (int col = 0; col < 9; col += 3)
                yield return Enumerable.Range(row, 3).SelectMany(r => Enumerable.Range(col, 3).Select(c => (r, c)));
    }
}