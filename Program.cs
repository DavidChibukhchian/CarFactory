CarRepository carRepository = new CarRepository("cars.json");
CarFactory carFactory = new CarFactory(carRepository);

while (true)
{
	Console.WriteLine("Enter car brand or done to stop:");

	string? input = Console.ReadLine();

	if (input == null)
	{
		continue;
	}

	if (input.ToLower() == "done")
	{
		break;
	}

	if (!Enum.TryParse(input, true, out CarType carType))
	{
		Console.WriteLine("Unknown car brand");
		Console.WriteLine();
		continue;
	}

	try
	{
		ICar car = carFactory.Create(carType);
		Console.WriteLine(car.GetDescription());
	}
	catch (Exception exception)
	{
		Console.WriteLine(exception.Message);
	}

	Console.WriteLine();
}