public class CarFactory
{
	private readonly CarRepository _carRepository;

	public CarFactory(CarRepository carRepository)
	{
		_carRepository = carRepository;
	}

	public ICar Create(CarType carType)
	{
		CarInfo carInfo = _carRepository.GetCarInfo(carType);

		switch (carType)
		{
			case CarType.Tesla:
				return new TeslaCar(carInfo);

			case CarType.BMW:
				return new BmwCar(carInfo);

			case CarType.Toyota:
				return new ToyotaCar(carInfo);

			default:
				throw new ArgumentException("Unknown car type");
		}
	}
}