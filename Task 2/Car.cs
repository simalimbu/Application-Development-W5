public class Car : Vehicle
{
	public int Seats { get; set; }

	public override void DisplayInfo()
	{
		base.DisplayInfo(); // Reuse base class code
		Console.WriteLine($"Seats: {Seats}");
	}
}
