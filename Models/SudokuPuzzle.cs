namespace SudokuSolverWebApp.Models;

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

    public int? this[int row, int column]
    {
        get => cellValues[row, column];
        set => cellValues[row, column] = value;
    }

    public static IEnumerable<(int row, int column)> AllCells { get; } =
        Enumerable.Range(0, 9).SelectMany(r => Enumerable.Range(0, 9).Select(c => (r, c)));

    /// <summary>
    /// Array of groups, where each group is a 9-array of row/column combinations
    /// </summary>
    public static (int row, int column)[][] AllGroups { get; } = [.. CalculateAllGroups().Select(grp => grp.ToArray())];

    public IEnumerable<(int row, int column, int? value)> AllCellValues => 
        AllCells.Select(rc => (rc.row, rc.column, this[rc.row, rc.column]));

    public SudokuPuzzle Clone() => new(cellValues);

    public bool IsComplete() => AllCellValues.All(x => x.value is not null) && IsValid();

    // Just checks that no group has duplicate numbers
    public bool IsValid() => AllGroups.Any(group => 
        group.Select(cell => this[cell.row, cell.column]).OfType<int>()
            .GroupBy(val => val).Select(x => x.Count()).DefaultIfEmpty(0).Max() <= 1);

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