using System;
using Inkrypt;

// Standalone round-trip harness for the Pig Latin codec.
//
// Build and run from the repository root with the .NET Framework compiler
// (no Visual Studio or test framework required):
//
//   csc.exe /nologo /out:PigLatinRoundTrip.exe /r:System.dll ^
//       tests\PigLatinRoundTrip.cs Inkrypt\PigLatin.cs Inkrypt\MyMethods.cs
//   PigLatinRoundTrip.exe
//
// Exit code is 0 when every sample round-trips exactly, 1 otherwise.

static class PigLatinRoundTrip {

    static readonly string[][] Samples = {
        new[] { "w + vowel (the regression this harness exists for)",
                "world", "water", "wonder", "we", "was", "will", "win", "wax" },
        new[] { "vowel initial",
                "app", "encryption", "ago", "is", "out", "umbrella", "a", "I" },
        new[] { "wr- and other consonant clusters",
                "wrote", "wrist", "wrong", "string", "school", "three" },
        new[] { "y initial",
                "yes", "yellow", "you", "yard" },
        new[] { "no vowel at all",
                "shh", "my", "why", "sky", "gym", "w", "tsk" },
        new[] { "capitalised and all caps",
                "Clay", "Risser", "Hello", "World", "HELLO", "WORLD", "AES" },
        new[] { "apostrophes and hyphens",
                "don't", "it's", "'twas", "well-known", "x-ray", "mother-in-law" },
        new[] { "punctuation",
                "hello, world!", "world.", "(water)", "\"wonder\"", "end -- of line?" },
        new[] { "sentences",
                "hello world this is pig latin",
                "Clay Risser wrote a water wonder app.",
                "The quick brown fox jumps over the lazy dog!",
                "Why won't we wander west, Willow?" },
        new[] { "whitespace edge cases",
                " leading space", "trailing space ", "", " ", "one" },
    };

    static int Main() {
        int pass = 0;
        int fail = 0;

        Console.WriteLine("PIG LATIN ROUND TRIP");
        Console.WriteLine("====================");

        foreach (string[] group in Samples) {
            Console.WriteLine();
            Console.WriteLine("-- " + group[0] + " --");

            for (int i = 1; i < group.Length; i++) {
                string input = group[i];
                string encoded;
                string decoded;

                try {
                    encoded = PigLatin.PigLatinEncrypt(input);
                    decoded = PigLatin.PigLatinDecrypt(encoded);
                } catch (Exception e) {
                    fail++;
                    Console.WriteLine("FAIL  {0}  threw {1}: {2}",
                        Show(input), e.GetType().Name, e.Message);
                    continue;
                }

                // The codec deliberately collapses runs of spaces, so the
                // round trip is compared against the sanitised input.
                string expected = input.Length > 0 ? input.SanatizeWhitespace() : input;
                bool ok = decoded == expected;

                if (ok) {
                    pass++;
                } else {
                    fail++;
                }

                Console.WriteLine("{0}  {1} -> {2} -> {3}{4}",
                    ok ? "pass" : "FAIL",
                    Show(input),
                    Show(encoded),
                    Show(decoded),
                    ok ? "" : "   EXPECTED " + Show(expected));
            }
        }

        Console.WriteLine();
        Console.WriteLine("====================");
        Console.WriteLine("{0} passed, {1} failed, {2} total", pass, fail, pass + fail);
        Console.WriteLine(fail == 0 ? "RESULT: LOSSLESS" : "RESULT: LOSSY");
        return fail == 0 ? 0 : 1;
    }

    static string Show(string value) {
        return "[" + value + "]";
    }
}
