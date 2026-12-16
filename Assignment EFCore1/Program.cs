using Assignment_EFCore1.Context;

namespace Assignment_EFCore1
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            using InventoryTrackerDBContext dbContext = new InventoryTrackerDBContext();
        }
    }
}
