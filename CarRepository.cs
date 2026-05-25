using System.Text.Json;

public class CarRepository
{
	private readonly Dictionary<string, CarInfo> _cars;

	public CarRepository(string filePath)
	{
		string json = File.ReadAllText(filePath);

		Dictionary<string, CarInfo>? cars = JsonSerializer.Deserialize<Dictionary<string, CarInfo>>(
			json,
			new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			}
		);

		if (cars == null)
		{
			throw new Exception("Cars data was not loaded");
		}

		_cars = cars;
	}

	public CarInfo GetCarInfo(CarType carType)
	{
		string key = carType.ToString();

		if (!_cars.ContainsKey(key))
		{
			throw new ArgumentException("Car info was not found in json file");
		}

		return _cars[key];
	}
}