class Program
{
    public static void Main(string[] args)
    {
        Console.Out.WriteLine("Hello World");

        Bus bus = new Bus();
        CPU cpu = new CPU(bus);

        cpu.PC = 0x100;

        while (true)
        {
            cpu.Step();
        }
    }
}
