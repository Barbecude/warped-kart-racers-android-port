using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace RTLTMPro
{
	public class FastStringBuilder
	{
		private int length;
		private int[] array;
		private int capacity;
		public int Length { get => default; set { } }
		public int Get(int index) { return default; }
		public void Set(int index, int ch) { }
		public void SetValue(string text) { }
		public void SetValue(FastStringBuilder other) { }
		public void Append(int ch) { }
		public void Append(char ch) { }
		public void Insert(int pos, FastStringBuilder str, int offset, int count) { }
		public void Insert(int pos, FastStringBuilder str) { }
		public void Insert(int pos, int ch) { }
		public void RemoveAll(int character) { }
		public void Remove(int start, int length) { }
		public void Reverse(int startIndex, int length) { }
		public void Reverse() { }
		public void Substring(FastStringBuilder output, int start, int length) { }
		public override string ToString() { return default; }
		public void Replace(int oldChar, int newChar) { }
		public void Replace(FastStringBuilder oldStr, FastStringBuilder newStr) { }
		public void Clear() { }
		private void EnsureCapacity(int cap, bool keepValues) { }
		private static void Copy(int[] src, int[] dst) { }
	}
}
