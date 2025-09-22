using System.Runtime.InteropServices;
using System.Text;

unsafe
{
    /*
    var bb = new StringBuilder.SbBenchmark();
    bb._count = 10_000;
    bb.Setup();

    var res = bb.StringBuilderLite();

    bb.Clean();

    var res2 = bb.StringBuilderLite();

    bb.Clean();

    return;
    */

    if(true)
    {
        BenchmarkDotNet.Running.BenchmarkRunner.Run<StringBuilder.SbBenchmark>();
        return;
    }

    Arena* arena = Arena.Init();

    StringBuilderLite* sbPtr = global::StringBuilderLite.New(arena);

    global::StringBuilderLite.Append(sbPtr, new string('f', 30));
    global::StringBuilderLite.Append(sbPtr, "\nhello sailor");
    global::StringBuilderLite.Append(sbPtr, "\nnot hello");

    var result = global::StringBuilderLite.ToString(sbPtr);

    Console.Read();
}