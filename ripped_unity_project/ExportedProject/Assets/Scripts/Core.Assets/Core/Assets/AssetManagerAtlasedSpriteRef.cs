using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Core.Assets
{
	[Serializable]
	public class AssetManagerAtlasedSpriteRef
	{
		[SerializeField]
		private AssetReferenceAtlasedSprite _atlasSpriteRef;

		private Sprite _sprite;

		public Sprite Sprite => _sprite;

		public void RequestLoad(AssetManager assetManager, string bucketName)
		{
			if (_atlasSpriteRef == null || string.IsNullOrEmpty(_atlasSpriteRef.AssetGUID) || _sprite != null)
			{
				return;
			}

			if (assetManager != null)
			{
				assetManager.RequestSpriteAsset(_atlasSpriteRef, bucketName, OnAssetLoadSuccessfully, null);
			}
		}

		private void OnAssetLoadSuccessfully(object asset, string path, AssetManagerHandle handle)
		{
			_sprite = asset as Sprite;
		}
	}
}
