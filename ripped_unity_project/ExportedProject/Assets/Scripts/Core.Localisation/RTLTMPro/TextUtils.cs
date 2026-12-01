using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace RTLTMPro
{
	public static class TextUtils
	{
		private const char LowerCaseA = '\x61';
		private const char UpperCaseA = '\x41';
		private const char LowerCaseZ = '\x7a';
		private const char UpperCaseZ = '\x5a';
		private const char HebrewLow = '\x591';
		private const char HebrewHigh = '\x5f4';
		private const char ArabicBaseBlockLow = '\x600';
		private const char ArabicBaseBlockHigh = '\x6ff';
		private const char ArabicExtendedABlockLow = '\x8a0';
		private const char ArabicExtendedABlockHigh = '\x8ff';
		private const char ArabicExtendedBBlockLow = '\x870';
		private const char ArabicExtendedBBlockHigh = '\x89f';
		private const char ArabicPresentationFormsABlockLow = '\xfb50';
		private const char ArabicPresentationFormsABlockHigh = '\xfdff';
		private const char ArabicPresentationFormsBBlockLow = '\xfe70';
		private const char ArabicPresentationFormsBBlockHigh = '\xfeff';
		public static bool IsPunctuation(char ch) { return default; }
		public static bool IsNumber(char ch, bool preserveNumbers, bool farsi) { return default; }
		public static bool IsEnglishNumber(char ch) { return default; }
		public static bool IsFarsiNumber(char ch) { return default; }
		public static bool IsHinduNumber(char ch) { return default; }
		public static bool IsEnglishLetter(char ch) { return default; }
		public static bool IsHebrewCharacter(char ch) { return default; }
		public static bool IsArabicCharacter(char ch) { return default; }
		public static bool IsRTLCharacter(char ch) { return default; }
		public static bool IsGlyphFixedArabicCharacter(char ch) { return default; }
		public static bool IsRTLInput(string input) { return default; }
	}
}
