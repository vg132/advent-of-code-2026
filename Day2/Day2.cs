namespace advent_of_code_2026.Day2;

public static class Day2
{
	public static async Task Execute()
	{
		Console.WriteLine("*** Day 2 ***");
		await Part1();
		await Part2();
	}

	public static async Task Part1()
	{
		var destinations = await File.ReadAllTextAsync(AppContext.BaseDirectory + @"Day2\Input.txt");
		//var destinations = await File.ReadAllTextAsync(AppContext.BaseDirectory + @"Day2\Example.txt");
		int totalDistance = CalculateDistance(destinations);
		Console.WriteLine($"Part 1: total distance: {totalDistance}");
	}

	public static async Task Part2()
	{
		var destinations = await File.ReadAllTextAsync(AppContext.BaseDirectory + @"Day2\Input.txt");
		//var destinations = await File.ReadAllTextAsync(AppContext.BaseDirectory + @"Day2\Example.txt");
		var newDestinations = "";

		var stops = "oygbvr".Reverse();
		foreach (var stop in stops)
		{
			newDestinations += new string(Enumerable.Repeat(stop, destinations.Count(item => item == stop)).ToArray());
		}
		int totalDistance = CalculateDistance(newDestinations);
		Console.WriteLine($"Part 2: total distance: {totalDistance}");
	}

	private static int CalculateDistance(string destinations)
	{
		var track = "roygbv";

		var totalDistance = 0;
		var currentIndex = 0;
		foreach (var stop in destinations)
		{
			var stopIndex = track.IndexOf(stop);
			if (stopIndex == currentIndex)
			{
				totalDistance += track.Length;
			}
			else if (stopIndex > currentIndex)
			{
				totalDistance += stopIndex - currentIndex;
			}
			else if (stopIndex < currentIndex)
			{
				totalDistance += track.Length - currentIndex;
				totalDistance += stopIndex;
			}
			currentIndex = stopIndex;
		}

		return totalDistance;
	}
}