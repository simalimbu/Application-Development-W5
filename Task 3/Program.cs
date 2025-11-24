class Program
{
	static void Main(string[] args)
	{
		// For Printer 
		Printer printer = new Printer();

		printer.Print("Hello World!");
		printer.Print(2025);
		printer.Print("Repeat this", 3);

		Console.WriteLine();


		// For Teachers 
		NepaliTeacher nepaliTeacher = new NepaliTeacher();
		nepaliTeacher.Name = "Ram";
		Console.WriteLine("Nepali Teacher: " + nepaliTeacher.Name);
		nepaliTeacher.Teaching();
		nepaliTeacher.SalaryInfo();

		Console.WriteLine();

		EnglishTeacher englishTeacher = new EnglishTeacher();
		englishTeacher.Name = "John";
		Console.WriteLine("English Teacher: " + englishTeacher.Name);
		englishTeacher.Teaching();   // Uses base class method
		englishTeacher.SalaryInfo();

		Console.ReadLine();
	}
}
