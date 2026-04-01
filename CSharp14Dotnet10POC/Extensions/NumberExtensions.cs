namespace CSharp14Dotnet10POC;

public static class NumberExtensions
{
    extension(List<int> numbers)
    {
        public int Sum()
        {
            return numbers.Count == 0 ? 0 : numbers.Aggregate((a, b) => a + b);
        }

        public double Average()
        {
            return numbers.Count == 0 ? 0 : (double)numbers.Sum() / numbers.Count;
        }

        public int Max()
        {
            return numbers.Count == 0 ? 0 : numbers.OrderByDescending(x => x).First();
        }

        // Property example
        public bool IsEvenCount
        {
            get => numbers.Count % 2 == 0;
        }

        public int SecondLargest()
        {
            if (numbers.Count < 2)
                return 0;

            return numbers
                .OrderByDescending(x => x)
                .Distinct()
                .Skip(1)
                .First();
        }
    }
}
