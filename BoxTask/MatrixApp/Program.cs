Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Въведете цяло положително число, което да определи големината на матрицта която ще създадем: ");

string matrixSize = Console.ReadLine();

if (!int.TryParse(matrixSize, out int n) || n <= 0)
{
    Console.WriteLine("Размера на матрицата трябва да е цяло положително число.");
    return;
}

int[,] matrix = CreateMatrix(n);
UpdateMatrixByInstructions(matrix);

while (true)
{
    Console.WriteLine("Моля изберете дейстеие от следните, като използвате номера на конкретното дрйствие:");
    Console.WriteLine(" - 1. Отпечатване матрицата на екрана.");
    Console.WriteLine(" - 2. Намиране сумата на четните и сумата на нечетните елементи на матрицата");
    Console.WriteLine(" - 3. Намиране сумата на елементите от четните редове на матрицата и сумата на елементите от нечетните колони");
    Console.WriteLine(" - 4. Излизане от програмата.");
    string input = Console.ReadLine();

    switch (input)
    {
        case "1":
            PrintMatrix(matrix);
            break;
        case "2":
            (int even, int odd) = CalculateEvenAndOddElementsSum(matrix);
            Console.WriteLine($"Сумата на четните елементи е: {even}");
            Console.WriteLine($"Сумата на нечетните елементи е: {odd}");
            break;
        case "3":
            Console.WriteLine($"Сумата на елементите от четните редове е: {CalculateEvenRowsElemntsSum(matrix)}");
            Console.WriteLine($"Сумата на елементите от нечетните колони е: {CalculateOddColsElemntsSum(matrix)}");
            break;

        case "4":
            return;
    }
}


static void UpdateMatrixByInstructions(int[,] matrix)
{
    using (StreamReader sr = new StreamReader("../../../assets/instructions.txt"))
    {
        string line = sr.ReadLine();

        while (line != null)
        {
            string[] input = line.Split('\t');

            int row = int.Parse(input[0]);
            int col = int.Parse(input[1]);
            int val = int.Parse(input[2]);

            if (ValidateIndexes(row, col, matrix))
            {
                matrix[row, col] = val;
            }

            line = sr.ReadLine();
        }
    }
}

static int CalculateEvenRowsElemntsSum(int[,] matrix)
{
    int sum = 0;

    for (int i = 1; i < matrix.GetLength(0); i+=2)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            sum += matrix[i, j];
        }
    }

    return sum;
}

static int CalculateOddColsElemntsSum(int[,] matrix)
{
    int sum = 0;

    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j+=2)
        {
            sum += matrix[i, j];
        }
    }

    return sum;
}

static (int evenSum, int oddSum) CalculateEvenAndOddElementsSum(int[,] matrix)
{
    int evenSum = 0;
    int oddSum = 0;

    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (matrix[i, j] % 2 == 0)
            {
                evenSum += matrix[i, j];
            }
            else
            {
                oddSum += matrix[i, j];
            }
        }
    }

    return (evenSum, oddSum);
}

static int[,] CreateMatrix(int size)
{
    int[,] result = new int[size, size];

    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            result[i, j] = -1;
        }
    }

    return result;
}

static void PrintMatrix (int[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            Console.Write(matrix[i, j] + " ");
        }

        Console.WriteLine();
    }
}

static bool ValidateIndexes(int row, int col, int[,] matrix) => 
    (row >= 0 && row < matrix.GetLength(0)) && (col >= 0 && col < matrix.GetLength(1));
