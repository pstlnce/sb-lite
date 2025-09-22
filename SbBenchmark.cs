using BenchmarkDotNet.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringBuilder;

[MemoryDiagnoser]
[Orderer(BenchmarkDotNet.Order.SummaryOrderPolicy.FastestToSlowest)]
public unsafe class SbBenchmark
{
    public Random _seed = new(42);

    public string[] Words = [];

    [Params(100, 1000, 10_000, 50_000)]
    public int _count;

    public System.Text.StringBuilder _sb = new(8000);
    public global::StringBuilderLite* _sbLite = global::StringBuilderLite.New(Arena.Init());

    [GlobalSetup]
    public void Setup()
    {
        var words = new string[_count];

        for (var i = 0; i != _count; i++)
        {
            var wordSize = _seed.Next(0, 1000);

            var wordBytes = new byte[wordSize];

            _seed.NextBytes(wordBytes);

            var word = string.Create(
                wordSize,
                wordBytes,
                action: static (span, randomBytes) =>
                {
                    const string allChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz 0123456789";
                    for(var i = 0; i != span.Length; i++)
                    {
                        var randomByte = randomBytes[i];
                        var rndChar    = allChars[randomByte % allChars.Length];

                        span[i] = rndChar;
                    }
                }
            );

            words[i] = word;
        }

        Words = words;
    }

    [IterationCleanup]
    public void Clean()
    {
        _sb.Clear();
        global::StringBuilderLite.Clear(_sbLite);
    }

    [Benchmark]
    public string StringBuilder()
    {
        for(var i = 0; i != Words.Length; i++)
        {
            _sb.Append(Words[i]);
        }

        return _sb.ToString();
    }

    [Benchmark]
    public string StringBuilderLite()
    {
        for (var i = 0; i != Words.Length; i++)
        {
            global::StringBuilderLite.Append(_sbLite, Words[i]);
        }

        return global::StringBuilderLite.ToString(_sbLite);
    }
}
