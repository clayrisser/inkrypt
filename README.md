# inkrypt

Fun encryption interface for Windows

![](assets/inkrypt.png)

A small WinForms app that transforms whatever you type in the input box and
shows the result underneath, live. Pick the cipher under **Method** and the
direction under **Mode**.

| Method | Notes |
| --- | --- |
| Aes | Key derived from the secret key with PBKDF2, output is Base64 |
| Triple DES | Same, using `TripleDESCryptoServiceProvider` |
| Rijndael | Same, using `RijndaelManaged` |
| Pig Latin | No key, just a reversible word game (see below) |

**Switch** feeds the output back into the input and flips the mode, so
encrypting something and then hitting Switch shows the original text again.

## Building

Requires .NET Framework 4.5.2 or newer. Open `Inkrypt.sln` in Visual Studio,
or build from a command prompt:

```
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe Inkrypt.sln /p:Configuration=Release
```

The executable lands in `Inkrypt\bin\Release\Inkrypt.exe`.

## Pig Latin

A word is split into alphabetic chunks (letters, apostrophes and hyphens) and
non-alphabetic chunks. Punctuation and spacing pass through untouched, and a
chunk is encoded one of two ways:

- If the chunk starts with consonants that are followed by a vowel, those
  consonants move to the end and pick up `ay`: `hello` becomes `ello-hay`,
  `world` becomes `orld-way`, `wrote` becomes `ote-wray`.
- Otherwise the chunk is left whole and marked with `-ay`: `app` becomes
  `app-ay`, `shh` becomes `shh-ay`, `x-ray` becomes `x-ray-ay`.

Capitalisation is preserved (`Clay` becomes `Ay-clay`, `HELLO` becomes
`ELLO-HAY`), and runs of spaces are collapsed to a single space.

The two forms are told apart by the character in front of the trailing `ay`:
it is a dash in the second form and never a dash in the first. That is what
makes decoding unambiguous, and it is a change from earlier versions.

### Why the format changed

Vowel-initial words used to be marked with `-way`, which is exactly what a
word beginning with `w` plus a vowel already encoded to. Both `orld` and
`world` produced `orld-way`, so the decoder had no way to tell them apart and
silently dropped the `w`:

```
hello world this is pig latin
  -> ello-hay orld-way is-thay is-way ig-pay atin-lay
  -> hello orld this is pig latin
```

Vowel-initial words are now marked with `-ay` instead. A moved consonant
cluster is never empty, so `-ay` is a marker the other form cannot produce,
and the round trip holds:

```
hello world this is pig latin
  -> ello-hay orld-way is-thay is-ay ig-pay atin-lay
  -> hello world this is pig latin
```

Consonant-initial words are unaffected and still encode exactly as before.
Text encoded by an older build will not decode correctly with this version.

## Tests

`tests\PigLatinRoundTrip.cs` checks that a sample set of words and sentences
survives an encode and decode unchanged. It needs no test framework, just the
compiler that ships with the framework:

```
csc.exe /out:PigLatinRoundTrip.exe /r:System.dll tests\PigLatinRoundTrip.cs Inkrypt\PigLatin.cs Inkrypt\MyMethods.cs
PigLatinRoundTrip.exe
```

It prints every `input -> pig latin -> input` triple and exits non-zero if any
of them fail to round trip.
