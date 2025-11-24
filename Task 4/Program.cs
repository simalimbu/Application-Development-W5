class Program
{
	static void Main(string[] args)
	{
		Vehicle car = new Car();
		Vehicle bike = new Bike();

		// Car actions
		car.Display();
		car.StartEngine();
		car.StopEngine();

		Console.WriteLine();

		// Bike actions
		bike.Display();
		bike.StartEngine();
		bike.StopEngine();

		Console.ReadLine();
	}
}
