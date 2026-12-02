public static class Day1
{
	public static async Task Execute()
	{
		var values = (await File.ReadAllLinesAsync(AppContext.BaseDirectory + @"Day1\Input.txt"))
			.Select(int.Parse)
			.GroupBy(item => item)
			.OrderByDescending(item => item.Count())
			.Select(item => item.First())
			.ToList();
		Console.WriteLine("*** Day 1 ***");
		Console.WriteLine($"The result for part 1 is: {values.Take(3).Aggregate((a, b) => a * b)}");
		Console.WriteLine($"The result for part 2 is: {values.Skip(values.Count() - 3).Aggregate((a, b) => a * b)}");
	}
}