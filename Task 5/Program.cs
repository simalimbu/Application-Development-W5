class Program
{
	static void Main(string[] args)
	{
		ElectronicsStore store = new ElectronicsStore();

		// Create devices
		Laptop laptop = new Laptop("Dell", 85000);
		Smartphone phone = new Smartphone("Samsung", 45000);

		// Add devices to store
		store.AddDevice(laptop);
		store.AddDevice(phone);

		Console.WriteLine("\n--- Showing All Device Details ---");
		store.ShowAllDeviceDetails();

		Console.ReadLine();
	}
}
