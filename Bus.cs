class Bus
{
    public byte[] memory = new byte[0x10000];

    public byte Read(ushort addr)
    {
        return memory[addr];
    }

    public void Write(ushort addr, byte value)
    {
        memory[addr] = value;
    }
}
