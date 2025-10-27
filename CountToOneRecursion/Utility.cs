namespace CountToOneRecursion
{
    internal static class Utility
    {
        /// <summary>
        /// Recursively reduces a number to one using division, increment, and conditional logic.
        /// </summary>
        /// <param name="num">The current number to reduce.</param>
        /// <param name="counter">Reference counter tracking recursive calls.</param>
        /// <returns>Returns 1 when complete.</returns>
        internal static int CountToOne(int num, ref int counter)
        {
            counter++; // Count this recursive call
            Console.WriteLine($"Step {counter}: Current number = {num}");

            // 🧱 Base Case
            if (num == 1)
                return 1;

            // ⚙️ Handle zero or negative values
            if (num <= 0)
            {
                Console.WriteLine("Zero or negative detected – converting to positive.");
                num = Math.Abs(num) + 1;
            }

            // ✳️ Experiment Zone (toggle or modify lines below to explore recursion)
            if (num % 5 == 0)              // If divisible by 5 → multiply to test recursion depth
                num *= 2;

            if (num % 2 == 0)              // Even → divide by 2 (try 3 or 4 for variation)
                return CountToOne(num / 2, ref counter);
            else                           // Odd → add 1 (try +2 or −1 for experiments)
                return CountToOne(num + 1, ref counter);
        }
    }
}

