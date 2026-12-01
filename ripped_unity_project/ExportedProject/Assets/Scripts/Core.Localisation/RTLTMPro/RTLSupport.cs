using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace RTLTMPro
{
	public static class RTLSupport
	{
		public const int DefaultBufferSize = 2048;
		private static FastStringBuilder inputBuilder;
		private static FastStringBuilder glyphFixerOutput;
		public static void FixRTL(string input, FastStringBuilder output, bool farsi, bool fixTextTags, bool preserveNumbers) { }
	}
}
