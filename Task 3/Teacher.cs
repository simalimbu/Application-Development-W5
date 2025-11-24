public class Teacher
{
	public string Name { get; set; }

	public virtual void Teaching()
	{
		Console.WriteLine("Teacher teaches in English");
	}

	// This cannot be overridden because it is NOT virtual
	public void SalaryInfo()
	{
		Console.WriteLine("Salary information cannot be overridden.");
	}
}
