public abstract class ACar : ICar
{
	protected CarInfo CarInfo;

	protected ACar(CarInfo carInfo)
	{
		CarInfo = carInfo;
	}

	public virtual string GetDescription()
	{
		return $"{CarInfo.Brand}: {CarInfo.EngineType} with {CarInfo.TransmissionType}, {CarInfo.SeatsCount} seats, {CarInfo.OnboardSystem}";
	}

	public string GetBrand()
	{
		return CarInfo.Brand;
	}

	public string GetEngineType()
	{
		return CarInfo.EngineType;
	}

	public string GetTransmissionType()
	{
		return CarInfo.TransmissionType;
	}

	public int GetSeatsCount()
	{
		return CarInfo.SeatsCount;
	}

	public string GetOnboardSystem()
	{
		return CarInfo.OnboardSystem;
	}
}

public class TeslaCar : ACar, IElectric, IAutomaticTransmission
{
	public TeslaCar(CarInfo carInfo)
		: base(carInfo)
	{
	}

	public string Charge()
	{
		return "Tesla is charging";
	}

	public string ChangeGearAutomatically()
	{
		return "Tesla changes gears automatically";
	}
}

public class BmwCar : ACar, IGas, IAutomaticTransmission
{
	public BmwCar(CarInfo carInfo)
		: base(carInfo)
	{
	}

	public string Refuel()
	{
		return "BMW is refueling";
	}

	public string ChangeGearAutomatically()
	{
		return "BMW changes gears automatically";
	}
}

public class ToyotaCar : ACar, IGas, IAutomaticTransmission
{
	public ToyotaCar(CarInfo carInfo)
		: base(carInfo)
	{
	}

	public string Refuel()
	{
		return "Toyota is refueling";
	}

	public string ChangeGearAutomatically()
	{
		return "Toyota changes gears automatically";
	}
}