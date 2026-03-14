class CPU
{
    public byte A, F;
    public byte B, C;
    public byte D, E;
    public byte H, L;

    public ushort SP;
    public ushort PC;

    public ushort HL
    {
        get => (ushort)((H << 8) | L);
        set
        {
            H = (byte)(value >> 8);
            L = (byte)(value & 0xFF);
        }
    }

    public struct Flags
    {
        public bool Zero;
        public bool Subtract;
        public bool HalfCarry;
        public bool Carry;
    }

    public Bus bus;
    public Flags flags;

    public CPU(Bus bus)
    {
        this.bus = bus;
    }

    public byte FetchByte()
    {
        byte value = bus.Read(PC);
        PC++;

        return value;
    }

    public void Step()
    {
        byte opcode = FetchByte();

        switch (opcode)
        {
            case 0x00:
                break;
            case 0x01:
                byte hi = FetchByte();
                byte lo = FetchByte();

                B = hi;
                C = lo;

                break;
            case 0x02:
                ushort addr = (ushort)((B << 8) | C);
                bus.Write(addr, A);
                break;
            case 0x03:
                addr = (ushort)(((B << 8) | C) + 1);
                B = (byte)(addr >> 8);
                C = (byte)(addr & 0xFF);
                break;
            case 0x04:
                flags.HalfCarry = (B & 0x0F) == 0x0F;

                B++;
                flags.Zero = B == 0;
                flags.Subtract = false;
                break;
            default:
                Console.WriteLine(String.Format("Unknown opcode {0:X2}", opcode));
                break;
        }

        byte[] rom = File.ReadAllBytes("01-special.gb");
        Array.Copy(rom, bus.memory, rom.Length);
    }
}
