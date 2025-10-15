internal class Program
{
    private static void Main(string[] args)
    {
        int[][] arr = new int[3][];
        arr[0]=new int[] { 100,200,300,400};
        arr[1] = new int[] { 100, 200 };
        arr[2] = new int[] { 100, 200, 250 };

        for (int i = 0; i < arr.Length; i++)
        {
            for (int j = 0; j < arr[i].Length; j++)
            {
                Console.WriteLine(arr[i][j]+" ");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Enter the no. of teams");
        int teams=Convert.ToInt32 (Console.ReadLine());

        int[][] outar= new int[teams][];
        for (int i = 0; i < outar.Length; i++)
        {
            Console.WriteLine($"Enter the No: of rounds played by team {i + 1}");
            int rounds= Convert.ToInt32 (Console.ReadLine());
            outar[i] = new int[rounds];

            Console.WriteLine($"Enter the scores for each round for team {i+1}");
            for (int j = 0;j<rounds; j++)
            {
                outar[i][j] = Convert.ToInt32 (Console.ReadLine());
            }
        }
        for(int i = 0; i < outar.Length; i++)
        {
            int sum = 0;
            for (int j = 0;j < outar[i].Length; j++)
            {
               
                //Console.Write (outar[i][j]+ " ");
                sum += outar[i][j];
            }
            Console.WriteLine();
            Console.WriteLine($"Sum of team {i+1} is :  {sum}");
        }
    


    }
}