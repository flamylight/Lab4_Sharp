

class Program
{
    delegate int[] RowSumDelegate(int[,] matrix);
    
    static void Main()
    {
        RowSumDelegate rowSum = matrix =>
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] result = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                int sum = 0;
                for (int j = 0; j < cols; j++)
                {
                    sum += matrix[i, j];
                }

                result[i] = sum;
            }

            return result;
        };
        
        //Test
        int[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
        int[] sums = rowSum(matrix);

        foreach (int sum in sums)
        {
            Console.WriteLine(sum);
        }
    }
}