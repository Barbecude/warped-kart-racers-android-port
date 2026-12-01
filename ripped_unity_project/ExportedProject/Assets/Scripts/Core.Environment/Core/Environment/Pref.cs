using UnityEngine;

namespace Core.Environment
{
	public class Pref
	{
		private bool _valueBool;
		private int _valueInt;
		private float _valueFloat;
		private readonly string _name;

		public static Pref CreateBool(string name, bool defaultValue = false)
		{
			Pref pref = new Pref(name);
			pref._valueBool = PlayerPrefs.GetInt(pref._name, defaultValue ? 1 : 0) > 0;
			return pref;
		}

		public static Pref CreateInt(string name, int defaultValue = 0)
		{
			Pref pref = new Pref(name);
			pref._valueInt = PlayerPrefs.GetInt(pref._name, defaultValue);
			return pref;
		}

		public static Pref CreateFloat(string name, float defaultValue = 0f)
		{
			Pref pref = new Pref(name);
			pref._valueFloat = PlayerPrefs.GetFloat(pref._name, defaultValue);
			return pref;
		}

		private Pref(string name)
		{
			_name = "EnvPref_" + name;
			_valueBool = PlayerPrefs.GetInt(_name, 0) > 0;
		}

		public void SetInt(int value)
		{
			_valueInt = value;
			PlayerPrefs.SetInt(_name, value);
		}

		public void SetFloat(float value)
		{
			_valueFloat = value;
			PlayerPrefs.SetFloat(_name, value);
		}

		public void SetBool(bool value)
		{
			_valueBool = value;
			PlayerPrefs.SetInt(_name, value ? 1 : 0);
		}

		public bool GetBool()
		{
			return _valueBool;
		}

		public int GetInt()
		{
			return _valueInt;
		}

		public float GetFloat()
		{
			return _valueFloat;
		}
	}
}
