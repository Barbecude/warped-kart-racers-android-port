namespace Core.Input
{
	public interface IInputFamilyChangeListener
	{
		void OnInputFamilyChanged(InputFamily family, InputGlyphMapping[] glyphMappings);
	}
}
