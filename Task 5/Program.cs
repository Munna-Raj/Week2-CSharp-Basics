
class Program
{
    static void Main(string[] args)
    {
        // Step 1: Birth of date
        DateTime birthDate = new DateTime(2005, 11, 17); // Correct year

        // Step 2: Current date and time
        DateTime currentDate = DateTime.Now;

        // Step 3: Calculate age using TimeSpan
        TimeSpan ageSpan = currentDate - birthDate;
        int ageInYears = (int)(ageSpan.TotalDays / 365.25); // Approximate age

        // Step 4: Print birthdate, current date, and age
        Console.WriteLine("Birthdate: " + birthDate.ToString("dd MMM yyyy"));
        Console.WriteLine("Current Date: " + currentDate.ToString("dd MMM yyyy"));
        Console.WriteLine("Age: " + ageInYears + " years");

        // Step 5: Add 10 days to birthdate
        DateTime birthDatePlus10 = birthDate.AddDays(10);
        Console.WriteLine("Birthdate + 10 days: " + birthDatePlus10.ToString("dd MMM yyyy"));
    }
}
