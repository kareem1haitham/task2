class Program
{
    static void Main()
    {
        //كل نقطه ف التاسك انا فاهمه جدا وعملت سيرش كتير ومعتمدش علي الذكاء الاصطناعي كليا 
        List<double> numbers = new List<double>();
        bool checkToContinue = false;

        while (!checkToContinue)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean of the numbers");
            Console.WriteLine("S - Display the smallest number");
            Console.WriteLine("L - Display the largest number");
            Console.WriteLine("F - Find a number");
            Console.WriteLine("C - Clear the whole list");
            Console.WriteLine("ASC - Sort List ASC");
            Console.WriteLine("DESC - Sort List DESC");
            Console.WriteLine("SWAP- To swab a two number");
            Console.WriteLine("Q - Quit");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine().ToUpper();

            switch (choice)
            {
                case "P":
                    Console.Write("List of Numbers: ");
                    foreach (var n in numbers)
                    {
                        Console.Write(n + " ");
                    }
                    Console.WriteLine();
                    break;

                case "A":
                    Console.Write("Please enter a number: ");
                    double number = Convert.ToDouble(Console.ReadLine());
                    //i'm Don't use Dublicate
                    if (numbers.Contains(number))

                        Console.WriteLine("This number is already in the list. Don't write it again.");

                    else

                        numbers.Add(number);

                    break;

                case "M":
                    if (numbers.Count > 0)
                    {
                        double sum = 0;
                        foreach (double num in numbers)
                            sum += num;

                        double avg = sum / numbers.Count;
                        Console.WriteLine($"Average: {avg}");
                    }
                    else
                        Console.WriteLine("List is empty!");
                    break;

                case "S":
                    if (numbers.Count > 0)
                    {
                        double min = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] < min)
                                min = numbers[i];
                        }
                        Console.WriteLine($"Smallest number: {min}");

                    }
                    else
                        Console.WriteLine("List is empty!");
                    break;

                case "L":
                    if (numbers.Count > 0)
                    {
                        double max = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] > max)
                                max = numbers[i];
                        }
                        Console.WriteLine($"Largest number: {max}");

                    }
                    else
                        Console.WriteLine("List is empty!");
                    break;

                case "F":
                    Console.Write("Enter number to find: ");
                    double numFind = Convert.ToDouble(Console.ReadLine());

                    int index = numbers.IndexOf(numFind);
                    if (index != -1)
                        Console.WriteLine($"Number found at index: {index}");
                    else
                        Console.WriteLine("Number not found in the list!");
                    break;

                case "C":
                    numbers.Clear();
                    Console.WriteLine("List cleared.");
                    break;

                case "ASC":
                    for (int i = 0; i < numbers.Count - 1; i++)
                    {
                        for (int j = 0; j < numbers.Count - i - 1; j++)
                        {
                            if (numbers[j] > numbers[j + 1])
                            {

                                double temp = numbers[j];
                                numbers[j] = numbers[j + 1];
                                numbers[j + 1] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List sorted  ASC");


                    break;

                case "DESC":
                    for (int i = 0; i < numbers.Count - 1; i++)
                    {
                        for (int j = 0; j < numbers.Count - i - 1; j++)
                        {
                            if (numbers[j] < numbers[j + 1])
                            {
                                double temp = numbers[j];
                                numbers[j] = numbers[j + 1];
                                numbers[j + 1] = temp;
                            }
                        }
                    }
                    Console.WriteLine("List sorted DESC");
                    break;
                case "SWAP":
                    Console.Write("Enter first index: ");
                    int index1 = int.Parse(Console.ReadLine());

                    Console.Write("Enter second index: ");
                    int index2 = int.Parse(Console.ReadLine());

                    if (index1 >= 0 && index1 < numbers.Count &&
                        index2 >= 0 && index2 < numbers.Count)
                    {
                        double temp = numbers[index1];
                        numbers[index1] = numbers[index2];
                        numbers[index2] = temp;

                        Console.WriteLine($"Swapped index {index1} with index {index2}.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid indexes!");
                    }
                    break;
                case "Q":
                    checkToContinue = true;
                    Console.WriteLine("Thes is End");
                    break;
                default:
                    Console.WriteLine("Invalid choice, try again.");
                    break;
            }
        }
    }
}
