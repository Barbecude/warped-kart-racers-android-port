using UnityEngine;
using UnityEngine.UI;

namespace Core.UI2
{
	public class UINonDrawingGraphic : Graphic
	{
		public override void SetMaterialDirty()
		{
		}

		public override void SetVerticesDirty()
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
		}
	}
}
