using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[Flags]
public enum AllocationType
{
    Commit = 0x1000,
    Reserve = 0x2000,
    Decommit = 0x4000,
    Release = 0x8000,
    Reset = 0x80000,
    Physical = 0x400000,
    TopDown = 0x100000,
    WriteWatch = 0x200000,
    LargePages = 0x20000000
}

[Flags]
public enum MemoryProtection
{
    Execute = 0x10,
    ExecuteRead = 0x20,
    ExecuteReadWrite = 0x40,
    ExecuteWriteCopy = 0x80,
    NoAccess = 0x01,
    ReadOnly = 0x02,
    ReadWrite = 0x04,
    WriteCopy = 0x08,
    GuardModifierflag = 0x100,
    NoCacheModifierflag = 0x200,
    WriteCombineModifierflag = 0x400
}

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public unsafe partial struct Arena
{
    public const uint COMMIT_SIZE = 1 << 14; // 16_384
    public const byte BIT_SHIFT   = 14;

    public Arena * Previous;
    public Arena * Current;
    public byte * Base;
    public ulong Position;
    public ulong Commited;
    public ulong Size;

    [SkipLocalsInit]
    public static Arena * Init()
    {
        //const uint size = 4096; // One page
        const uint megabyte = 1024 * 1024; // 1 mb
        const ulong gig = megabyte * 1024; // 1gb

        const ulong allocsize = 1 * gig;

        const ulong commited = COMMIT_SIZE * 16;

        var memory = Reserve(allocsize);
        Commit(memory, commited);

        if((IntPtr)memory == IntPtr.Zero)
        {
            return null;
        }

        *(Arena*)memory = new Arena()
        {
            Previous = (Arena*)0,
            Current = (Arena*)memory,
            Base = (byte*)memory + sizeof(Arena),
            Position = 0,
            Size = allocsize,
            //Size = unchecked((ulong)(size - sizeof(Arena))),
            Commited = commited
        };
        
        return (Arena*)memory;
    }

    public static void Alloc(Arena * arena, ulong size)
    {
        arena->Position += size;

        if(arena->Position > arena->Commited)
        {
            var allocated = arena->Position - arena->Commited;
            var pages = (allocated >> BIT_SHIFT) + 1;

            Commit(arena, COMMIT_SIZE * pages);
        }
    }

    public static void * Reserve(ulong size)
    {
        return VirtualAlloc((void*)0, size, AllocationType.Reserve, MemoryProtection.ReadWrite);
    }

    public static void Commit(Arena * arena, ulong size)
    {
        var basePtr = arena->Base + arena->Commited;
        var commit  = VirtualAlloc(basePtr, size, AllocationType.Commit, MemoryProtection.ReadWrite);

        arena->Commited += size;
    }

    public static void Commit(void * address, ulong size)
    {
        var commit = VirtualAlloc(address, size, AllocationType.Commit, MemoryProtection.ReadWrite);
    }

    [LibraryImport("kernel32.dll", SetLastError = true)]
    public static partial void * VirtualAlloc(void * lpAddress, ulong dwSize, AllocationType lAllocationType, MemoryProtection flProtect);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool VirtualFree(IntPtr lpAddress, uint dwSize, AllocationType dwFreeType);

    [LibraryImport("QCall", EntryPoint = "Buffer_MemMove")]
    public static unsafe partial void MemmoveInternal(byte* dest, byte* src, nuint len);
}


