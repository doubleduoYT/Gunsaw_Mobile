public static class Bitmask
{
    public static void Main()
    {
        bool i = true;
        bool j = false;
        bool k = true;
        bool l = true;
        bool m = false;
        bool n = false;
        bool o = true;
        bool p = false;

        byte packed = 0;

        if (i) packed = packed | (1 << 0);
        if (j) packed = packed | (1 << 1);
        if (k) packed = packed | (1 << 2);
        if (l) packed = packed | (1 << 3);
        if (m) packed = packed | (1 << 4);
        if (n) packed = packed | (1 << 5);
        if (o) packed = packed | (1 << 6);
        if (p) packed = packed | (1 << 7);

        bool q = (packed & (1 << 0)) != 0;
        bool r = (packed & (1 << 1)) != 0;
        bool s = (packed & (1 << 2)) != 0;
        bool t = (packed & (1 << 3)) != 0;
        bool u = (packed & (1 << 4)) != 0;
        bool v = (packed & (1 << 5)) != 0;
        bool w = (packed & (1 << 6)) != 0;
        bool x = (packed & (1 << 7)) != 0;

        if (q) Vram0.Set(Coord.Make(0,0));
        if (r) Vram0.Set(Coord.Make(1,0));
        if (s) Vram0.Set(Coord.Make(2,0));
        if (t) Vram0.Set(Coord.Make(3,0));
        if (u) Vram0.Set(Coord.Make(4,0));
        if (v) Vram0.Set(Coord.Make(5,0));
        if (w) Vram0.Set(Coord.Make(6,0));
        if (x) Vram0.Set(Coord.Make(7,0));

        Cpu.Halt();
    }
}
