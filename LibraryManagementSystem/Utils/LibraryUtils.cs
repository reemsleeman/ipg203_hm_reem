public static class LibraryUtils
{
    public static double CalculateFine(int overdueDays)
    {
        const double FinePerDay = 0.5;
        return overdueDays * FinePerDay;
    }
}
