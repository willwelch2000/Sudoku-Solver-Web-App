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

    public int? this[int row, int col]
    {
        get => cellValues[row, col];
        set => cellValues[row, col] = value;
    }

    private static IEnumerable<(int row, int col)> AllCells =>
        Enumerable.Range(0, 9).SelectMany(r => Enumerable.Range(0, 9).Select(c => (r, c)));

    private IEnumerable<int?> AllValues => AllCells.Select(rc => this[rc.row, rc.col]);

    public SudokuPuzzle Clone() => new(cellValues);

    public bool IsComplete() => AllValues.All(x => x is not null) && IsValid();

    // Just checks that no group has duplicate numbers
    public bool IsValid()
    {
        throw new NotImplementedException();
    }
}