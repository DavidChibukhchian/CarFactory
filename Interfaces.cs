public interface ICar
{
	string GetDescription();
}

public interface IElectric
{
	string Charge();
}

public interface IGas
{
	string Refuel();
}

public interface IManualTransmission
{
	string ChangeGear();
}

public interface IAutomaticTransmission
{
	string ChangeGearAutomatically();
}