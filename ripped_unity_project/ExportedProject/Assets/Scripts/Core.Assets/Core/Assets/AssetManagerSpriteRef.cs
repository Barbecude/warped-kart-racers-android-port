using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Core.Assets
{
	[Serializable]
	public class AssetManagerSpriteRef
	{
		[SerializeField]
		private AssetReferenceSprite _spriteRef;

		private Sprite _sprite;

		public Sprite Sprite => _sprite;

		public void RequestLoad(AssetManager assetManager, string bucketName)
		{
			if (_spriteRef == null || string.IsNullOrEmpty(_spriteRef.AssetGUID) || _sprite != null)
			{
				return;
			}

			if (assetManager != null)
			{
				assetManager.RequestSpriteAsset(_spriteRef, bucketName, OnAssetLoadSuccessfully, null);
			}
		}

		private void OnAssetLoadSuccessfully(object asset, string path, AssetManagerHandle handle)
		{
			_sprite = asset as Sprite;
		}
	}
}
