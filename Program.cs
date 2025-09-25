int seconds = 123456;
int secondsPerDay = 24 * 60 * 60;

double totalDays = seconds / (double)secondsPerDay; //Get total amount of days
int remainder = seconds % secondsPerDay; //Remove days from total seconds

int totalHours = remainder / 3600; //Get hours from remaining seconds
remainder %= 3600; //Remove hours from total seconds

int totalMinutes = remainder / 60; //Get minutes from remaining seconds
int totalSeconds = remainder % 60; //Remove minutes from total seconds, left with remaining seconds

Console.WriteLine($"Input: {seconds}");
Console.WriteLine($"Seconds: {totalSeconds}");
Console.WriteLine($"Minutes: {totalMinutes}");
Console.WriteLine($"Hours: {totalHours}");
Console.WriteLine($"Total days: {(int)totalDays}");
Console.WriteLine($"Formated: {(int)totalDays}:{totalHours}:{totalMinutes}:{totalSeconds}");
Console.WriteLine($"So in total that is: {totalDays} Days.");