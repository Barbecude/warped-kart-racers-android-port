using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

namespace Core.Input
{
	public static class InputManagerExtensions
	{
		public static bool IsDeviceSiriRemote(this InputDevice device)
		{
#if UNITY_IOS
			return device is UnityEngine.InputSystem.iOS.iOSGameController && device.name == "Remote";
#else
			return false;
#endif
		}

		public static bool IsDeviceJoyCon(this InputDevice device)
		{
			return false;
		}

		public static InputFamily GetInputFamily(this InputDevice device)
		{
			if (device == null)
			{
				return InputFamily.None;
			}

			if (device.IsDeviceSiriRemote())
			{
				return InputFamily.Siri;
			}

			if (device is DualShockGamepad)
			{
				return InputFamily.PlayStation;
			}

			if (device is XInputController)
			{
				return InputFamily.Xbox;
			}

			if (device is Gamepad)
			{
				return InputFamily.GenericGamepad;
			}

			if (device is Keyboard)
			{
				return InputFamily.Keyboard;
			}

			return InputFamily.None;
		}

		public static bool IsController(this InputFamily input)
		{
			return input >= InputFamily.GenericGamepad && input <= InputFamily.JoyCon;
		}

		public static bool IsKeyboard(this InputFamily input)
		{
			return input == InputFamily.Keyboard;
		}

		public static bool IsControllerOrKeyboard(this InputFamily input)
		{
			return input.IsController() || input.IsKeyboard();
		}
	}
}
