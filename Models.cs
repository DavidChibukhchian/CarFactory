public enum CarType
{
	Tesla,
	BMW,
	Toyota
}

public class CarInfo
{
	public string Brand { get; set; } = "";
	public string EngineType { get; set; } = "";
	public string TransmissionType { get; set; } = "";
	public int SeatsCount { get; set; }
	public string OnboardSystem { get; set; } = "";
}