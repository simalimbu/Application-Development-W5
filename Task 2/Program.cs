class Program
{
	static void Main(string[] args)
	{
		// Car object
		Car car = new Car()
		{
			Brand = "Tesla",
			Speed = 180,
			Seats = 5
		};

		// Motorcycle object
		Motorcycle bike = new Motorcycle()
		{
			Brand = "Bullet",
			Speed = 150,
			HasCarrier = true
		};

		// Demonstrate base class methods (reusability)
		car.Start();
		car.DisplayInfo();
		car.Stop();

		Console.WriteLine();

		bike.Start();
		bike.DisplayInfo();
		bike.Stop();

		Console.ReadLine();
	}
}
