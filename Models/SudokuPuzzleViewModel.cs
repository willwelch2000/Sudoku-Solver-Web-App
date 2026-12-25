namespace SudokuSolverWebApp.Models;

public class SudokuPuzzleViewModel
{
    private readonly string[,] cellValues;

    public SudokuPuzzleViewModel()
    {
        cellValues = new string[9,9];
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 9; j++)
                cellValues[i,j] = "";
    }

    public string this[int row, int col]
    {
        get => cellValues[row, col];
        set => cellValues[row, col] = value;
    }
}