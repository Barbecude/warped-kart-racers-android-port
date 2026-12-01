using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Core.Definitions
{
	public class DefinitionData
	{
		private Type _type;
		private Dictionary<DefinitionID, IDefinition> _idDefinitionMap;
		private List<IDefinition> _definitionList;
		private ReadOnlyCollection<IDefinition> _definitionReadOnlyList;
		private string _dataPath;

		public Type Type => _type;
		public string DataPath => _dataPath;
		public Dictionary<DefinitionID, IDefinition> IDDefinitionMap => _idDefinitionMap;
		public List<IDefinition> DefinitionList => _definitionList;
		public ReadOnlyCollection<IDefinition> DefinitionReadOnlyList => _definitionReadOnlyList;

		public DefinitionData(Type t, string path)
		{
			_type = t;
			_dataPath = path;
			_idDefinitionMap = new Dictionary<DefinitionID, IDefinition>();
			_definitionList = new List<IDefinition>();
			_definitionReadOnlyList = _definitionList.AsReadOnly();
		}
	}
}
