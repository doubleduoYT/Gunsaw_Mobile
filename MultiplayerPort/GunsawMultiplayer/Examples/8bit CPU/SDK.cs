public static class Cpu
{
    public static void Wait(int cycles) { }

    public static void Halt() { }
}

public static class Ram
{
    public static byte Read(int address) => 0;

    public static void Write(int address, int value) { }
}

public static class Vram0
{
    public static bool Read(int address) => false;

    public static void Set(int address) { }

    public static void Clear(int address) { }

    public static void ClearAll() { }
}

public static class Vram1
{
    public static bool Read(int address) => false;

    public static void Set(int address) { }

    public static void Clear(int address) { }

    public static void ClearAll() { }
}

public static class Coord
{
    public static byte Make(int x, int y) => (byte)(((y & 7) << 4) | (x & 7));

    public static byte X(int coordinate) => (byte)(coordinate & 7);

    public static byte Y(int coordinate) => (byte)((coordinate >> 4) & 7);
}

public static class InputKeys
{
    public static byte Direction => 0;

    public static bool UpPressed => false;

    public static bool DownPressed => false;

    public static bool LeftPressed => false;

    public static bool RightPressed => false;
}

public static class Random
{
    public static byte Byte => 0;
}

public static class Pathfinder
{
    public static byte Find(byte head, byte food) => 0;
}
