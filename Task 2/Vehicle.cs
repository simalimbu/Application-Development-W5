public class Vehicle
{
	public string Brand { get; set; }
	public int Speed { get; set; }

	public void Start()
	{
		Console.WriteLine($"{Brand} is starting...");
	}

	public void Stop()
	{
		Console.WriteLine($"{Brand} has stopped.");
	}

	// Virtual method so derived classes can override it
	public virtual void DisplayInfo()
	{
		Console.WriteLine($"Brand: {Brand}");
		Console.WriteLine($"Speed: {Speed} km/h");
	}
}
