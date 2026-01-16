namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            uint sizeCol = 3;
            uint sizeRow = 3;
            myMatrix matrix1 = new myMatrix(sizeCol, sizeRow);

            Console.WriteLine("matrix1: ");
            matrix1.Print();
            Console.WriteLine($"Min num in matrix: {matrix1.Min()}");
            Console.WriteLine($"Max num in matrix: {matrix1.Max()}");

            MenuNext.NextClr();

            matrix1 *= 3;
            Console.WriteLine("matrix1 * 3");
            matrix1.Print();

            MenuNext.NextClr();

            matrix1 = new myMatrix(sizeCol, sizeRow);
            myMatrix matrix2 = new myMatrix(sizeCol, sizeRow);
            myMatrix matrix3 = matrix1 * matrix2;

            Console.WriteLine("matrix1: ");
            matrix1.Print();
            Console.WriteLine("matrix2: ");
            matrix2.Print();
            Console.WriteLine("matrix1 * matrix2: ");
            matrix3.Print();

            MenuNext.NextClr();

            myMatrix matrix4 = matrix1.Transpose();
            Console.WriteLine("matrix1: ");
            matrix1.Print();
            Console.WriteLine("matrix1 transpose: ");
            matrix4.Print();
        }
    }
}