public class Motorcycle : Vehicle
{
	public bool HasCarrier { get; set; }

	public override void DisplayInfo()
	{
		base.DisplayInfo(); // Reuse base class code
		Console.WriteLine($"Has Carrier: {HasCarrier}");
	}
}
