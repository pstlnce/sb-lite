using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct StringBuilderLite
{
    public Arena * Arena;
    public StringBuilderLite * Next;
    //public char * Chars;
    public char * Current;
    public long SpaceLeft;
    //public ulong Length;
    public ulong Capacity;

#if DEBUG
    //public char* Base;
    //public long Ll;
#endif

    //[SkipLocalsInit]
    //public static StringBuilderLite * New(Arena * arena)
    //{
    //    StringBuilderLite* sb = unchecked((StringBuilderLite*)((ulong)(arena->Base + 7) & (ulong)~7));

    //    const ulong initialCapacity = 4096;

    //    var alignedSbSize = (ulong)sb - (ulong)arena->Base;
    //    alignedSbSize += (uint)sizeof(StringBuilderLite);

    //    alignedSbSize += (ulong)(sb + 1) & 1; // align for Chars

    //    global::Arena.Alloc(arena, alignedSbSize + initialCapacity * sizeof(char));

    //    sb->Arena = arena;
    //    sb->Next = (StringBuilderLite*)0;

    //    byte* basePtr = (byte*)(sb + 1);
    //    basePtr += (ulong)basePtr & 1;

    //    sb->Chars = (char*)basePtr;
    //    //sb->Capacity = initialCapacity;

    //    return sb;
    //}

    [SkipLocalsInit]
    public static StringBuilderLite* New(Arena* arena)
    {
        StringBuilderLite* sb = unchecked((StringBuilderLite*)((ulong)(arena->Base + 7) & (ulong)~7));

        const ulong initialCapacity = 4096;

        var alignedSbSize = (ulong)sb - (ulong)arena->Base;
        alignedSbSize += (uint)sizeof(StringBuilderLite);

        alignedSbSize += (ulong)(sb + 1) & 1; // align for Chars

        global::Arena.Alloc(arena, alignedSbSize + initialCapacity * sizeof(char));

        sb->Arena = arena;
        sb->Next = (StringBuilderLite*)0;

        byte* basePtr = (byte*)(sb + 1);
        basePtr += (ulong)basePtr & 1;

        // for safety
        //basePtr += 32;

#if DEBUG
        //sb->Base = (char*)basePtr;
#endif

        sb->Current = (char*)basePtr;
        sb->Capacity = initialCapacity - 32;
        sb->SpaceLeft = unchecked((long)initialCapacity - 32);

        return sb;
    }

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static void Clear(StringBuilderLite * sb)
    //{
    //    //sb->Arena->Position -= sb->Length * sizeof(char);
    //    sb->Length = 0;
    //}

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Clear(StringBuilderLite* sb)
    {
        //sb->Arena->Position -= sb->Length * sizeof(char);

        var spaceTaken = sb->Capacity - (ulong)sb->SpaceLeft;
        sb->SpaceLeft = unchecked((long)sb->Capacity);
        sb->Current -= (spaceTaken >> 1);
    }

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static void Append(StringBuilderLite* sb, string f)
    //{
    //    var length = f.Length;

    //    if (length == 0) return;

    //    char* destination = sb->Chars + sb->Length;
    //    sb->Length += unchecked((uint)length);

    //    EnsureMemory(sb, unchecked((ulong)length));

    //    if(Avx2.IsSupported && length >= 16)
    //    {
    //        const int charsInBatch = 16;
    //        const int remainderMask = 15;

    //        byte *dest = (byte*)destination;

    //        fixed (char* sourceBegin = f)
    //        {
    //            //var source = sourceBegin;

    //            byte *src  = (byte*)sourceBegin;
    //            var bytes  = length * 2; // 2 - sizeof(char)

    //            switch (0x20 - unchecked((ulong)dest & 0x1f))
    //            {
    //                //case 4: dest[3] = src[3]; goto case 3;
    //                //case 3: dest[2] = src[2]; goto case 2;
    //                case 2: dest[1] = src[1]; goto case 1;
    //                case 1: dest[0] = src[0]; break;
    //                case 0: break;
    //                case <= 16:
    //                    Avx2.Store(dest, Avx2.LoadVector128(src));
    //                    break;
    //                default:
    //                    Avx2.Store(dest, Avx2.LoadVector256(src));
    //                    break;
    //            }

    //            /*if (unchecked((ulong)dest & 0x1f) != 0)
    //            {
    //                Avx2.Store(dest, Avx2.LoadVector256(src));
    //            }*/

    //            //var ffkgjfdghfghjghjgh = unchecked((ulong)dest & 0x1f);
    //            //var fgjfkgjfgkjgkjhkjh = 0x20 - unchecked((ulong)dest & 0x1f);

    //            // alignment
    //            bytes -= 0x20 - unchecked((int)((ulong)dest & 0x1f));
    //            src   += 0x20 - unchecked((ulong)dest & 0x1f);
    //            dest  += 0x20 - unchecked((ulong)dest & 0x1f);

    //            var batchsCount = bytes >> 5;

    //            //var batchsCount = length >> 4;
    //            //var remainder = length & remainderMask;

    //            //var isSourcAligned = unchecked((nint)src & 0x1f) == 0;

    //            switch(batchsCount & 7)
    //            {
    //                case 6:
    //                    Avx2.StoreAligned(dest, Avx2.LoadVector256(src));
    //                    src += 32;
    //                    dest += 32;
    //                    goto case 5;

    //                case 5:
    //                    Avx2.StoreAligned(dest, Avx2.LoadVector256(src));
    //                    src += 32;
    //                    dest += 32;
    //                    goto case 4;

    //                case 4:
    //                    Avx2.StoreAligned(dest, Avx2.LoadVector256(src));
    //                    src += 32;
    //                    dest += 32;
    //                    goto case 3;

    //                case 3:
    //                    Avx2.StoreAligned(dest, Avx2.LoadVector256(src));
    //                    src += 32;
    //                    dest += 32;
    //                    goto case 2;
    //                case 2:
    //                    Avx2.StoreAligned(dest, Avx2.LoadVector256(src));
    //                    src += 32;
    //                    dest += 32;
    //                    goto case 1;
    //                case 1:
    //                    Avx2.StoreAligned(dest, Avx2.LoadVector256(src));
    //                    src += 32;
    //                    dest += 32;
    //                    break;
    //            }

    //            for (var i = batchsCount & 7; i != batchsCount; i += 8)
    //            {
    //                Avx2.StoreAligned(dest, Avx2.LoadVector256(src));

    //                Avx2.StoreAligned(dest + 32, Avx2.LoadVector256(src + 32));

    //                Avx2.StoreAligned(dest + 64, Avx2.LoadVector256(src + 64));

    //                Avx2.StoreAligned(dest + 96, Avx2.LoadVector256(src + 96));


    //                Avx2.StoreAligned(dest + 128, Avx2.LoadVector256(src + 128));

    //                Avx2.StoreAligned(dest + 160, Avx2.LoadVector256(src + 160));

    //                Avx2.StoreAligned(dest + 192, Avx2.LoadVector256(src + 192));

    //                Avx2.StoreAligned(dest + 224, Avx2.LoadVector256(src + 224));

    //                src += 256;
    //                dest += 256;

    //                //source += charsInBatch;
    //                //destination += charsInBatch;
    //            }

    //            //bytes -= 0x20 - unchecked((int)((ulong)dest & 0x1f));
    //            src   -= 0x20 - unchecked((ulong)bytes & 0x1f);
    //            dest  -= 0x20 - unchecked((ulong)bytes & 0x1f);

    //            switch(0x20 - unchecked((ulong)bytes & 0x1f))
    //            {
    //                //case 4: dest[3] = src[3]; goto case 3;
    //                //case 3: dest[2] = src[2]; goto case 2;
    //                case 2: dest[1] = src[1]; goto case 1;
    //                case 1: dest[0] = src[0]; break;
    //                case 0: break;
    //                case <= 16:
    //                    Avx2.Store(dest, Avx2.LoadVector128(src));
    //                    break;
    //                default:
    //                    Avx2.Store(dest, Avx2.LoadVector256(src));
    //                    break;
    //            }

    //            /*
    //            if (unchecked((ulong)bytes & 0x1f) != 0)
    //            {
    //                Avx2.Store(dest, Avx2.LoadVector256(src));
    //            }*/
    //        }
    //    }
    //    /*else
    //    if(Sse2.IsSupported && length >= 8)
    //    {
    //        const int charsInBatch  = 8;
    //        const int remainderMask = 7;

    //        fixed (char* sourceBegin = f)
    //        {
    //            var source = sourceBegin;

    //            // alignment
    //            length -= unchecked((int)destination & 0xf);

    //            while (unchecked((nint)destination & 0xf) != 0)
    //            {
    //                *destination++ = *source++;
    //            }

    //            var batchsCount = length >> 3;
    //            var remainder   = length & remainderMask;

    //            var isSourcAligned = unchecked((nint)source & 0xf) == 0;

    //            if(isSourcAligned)
    //            {
    //                for (var i = 0; i != batchsCount; i++)
    //                {
    //                    var batch = Sse2.LoadAlignedVector128((ulong*)source);
    //                    Sse2.StoreAligned((ulong*)destination, batch);

    //                    source      += charsInBatch;
    //                    destination += charsInBatch;
    //                }
    //            }
    //            else
    //            {
    //                for (var i = 0; i != batchsCount; i++)
    //                {
    //                    var batch = Sse2.LoadVector128((ulong*)source);
    //                    Sse2.StoreAligned((ulong*)destination, batch);

    //                    source += charsInBatch;
    //                    destination += charsInBatch;
    //                }
    //            }

    //            for (int i = 0; i != remainder; i++)
    //            {
    //                *destination++ = *source++;
    //            }
    //        }
    //    }*/
    //    else
    //    {
    //        fixed(char * p = f)
    //        {
    //            Buffer.MemoryCopy(p, destination, long.MaxValue, length * sizeof(char));
    //        }
    //    }

    //}

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Append(StringBuilderLite* sb, string f)
    {
        var length = f.Length;

        if (length == 0) return;

        //char* destination = sb->Current;
        //sb->Length += unchecked((uint)length);

        EnsureMemory(sb, length);

        if (Avx2.IsSupported && length >= 16)
        {
            const int charsInBatch = 16;
            const int remainderMask = 15;

            //byte* dest = (byte*)destination;

            fixed (char* sourceBegin = f)
            {
                //var source = sourceBegin;

                byte* src = (byte*)sourceBegin;
                var bytes = length * 2; // 2 - sizeof(char)

                switch (0x20 - unchecked((ulong)sb->Current & 0x1f))
                {
                    //case 4: dest[3] = src[3]; goto case 3;
                    //case 3: dest[2] = src[2]; goto case 2;
                    case 2: ((byte*)sb->Current)[1] = src[1]; goto case 1;
                    case 1: ((byte*)sb->Current)[0] = src[0]; break;
                    case 0: break;
                    case <= 16:
                        Avx2.Store((byte*)sb->Current, Avx2.LoadVector128(src));
                        break;
                    default:
                        Avx2.Store((byte*)sb->Current, Avx2.LoadVector256(src));
                        break;
                }

                // alignment
                bytes -= 0x20 - unchecked((int)((ulong)sb->Current & 0x1f));
                src   += 0x20 - unchecked((ulong)sb->Current & 0x1f);
                sb->Current = (char*)(((byte*)sb->Current) + 0x20 - unchecked((ulong)sb->Current & 0x1f));
                
                var batchsCount = bytes >> 5;

                //var batchsCount = length >> 4;
                //var remainder = length & remainderMask;

                //var isSourcAligned = unchecked((nint)src & 0x1f) == 0;

                switch (batchsCount & 7)
                {
                    case 7:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        goto case 6;

                    case 6:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        goto case 5;

                    case 5:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        goto case 4;

                    case 4:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        goto case 3;

                    case 3:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        goto case 2;
                    case 2:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        goto case 1;
                    case 1:
                        Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));
                        src += 32;
                        sb->Current = (char*)((byte*)sb->Current + 32);
                        break;
                }

                for (var i = batchsCount & 7; i != batchsCount; i += 8)
                {
                    Avx2.StoreAligned((byte*)sb->Current, Avx2.LoadVector256(src));

                    Avx2.StoreAligned((byte*)sb->Current + 32, Avx2.LoadVector256(src + 32));

                    Avx2.StoreAligned((byte*)sb->Current + 64, Avx2.LoadVector256(src + 64));

                    Avx2.StoreAligned((byte*)sb->Current + 96, Avx2.LoadVector256(src + 96));


                    Avx2.StoreAligned((byte*)sb->Current + 128, Avx2.LoadVector256(src + 128));

                    Avx2.StoreAligned((byte*)sb->Current + 160, Avx2.LoadVector256(src + 160));

                    Avx2.StoreAligned((byte*)sb->Current + 192, Avx2.LoadVector256(src + 192));

                    Avx2.StoreAligned((byte*)sb->Current + 224, Avx2.LoadVector256(src + 224));

                    src += 256;
                    sb->Current = (char*)((byte*)sb->Current + 256);
                }

                //var fv = unchecked((ulong)bytes & 0x1f);

                //src -= unchecked((ulong)bytes & 0x1f);
                //sb->Current = (char*)((byte*)sb->Current - 0x20 - unchecked((ulong)bytes & 0x1f));
                //byte* dest = ((byte*)sb->Current - unchecked((ulong)bytes & 0x1f));

                switch (unchecked((ulong)bytes & 0x1f))
                {
                    //case 4: dest[3] = src[3]; goto case 3;
                    //case 3: dest[2] = src[2]; goto case 2;
                    case 2: ((byte*)sb->Current)[1] = src[1]; goto case 1;
                    case 1: ((byte*)sb->Current)[0] = src[0]; break;
                    case 0: break;
                    case <= 16:
                        var bdf = unchecked((ulong)bytes & 0xf);
                        var bdff = 16 - bdf;

                        Avx2.Store(
                            ((byte*)sb->Current) - (16 - unchecked((ulong)bytes & 0xf)),
                            Avx2.LoadVector128(
                                src - (16 - unchecked((ulong)bytes & 0xf))
                            )
                        );
                        break;
                    default:
                        /*
                        var cdcd = unchecked((ulong)bytes & 0x1f);
                        var cdcdd = 32 - cdcd;

                        var gggg = Avx2.LoadVector256(
                                src - 32 - unchecked((ulong)bytes & 0x1f)
                            );

                        var bhkkhkkhk = ((byte*)sb->Current) - (32 - unchecked((ulong)bytes & 0x1f));
                        var jhjjhjhjjhj = ((byte*)sb->Current + unchecked((ulong)bytes & 0x1f));

                        var bb = (bhkkhkkhk + 32) == jhjjhjhjjhj;
                        */

                        Avx2.Store(
                            ((byte*)sb->Current) - (32 - unchecked((ulong)bytes & 0x1f))
                            ,
                            Avx2.LoadVector256(
                                src - (32 - unchecked((ulong)bytes & 0x1f))
                            )
                        );
                        break;
                }

                sb->Current = (char*)((byte*)sb->Current + unchecked((ulong)bytes & 0x1f));
            }
        }
        else
        {
            fixed (char* p = f)
            {
                Buffer.MemoryCopy(p, sb->Current, long.MaxValue, length * sizeof(char));
            }

            sb->Current += length;
        }
    }

    public static string ToString(StringBuilderLite* sb)
    {
        var spaceTaken = sb->Capacity - (ulong)sb->SpaceLeft;
        var length = spaceTaken >> 1; // spaceTaken / sizeof(char), where sizeof(char) - 2
        char *start = sb->Current - length;

        return new string(start, 0, unchecked((int)length));
    }

    //public static string ToString(StringBuilderLite* sb)
    //{
    //    return new string(sb->Chars, 0, unchecked((int)sb->Length));
    //}

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnsureMemory(StringBuilderLite* sb, long size)
    {
        //arena->Position += size * sizeof(char);

        //var newLength = sb->Length + size;
        //var delta = newLength - sb->Capacity;

        sb->SpaceLeft -= 2 * size;

        if (sb->SpaceLeft < 0)
        {
            //var needSpace = -sb->SpaceLeft;

            Arena* arena = sb->Arena;

            const uint chunkSize = 8192;

            //var allocated = arena->Position - arena->Commited;
            //var pages = (delta >> global::Arena.BIT_SHIFT) + 1;
            var chunks = (-sb->SpaceLeft >> 13) + 1; // delta / 8192 + 1

            var chunksSize = chunkSize * chunks;
            sb->SpaceLeft += chunksSize;
            sb->Capacity += unchecked((ulong)chunksSize);

            global::Arena.Alloc(arena, unchecked((ulong)chunksSize * sizeof(char)));
        }
    }

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static void EnsureMemory(StringBuilderLite* sb, ulong size)
    //{
    //    //arena->Position += size * sizeof(char);

    //    //var newLength = sb->Length + size;
    //    //var delta = newLength - sb->Capacity;
    //    var delta = sb->Length - sb->Capacity;

    //    if(delta > 0)
    //    {
    //        /*
    //        if(arena->Position > arena->Size)
    //        {
    //            // new arena chain
    //            throw new NotImplementedException();
    //        }
    //        else
    //        */
    //        {
    //            Arena * arena = sb->Arena;

    //            const uint chunkSize = 8192;

    //            //var allocated = arena->Position - arena->Commited;
    //            //var pages = (delta >> global::Arena.BIT_SHIFT) + 1;
    //            var chunks = (delta >> 13) + 1; // delta / 8192 + 1

    //            var chunksSize = chunkSize * chunks;

    //            sb->Capacity += chunksSize;

    //            global::Arena.Alloc(arena, chunksSize * sizeof(char));

    //            //global::Arena.Commit(arena, global::Arena.COMMIT_SIZE * pages);
    //        }
    //    }
    //}
}

