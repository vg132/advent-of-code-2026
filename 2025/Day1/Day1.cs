public static class Day1
{
	public static async Task Execute()
	{
		await Part1();
		await Part2();
	}

	private static async Task Part1()
	{
		//var values = await File.ReadAllLinesAsync(AppContext.BaseDirectory + @"Day1\Example.txt");
		var values = await File.ReadAllLinesAsync(AppContext.BaseDirectory + @"Day1\Input.txt");

		var currentValue = 50;
		var zero = 0;
		foreach (var value in values)
		{
			var intValue = int.Parse(value.Substring(1)) % 100;
			if (value.StartsWith("L"))
			{
				currentValue -= intValue;
			}
			else
			{
				currentValue += intValue;
			}

			if (currentValue > 99 || currentValue < 0)
			{
				currentValue = Math.Abs(100 - Math.Abs(currentValue));
			}
			if (currentValue == 0)
			{
				zero++;
			}
		}

		Console.WriteLine("*** Day 1 ***");
		Console.WriteLine($"The result for part 1 is: {zero}");
	}

	private static async Task Part2()
	{
		//var values = await File.ReadAllLinesAsync(AppContext.BaseDirectory + @"Day1\Example.txt");
		var values = await File.ReadAllLinesAsync(AppContext.BaseDirectory + @"Day1\Input.txt");

		var currentValue = 50;
		var zero = 0;
		var isOnZero = false;
		foreach (var value in values)
		{
			isOnZero = currentValue == 0;
			var intValue = int.Parse(value.Substring(1));
			zero += intValue / 100;
			intValue %= 100;
			currentValue -= value.StartsWith("L") ? -intValue : intValue;
			if (currentValue > 99 || currentValue < 0)
			{
				currentValue = Math.Abs(100 - Math.Abs(currentValue));
				if (!isOnZero)
				{
					zero++;
				}
			}
			else if (currentValue == 0)
			{
				zero++;
			}
		}

		Console.WriteLine($"The result for part 2 is: {zero}");
	}
}