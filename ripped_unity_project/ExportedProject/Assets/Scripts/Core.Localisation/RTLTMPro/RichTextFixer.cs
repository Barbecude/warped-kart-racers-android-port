using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace RTLTMPro
{
	public static class RichTextFixer
	{
		public enum TagType
		{
			None = 0,
			Opening = 1,
			Closing = 2,
			SelfContained = 3,
		}
		[Serializable]
		public struct Tag
		{
			public int Start;
			public int End;
			public int HashCode;
			public RichTextFixer.TagType Type;
		}
		public static void Fix(FastStringBuilder text) { }
		public static void FindTag(FastStringBuilder str, int start, out RichTextFixer.Tag tag) { tag = default; }
	}
}
