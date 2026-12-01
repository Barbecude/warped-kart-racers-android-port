using Core.Assets;
using System;
using UnityEngine;

namespace Core.Input
{
	[Serializable]
	public struct InputGlyphMapping
	{
		[SerializeField] private string _inputMapping;
		[SerializeField] private RemappableControllerButton _buttonForRemappingPurposes;
		[SerializeField] private AssetManagerAtlasedSpriteRef _glyphSprite;

		public string InputMapping => _inputMapping;
		public RemappableControllerButton ButtonForRemappingPurposes => _buttonForRemappingPurposes;
		public AssetManagerAtlasedSpriteRef GlyphSprite => _glyphSprite;
	}
}
