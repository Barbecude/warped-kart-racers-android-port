using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace RTLTMPro
{
	public static class GlyphFixer
	{
		public static void Fix(FastStringBuilder input, FastStringBuilder output, bool preserveNumbers, bool farsi, bool fixTextTags) { }
		public static void FixYah(FastStringBuilder text, bool farsi) { }
		private static bool HandleSpecialLam(FastStringBuilder input, FastStringBuilder output, int i) { return default; }
		public static void FixNumbers(FastStringBuilder text, bool farsi) { }
		public static void FixNumbersOutsideOfTags(FastStringBuilder text, bool farsi) { }
		private static bool IsLeadingLetter(FastStringBuilder letters, int index) { return default; }
		private static bool IsFinishingLetter(FastStringBuilder letters, int index) { return default; }
		private static bool IsMiddleLetter(FastStringBuilder letters, int index) { return default; }
	}
}
