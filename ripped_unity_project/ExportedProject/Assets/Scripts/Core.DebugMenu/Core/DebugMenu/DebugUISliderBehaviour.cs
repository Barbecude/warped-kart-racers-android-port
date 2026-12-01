using UnityEngine;
using UnityEngine.UI;

namespace Core.DebugMenu
{
	public class DebugUISliderBehaviour : MonoBehaviour
	{
		[SerializeField] private Text _minValueText;
		[SerializeField] private Text _valueText;
		[SerializeField] private Text _maxValueText;
		[SerializeField] private Slider _slider;
		private bool _valueNeedsSyncing;
		private int _decimalPlaces;
		private string _decimalFormatString = "n0";

		public float MinValueText
		{
			set => SetTextForValues(_minValueText, value);
		}

		public float ValueText
		{
			set => SetTextForValues(_valueText, value);
		}

		public float MaxValueText
		{
			set => SetTextForValues(_maxValueText, value);
		}

		public Slider Slider => _slider;

		public float Value
		{
			get => _slider.value;
			set => _slider.value = value;
		}

		public bool ValueNeedsSyncing
		{
			get => _valueNeedsSyncing;
			set => _valueNeedsSyncing = value;
		}

		public void SetDecimalPlaces(int count)
		{
			if (_decimalPlaces != count)
			{
				_decimalFormatString = "n" + count.ToString();
				_decimalPlaces = count;
			}
		}

		private void SetTextForValues(Text text, float value)
		{
			text.text = value.ToString(_decimalFormatString);
		}

		public void AddListenerToUpdateValueText()
		{
			_slider.onValueChanged.AddListener(OnValueChanged);
		}

		private void OnValueChanged(float value)
		{
			SetTextForValues(_valueText, value);
			_valueNeedsSyncing = true;
		}
	}
}
