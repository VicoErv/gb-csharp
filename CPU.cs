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

    private void LDR16N16(string which)
    {
        byte lo = FetchByte();
        byte hi = FetchByte();

        switch (which)
        {
            case "BC":
                B = hi;
                C = lo;
                break;
            case "DE":
                D = hi;
                E = lo;
                break;
        }
    }

    private void LD_R16_A(string which)
    {
        ushort addr = 0;

        switch (which)
        {
            case "BC":
                addr = (ushort)((B << 8) | C);
                break;
            case "DE":
                addr = (ushort)((D << 8) | E);
                break;
        }

        bus.Write(addr, A);
    }

    public void Step()
    {
        byte opcode = FetchByte();

        switch (opcode)
        {
            case 0x00: // NOP
                break;
            case 0x01: // LD BC, n16
                LDR16N16("BC");
                break;
            case 0x02: // LD [BC], A
                LD_R16_A("BC");
                break;
            case 0x03: // INC BC
                ushort addr = (ushort)(((B << 8) | C) + 1);
                B = (byte)(addr >> 8);
                C = (byte)(addr & 0xFF);
                break;
            case 0x04: // INC B
                flags.HalfCarry = (B & 0x0F) == 0x0F;

                B++;
                flags.Zero = B == 0;
                flags.Subtract = false;
                break;
            case 0x05: // DEC B
                flags.HalfCarry = (B & 0x0F) == 0x00;

                B--;
                flags.Zero = B == 0;
                flags.Subtract = true;
                break;
            case 0x06: // LD B, n8
                byte n8 = FetchByte();
                B = n8;
                break;
            case 0x07: // RLCA
                byte bit7 = (byte)((A >> 7) & 1);
                byte result = (byte)(((A << 1) | bit7) & 0xFF);

                flags.Zero = false;
                flags.Subtract = false;
                flags.HalfCarry = false;
                flags.Carry = result == 1;
                break;
            case 0x08: // LD [a16], SP
                byte lo = FetchByte();
                byte hi = FetchByte();
                addr = (ushort)((hi << 8) | lo);

                bus.Write(addr, (byte)(SP & 0xFF));
                bus.Write((ushort)(addr + 1), (byte)(SP >> 8));
                break;
            case 0x09: // ADD HL, BC
                ushort BC = (ushort)((B << 8) | C);
                ushort sum = (ushort)(HL + BC);

                flags.Subtract = false;
                flags.HalfCarry = ((HL & 0x0FFF) + (BC & 0x0FFF)) > 0x0FFF;
                flags.Carry = HL + BC > 0xFFFF;

                HL = sum;
                break;
            case 0x0A: // LD A, [BC]
                BC = (ushort)((B << 8) | C);
                A = bus.Read(BC);

                break;
            case 0x0B: // DEC BC
                BC = (ushort)((B << 8) | C);
                BC--;
                B = (byte)(BC >> 8);
                C = (byte)BC;
                break;
            case 0x0C: // INC C
                flags.HalfCarry = (C & 0x0F) == 0x0F;
                C++;

                flags.Zero = C == 0;
                flags.Subtract = false;
                break;
            case 0x0D: // DEC C
                flags.HalfCarry = (C & 0x0F) == 0x00;

                C--;
                flags.Zero = C == 0;
                flags.Subtract = true;
                break;
            case 0x0E: // LD C, n8
                n8 = FetchByte();
                C = n8;

                break;
            case 0x0F: // RRCA
                byte bit0 = (byte)(A & 1);
                A = (byte)((A >> 1) | (bit0 << 7));

                flags.Zero = false;
                flags.Subtract = false;
                flags.HalfCarry = false;
                flags.Carry = bit0 == 1;
                break;
            case 0x10: // STOP n8
                break;
            case 0x11:
                LDR16N16("DE");
                break;
            case 0x12:
                LD_R16_A("DE");
                break;
            default:
                Console.WriteLine(String.Format("Unknown opcode {0:X2}", opcode));
                break;
        }

        byte[] rom = File.ReadAllBytes("01-special.gb");
        Array.Copy(rom, bus.memory, rom.Length);
    }
}
