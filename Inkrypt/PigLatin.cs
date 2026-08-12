using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Inkrypt {
    static class PigLatin {
        private static string alphabetic = @"[a-zA-Z'-]";


        public static string PigLatinEncrypt(string normalText) {
            return TransformWords(normalText, PiglatifyWord);
        }


        public static string PigLatinDecrypt(string cipherText) {
            return TransformWords(cipherText, UnpiglatifyWord);
        }


        private static string TransformWords(string text, Func<string, string> transformWord) {
            string[] words = text.SanatizeWhitespace().Split(' ');
            StringBuilder output = new StringBuilder();

            for (int i = 0; i < words.Length; i++) {
                if (i > 0) {
                    output.Append(' ');
                }
                // Split leaves an empty entry for a leading space. There is
                // nothing to transform, but the space around it still counts.
                if (words[i].Length > 0) {
                    output.Append(transformWord(words[i]));
                }
            }
            return output.ToString();
        }


        public static string PiglatifyWord(this string input) {
            return TransformChunks(input, PiglatifyChunk);
        }


        public static string UnpiglatifyWord(this string input) {
            return TransformChunks(input, UnpiglatifyChunk);
        }


        /// <summary>
        /// Splits <paramref name="input"/> into alternating alphabetic and
        /// non-alphabetic chunks, transforms each one, then restores the
        /// casing of the original word. Encoding and decoding share this so
        /// the two can never disagree about where a chunk begins.
        /// </summary>
        private static string TransformChunks(string input, Func<string, string> transformChunk) {
            if (input.Length == 0) {
                return input;
            }

            string casing = input.DetermineCasing();
            List<string> chunks = new List<string>();

            for (int i = 0; i < input.Length; i++) {
                bool startsNewChunk = i == 0 || Regex.IsMatch(input[i].ToString(), alphabetic)
                                             != Regex.IsMatch(input[i - 1].ToString(), alphabetic);
                if (startsNewChunk) {
                    if (i > 0) { // The chunk that just ended is complete
                        chunks[chunks.Count - 1] = transformChunk(chunks[chunks.Count - 1]);
                    }
                    chunks.Add(input[i].ToString());
                } else {
                    chunks[chunks.Count - 1] += input[i];
                }
            }
            chunks[chunks.Count - 1] = transformChunk(chunks[chunks.Count - 1]);

            StringBuilder output = new StringBuilder();
            for (int i = 0; i < chunks.Count; i++) {
                output.Append(chunks[i]);
            }

            if (casing == "uppercase") {
                return output.ToString().UppercaseWord();
            } else if (casing == "allCaps") {
                return output.ToString().ToUpper();
            }
            return output.ToString();
        }


        /// <summary>
        /// Encodes a single chunk in one of two mutually exclusive forms:
        ///
        ///   A. "<c>chunk</c>-ay"           nothing to move to the back
        ///   B. "<c>rest</c>-<c>cluster</c>ay"  leading consonants moved to the back
        ///
        /// Form B is only used when the cluster is a non-empty run of
        /// characters that are neither vowels nor dashes, so the character in
        /// front of the trailing "ay" is never a dash in form B and always a
        /// dash in form A. That is what makes the codec reversible: "world"
        /// encodes to "orld-way" while "orld" encodes to "orld-ay", so the
        /// leading "w" is no longer indistinguishable from a vowel start.
        /// </summary>
        public static string PiglatifyChunk(this string chunk) {
            if (!Regex.IsMatch(chunk[0].ToString(), alphabetic)) { // Not alphabetic, leave it alone
                return chunk;
            }

            string cluster = chunk.LeadingConsonantCluster();
            if (cluster.Length == 0 || cluster.Length == chunk.Length || chunk[cluster.Length] == '-') {
                // Starts with a vowel or a dash, has no vowel to move in front
                // of, or the cluster runs into a dash ("x-ray"). In all three
                // cases the chunk is kept whole and simply marked, which also
                // keeps the first character the same as the original so that
                // DetermineCasing reaches the same verdict on the way back.
                return chunk + "-ay";
            }
            return chunk.Substring(cluster.Length) + "-" + cluster + "ay";
        }


        public static string UnpiglatifyChunk(this string chunk) {
            if (!Regex.IsMatch(chunk[0].ToString(), alphabetic)) { // Not alphabetic, leave it alone
                return chunk;
            }
            if (chunk.Length < 3 || chunk.Substring(chunk.Length - 2).ToUpper() != "AY") {
                return chunk; // Not something PiglatifyChunk produced
            }

            if (chunk.Length > 3 && chunk[chunk.Length - 3] == '-') { // Form A
                return chunk.Substring(0, chunk.Length - 3);
            }

            // Form B: walk back over the consonant cluster to find the dash
            // that PiglatifyChunk inserted in front of it.
            int dash = chunk.Length - 3;
            while (dash >= 0 && !chunk[dash].IsVowel() && chunk[dash] != '-') {
                dash--;
            }
            if (dash < 0 || chunk[dash] != '-' || dash == chunk.Length - 3) {
                return chunk; // No delimiter or an empty cluster, so not ours
            }

            string cluster = chunk.Substring(dash + 1, chunk.Length - 3 - dash);
            return cluster + chunk.Substring(0, dash);
        }


        /// <summary>
        /// The run of characters at the front of <paramref name="chunk"/> that
        /// gets moved to the back. Dashes terminate the run as well as vowels,
        /// because a dash inside the cluster would be mistaken for the
        /// delimiter when decoding (as it was for "x-ray").
        /// </summary>
        private static string LeadingConsonantCluster(this string chunk) {
            int length = 0;
            while (length < chunk.Length && !chunk[length].IsVowel() && chunk[length] != '-') {
                length++;
            }
            return chunk.Substring(0, length);
        }


    }
}
