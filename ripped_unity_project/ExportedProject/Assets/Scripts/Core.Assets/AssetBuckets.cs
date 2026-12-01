namespace Core.Assets
{
	public readonly struct AssetBucketDescription
	{
		private readonly string _name;
		private readonly AssetCachingStrategy _cachingStrategy;
		private readonly int _limit;

		public string Name => _name;
		public AssetCachingStrategy CachingStrategy => _cachingStrategy;
		public int Limit => _limit;

		public AssetBucketDescription(string name, AssetCachingStrategy cachingStrategy, int limit = 0)
		{
			_name = name;
			_cachingStrategy = cachingStrategy;
			_limit = limit;
		}
	}
}
