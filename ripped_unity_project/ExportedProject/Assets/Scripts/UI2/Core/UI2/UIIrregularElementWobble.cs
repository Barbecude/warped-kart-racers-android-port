using System;
using UnityEngine;

namespace Core.UI2
{
	[RequireComponent(typeof(UIIrregularElement))]
	public class UIIrregularElementWobble : MonoBehaviour
	{
		[Serializable]
		public class UVDeltaInfo
		{
			private float _startingValue;
			[SerializeField] private bool invert;
			[SerializeField, Range(0f, 10f)] private float speed = 2.5f;
			[SerializeField, Range(0f, 0.5f)] private float amplitude = 0.125f;

			public float StartingValue
			{
				get { return _startingValue; }
				set { _startingValue = value; }
			}

			public bool Invert
			{
				get { return invert; }
				set { invert = value; }
			}

			public float Speed
			{
				get { return speed; }
				set { speed = value; }
			}

			public float Amplitude
			{
				get { return amplitude; }
				set { amplitude = value; }
			}

			public UVDeltaInfo()
			{
				speed = 2.5f;
				amplitude = 0.125f;
			}
		}

		private enum UVpositions
		{
			TopLeftUVX = 0,
			TopLeftUVY = 1,
			TopRightUVX = 2,
			TopRightUVY = 3,
			BottomRightUVX = 4,
			BottomRightUVY = 5,
			BottomLeftUVX = 6,
			BottomLeftUVY = 7,
			Count = 8,
		}

		[SerializeField] private UIIrregularElement _irregularElement;
		[SerializeField] public UVDeltaInfo[] _UVInfos;
		private bool _startingPositionsSet;
		private float _elapsedTime;

		public UIIrregularElementWobble()
		{
			_UVInfos = new UVDeltaInfo[(int)UVpositions.Count];
			for (int i = 0; i < _UVInfos.Length; i++)
			{
				_UVInfos[i] = new UVDeltaInfo();
			}
		}

		private void OnEnable()
		{
			_elapsedTime = UnityEngine.Random.Range(0, 100);
			if (_startingPositionsSet || _irregularElement == null)
			{
				return;
			}

			SetUVInfo(UVpositions.TopLeftUVX, _irregularElement.TopLeftUVX);
			SetUVInfo(UVpositions.TopLeftUVY, _irregularElement.TopLeftUVY);
			SetUVInfo(UVpositions.TopRightUVX, _irregularElement.TopRightUVX);
			SetUVInfo(UVpositions.TopRightUVY, _irregularElement.TopRightUVY);
			SetUVInfo(UVpositions.BottomRightUVX, _irregularElement.BottomRightUVX);
			SetUVInfo(UVpositions.BottomRightUVY, _irregularElement.BottomRightUVY);
			SetUVInfo(UVpositions.BottomLeftUVX, _irregularElement.BottomLeftUVX);
			SetUVInfo(UVpositions.BottomLeftUVY, _irregularElement.BottomLeftUVY);
			_startingPositionsSet = true;
		}

		private void SetUVInfo(UVpositions uVpositions, float startingValue)
		{
			int index = (int)uVpositions;
			if (_UVInfos != null && index >= 0 && index < _UVInfos.Length && _UVInfos[index] != null)
			{
				_UVInfos[index].StartingValue = startingValue;
			}
		}

		private void Update()
		{
			if (_irregularElement == null || _UVInfos == null || _UVInfos.Length < (int)UVpositions.Count)
			{
				return;
			}

			if (_UVInfos[(int)UVpositions.TopLeftUVX] != null)
			{
				_irregularElement.TopLeftUVX = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.TopLeftUVX]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.TopLeftUVY] != null)
			{
				_irregularElement.TopLeftUVY = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.TopLeftUVY]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.TopRightUVX] != null)
			{
				_irregularElement.TopRightUVX = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.TopRightUVX]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.TopRightUVY] != null)
			{
				_irregularElement.TopRightUVY = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.TopRightUVY]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.BottomRightUVX] != null)
			{
				_irregularElement.BottomRightUVX = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.BottomRightUVX]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.BottomRightUVY] != null)
			{
				_irregularElement.BottomRightUVY = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.BottomRightUVY]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.BottomLeftUVX] != null)
			{
				_irregularElement.BottomLeftUVX = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.BottomLeftUVX]), -0.5f, 0.5f);
			}
			if (_UVInfos[(int)UVpositions.BottomLeftUVY] != null)
			{
				_irregularElement.BottomLeftUVY = Mathf.Clamp(WobbleDelta(_UVInfos[(int)UVpositions.BottomLeftUVY]), -0.5f, 0.5f);
			}

			_elapsedTime += Time.deltaTime;
		}

		private float WobbleDelta(UVDeltaInfo uVDeltaInfo)
		{
			float sign = uVDeltaInfo.Invert ? -1f : 1f;
			return uVDeltaInfo.StartingValue + sign * uVDeltaInfo.Amplitude * Mathf.Sin(_elapsedTime * uVDeltaInfo.Speed);
		}
	}
}
