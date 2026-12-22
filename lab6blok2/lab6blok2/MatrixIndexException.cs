using System;

namespace lab6blok2
{
    public class MatrixIndexException : ArgumentOutOfRangeException
    {
        public MatrixIndexException(int row, int col) : base("index", $"Елемента [{row}, {col}] немає в матриці") { }
    }
}
