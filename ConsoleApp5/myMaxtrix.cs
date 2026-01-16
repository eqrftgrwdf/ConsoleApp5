using System;

namespace ConsoleApp1
{
    internal class myMatrix
    {
        int[,] _matrix;
        uint _sizeCol;
        uint _sizeRow;

        public myMatrix(uint sizeCol, uint sizeRow)
        {
            _sizeCol = sizeCol;
            _sizeRow = sizeRow;
            _matrix = new int[sizeCol, sizeRow];
            Random ran = new Random();
            for (int i = 0; i < sizeCol; i++)
            {
                for (int j = 0; j < sizeRow; j++)
                {
                    _matrix[i, j] = ran.Next(10, 99);
                }
            }
        }
        public void Print()
        {
            Console.Write("\n   ");
            for (int i = 0; i < _sizeCol; i++)
            {
                for (int j = 0; j < _sizeRow; j++)
                {
                    Console.Write($"{_matrix[i, j]} ");
                }
                Console.Write("\n   ");
            }
            Console.WriteLine();
        }
        public int Min()
        {
            int min = _matrix[0, 0];
            for (int i = 0; i < _sizeCol; i++)
            {
                for (int j = 0; j < _sizeRow; j++)
                {
                    if (_matrix[i, j] < min) min = _matrix[i, j];
                }
            }
            return min;
        }
        public int Max()
        {
            int max = _matrix[0, 0];
            for (int i = 0; i < _sizeCol; i++)
            {
                for (int j = 0; j < _sizeRow; j++)
                {
                    if (_matrix[i, j] > max) max = _matrix[i, j];
                }
            }
            return max;
        }
        public myMatrix Transpose()
        {
            myMatrix tempMatrix = new myMatrix(_sizeRow, _sizeCol);

            for (int i = 0; i < _sizeCol; i++)
            {
                for (int j = 0; j < _sizeRow; j++)
                {
                    tempMatrix._matrix[j, i] = _matrix[i, j];
                }
            }
            return tempMatrix;
        }
        public static myMatrix operator *(myMatrix left, int right)
        {
            myMatrix tempMatrix = new myMatrix(left._sizeRow, left._sizeCol);

            for (int i = 0; i < tempMatrix._sizeCol; i++)
            {
                for (int j = 0; j < tempMatrix._sizeRow; j++)
                {
                    tempMatrix._matrix[i, j] = left._matrix[i, j];
                }
            }

            for (int i = 0; i < tempMatrix._sizeCol; i++)
            {
                for (int j = 0; j < tempMatrix._sizeRow; j++)
                {
                    tempMatrix._matrix[i, j] *= right;
                }
            }
            return tempMatrix;
        }
        public static myMatrix operator *(myMatrix left, myMatrix right)
        {
            if (left._sizeCol != 3 || left._sizeRow != 3) throw new ArgumentOutOfRangeException("the left matrix is ​​not 3x3");
            if (right._sizeCol != 3 || right._sizeRow != 3) throw new ArgumentOutOfRangeException("the right matrix is ​​not 3x3");

            myMatrix tempMatrix = new myMatrix(3, 3);
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    tempMatrix._matrix[i, j] = 0;
                    for (int k = 0; k < 3; k++)
                    {
                        tempMatrix._matrix[i, j] += left._matrix[i, k] * right._matrix[k, j];
                    }
                }
            }
            return tempMatrix;
        }
    }
    public class MenuNext()
    {
        public static void NextClr()
        {
            Console.Write("\n> ");
            Console.ReadKey();
            Console.Clear();
        }
    }
}