using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace Core.UI2
{
	public class UISlantElement : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
	{
		private const float VertOffset = 50f;

		[SerializeField] private Sprite _sprite;
		[SerializeField, Range(0f, 100f)] private float _inflate;
		[Header("Border")]
		[SerializeField, Range(0f, 100f)] private float _borderWidth;
		[SerializeField] private Color _borderColour = Color.black;
		[Header("Shadow")]
		[SerializeField] private Vector2 _dropShadowOffset = Vector2.zero;
		[SerializeField] private Color _dropShadowColour = Color.black;
		[Header("UV")]
		[SerializeField] private bool _projectUVs;
		[SerializeField] private UIUtils.PreserveAspectRatioType _projectPreserveAspectRatioType;
		[SerializeField] private Vector2 _offsetUVs = Vector2.zero;
		[SerializeField] private Vector2 _scaleUVs = Vector2.one;
		[SerializeField, Range(-50f, 50f)] private float _topLeftX;
		[SerializeField, Range(-50f, 50f)] private float _topLeftY;
		[SerializeField, Range(-50f, 50f)] private float _topRightX;
		[SerializeField, Range(-50f, 50f)] private float _topRightY;
		[SerializeField, Range(-50f, 50f)] private float _bottomRightX;
		[SerializeField, Range(-50f, 50f)] private float _bottomRightY;
		[SerializeField, Range(-50f, 50f)] private float _bottomLeftX;
		[SerializeField, Range(-50f, 50f)] private float _bottomLeftY;
		[Header("Fill")]
		[SerializeField, Range(0f, 1f)] private float _startFillPercentage;
		[SerializeField, Range(0f, 1f)] private float _endfillPercentage = 1f;
		[SerializeField] private float _minimumSize;

		private Vector2 _bottomRightPosition = Vector2.zero;
		private Vector2 _adjustedScaleUVs = Vector2.one;
		private static readonly Vector3[,] _vertScratch = new Vector3[4, 4];
		private static readonly Vector2[,] _UVScratch = new Vector2[4, 4];
		private float m_CachedReferencePixelsPerUnit = 100f;

		public float BoarderWidth
		{
			get { return _borderWidth; }
		}

		public float StartFillPercentage
		{
			get { return _startFillPercentage; }
			set
			{
				if (Mathf.Abs(_startFillPercentage - value) > 1e-05f)
				{
					_startFillPercentage = value;
					SetVerticesDirty();
				}
			}
		}

		public float EndfillPercentage
		{
			get { return _endfillPercentage; }
			set
			{
				if (Mathf.Abs(_endfillPercentage - value) > 1e-05f)
				{
					_endfillPercentage = value;
					SetVerticesDirty();
				}
			}
		}

		public Vector2 BottomRightPosition
		{
			get { return _bottomRightPosition; }
		}

		public Sprite sprite
		{
			get { return _sprite; }
			set
			{
				if (_sprite != null)
				{
					if (_sprite != value)
					{
						Vector2 oldSize = _sprite.rect.size;
						Vector2 newSize = value != null ? value.rect.size : Vector2.zero;
						m_SkipLayoutUpdate = oldSize.x == newSize.x && oldSize.y == newSize.y;
						Texture oldTex = _sprite.texture;
						Texture newTex = value != null ? value.texture : null;
						m_SkipMaterialUpdate = oldTex == newTex;
						_sprite = value;
						SetAllDirty();
					}
				}
				else if (value != null)
				{
					m_SkipLayoutUpdate = (value.rect.size - Vector2.zero).sqrMagnitude < 1e-10f;
					m_SkipMaterialUpdate = value.texture == null;
					_sprite = value;
					SetAllDirty();
				}
			}
		}

		public virtual float minWidth
		{
			get { return 0f; }
		}

		public virtual float preferredWidth
		{
			get
			{
				if (_sprite == null)
				{
					return 0f;
				}
				return DataUtility.GetMinSize(_sprite).x / pixelsPerUnit;
			}
		}

		public virtual float flexibleWidth
		{
			get { return -1f; }
		}

		public virtual float minHeight
		{
			get { return 0f; }
		}

		public virtual float preferredHeight
		{
			get
			{
				if (_sprite == null)
				{
					return 0f;
				}
				return DataUtility.GetMinSize(_sprite).y / pixelsPerUnit;
			}
		}

		public virtual float flexibleHeight
		{
			get { return -1f; }
		}

		public virtual int layoutPriority
		{
			get { return 0; }
		}

		public override Texture mainTexture
		{
			get
			{
				if (_sprite == null)
				{
					if (material != null && material.mainTexture != null)
					{
						return material.mainTexture;
					}
					return s_WhiteTexture;
				}
				return _sprite.texture;
			}
		}

		public float pixelsPerUnit
		{
			get
			{
				float spritePixelsPerUnit = 100f;
				if (_sprite != null)
				{
					spritePixelsPerUnit = _sprite.pixelsPerUnit;
				}
				if (canvas != null)
				{
					m_CachedReferencePixelsPerUnit = canvas.referencePixelsPerUnit;
				}
				return spritePixelsPerUnit / m_CachedReferencePixelsPerUnit;
			}
		}

		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		public virtual void CalculateLayoutInputVertical()
		{
		}

		public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			return true;
		}

		protected override void OnPopulateMesh(VertexHelper toFill)
		{
			Vector4 outerUV = Vector4.zero;
			Vector4 innerUV = Vector4.zero;
			Vector4 padding = Vector4.zero;
			Vector4 border = Vector4.zero;

			_adjustedScaleUVs = _scaleUVs;
			Rect pixelAdjustedRect = GetPixelAdjustedRect();
			bool hasBorder = false;

			if (_sprite != null)
			{
				outerUV = DataUtility.GetOuterUV(_sprite);
				innerUV = DataUtility.GetInnerUV(_sprite);
				padding = DataUtility.GetPadding(_sprite);
				border = _sprite.border;
				hasBorder = border.sqrMagnitude > 0f;

				if (_projectUVs)
				{
					Vector2 aspectScale = UIUtils.CalculatePreserveAspectRatioScale(
						new Vector2(pixelAdjustedRect.width, pixelAdjustedRect.height),
						new Vector2(_sprite.rect.width, _sprite.rect.height),
						_projectPreserveAspectRatioType);
					_adjustedScaleUVs = new Vector2(aspectScale.x * _scaleUVs.x, aspectScale.y * _scaleUVs.y);
				}
			}

			float ppu = pixelsPerUnit;
			border = GetAdjustedBorders(new Vector4(border.x / ppu, border.y / ppu, border.z / ppu, border.w / ppu), pixelAdjustedRect);
			padding = new Vector4(padding.x / ppu, padding.y / ppu, padding.z / ppu, padding.w / ppu);

			toFill.Clear();

			if (_dropShadowOffset.sqrMagnitude > 0f)
			{
				AddLayer(pixelAdjustedRect, outerUV, innerUV, padding, border, hasBorder, _dropShadowColour, _inflate + _borderWidth, _dropShadowOffset, toFill);
			}

			if (_borderWidth > 0f)
			{
				AddLayer(pixelAdjustedRect, outerUV, innerUV, padding, border, hasBorder, _borderColour, _inflate + _borderWidth, Vector2.zero, toFill);
			}

			AddLayer(pixelAdjustedRect, outerUV, innerUV, padding, border, hasBorder, color, _inflate, Vector2.zero, toFill);

			Vector3 br = _vertScratch[3, 0];
			_bottomRightPosition = new Vector2(br.x, br.y);
		}

		private void AddLayer(Rect rect, Vector4 outer, Vector4 inner, Vector4 padding, Vector4 adjustedBorders, bool hasBorder, Color colour, float inflate, Vector2 offset, VertexHelper toFill)
		{
			float rectHeight = rect.height;
			float rectWidth = rect.width;

			Vector2 tr = new Vector2(
				offset.x + (rectWidth - padding.z) + (_topRightX + inflate),
				offset.y + (rectHeight - padding.w) + (_topRightY + inflate));
			Vector2 tl = new Vector2(
				(padding.x + offset.x) - (_topLeftX + inflate),
				offset.y + (rectHeight - padding.w) + (_topLeftY + inflate));
			Vector2 bl = new Vector2(
				(padding.x + offset.x) - (_bottomLeftX + inflate),
				(padding.y + offset.y) - (_bottomLeftY + inflate));
			Vector2 br = new Vector2(
				offset.x + (rectWidth - padding.z) + (_bottomRightX + inflate),
				(padding.y + offset.y) - (_bottomRightY + inflate));

			Vector2 topVec = tr - tl;
			Vector2 botVec = br - bl;
			float topLen = topVec.magnitude;
			float botLen = botVec.magnitude;
			Vector2 topDir = new Vector2(topVec.x / topLen, topVec.y / topLen);
			Vector2 botDir = new Vector2(botVec.x / botLen, botVec.y / botLen);

			if (_startFillPercentage > 0f || _endfillPercentage < 1f)
			{
				float fixedOffset = adjustedBorders.x + adjustedBorders.z + _minimumSize;
				float usableTopLen = topLen - fixedOffset;
				float usableBotLen = botLen - fixedOffset;

				float startTopDist = _startFillPercentage * usableTopLen;
				tl.x += topDir.x * startTopDist;
				tl.y += topDir.y * startTopDist;

				float startBotDist = _startFillPercentage * usableBotLen;
				bl.x += botDir.x * startBotDist;
				bl.y += botDir.y * startBotDist;

				float endRem = 1f - _endfillPercentage;
				float endTopDist = usableTopLen * endRem;
				tr.x -= topDir.x * endTopDist;
				tr.y -= topDir.y * endTopDist;

				float endBotDist = usableBotLen * endRem;
				br.x -= botDir.x * endBotDist;
				br.y -= botDir.y * endBotDist;
			}

			_vertScratch[0, 0] = new Vector3(bl.x, bl.y, 0f);
			_vertScratch[3, 0] = new Vector3(br.x, br.y, 0f);
			_vertScratch[0, 3] = new Vector3(tl.x, tl.y, 0f);
			_vertScratch[3, 3] = new Vector3(tr.x, tr.y, 0f);

			_UVScratch[0, 0] = new Vector2(outer.x, outer.y);
			_UVScratch[3, 0] = new Vector2(outer.z, outer.y);
			_UVScratch[0, 3] = new Vector2(outer.x, outer.w);
			_UVScratch[3, 3] = new Vector2(outer.z, outer.w);

			int startVertIndex = toFill.currentVertCount;
			Color32 vertColor = colour;

			if (!hasBorder)
			{
				if (_projectUVs)
				{
					_UVScratch[0, 0] = CalculateUV(_vertScratch[0, 0], rect);
					_UVScratch[3, 0] = CalculateUV(_vertScratch[3, 0], rect);
					_UVScratch[0, 3] = CalculateUV(_vertScratch[0, 3], rect);
					_UVScratch[3, 3] = CalculateUV(_vertScratch[3, 3], rect);
				}

				toFill.AddVert(_vertScratch[0, 0], vertColor, AdjustUVs(_UVScratch[0, 0], _offsetUVs, _adjustedScaleUVs));
				toFill.AddVert(_vertScratch[3, 0], vertColor, AdjustUVs(_UVScratch[3, 0], _offsetUVs, _adjustedScaleUVs));
				toFill.AddVert(_vertScratch[0, 3], vertColor, AdjustUVs(_UVScratch[0, 3], _offsetUVs, _adjustedScaleUVs));
				toFill.AddVert(_vertScratch[3, 3], vertColor, AdjustUVs(_UVScratch[3, 3], _offsetUVs, _adjustedScaleUVs));

				toFill.AddTriangle(startVertIndex, startVertIndex + 2, startVertIndex + 3);
				toFill.AddTriangle(startVertIndex + 3, startVertIndex + 1, startVertIndex);
				return;
			}

			Vector2 leftDir = (bl - tl).normalized;
			Vector2 rightDir = (br - tr).normalized;

			Vector3 v10 = new Vector3(bl.x + botDir.x * adjustedBorders.x, bl.y + botDir.y * adjustedBorders.x, 0f);
			Vector3 v20 = new Vector3(br.x - botDir.x * adjustedBorders.z, br.y - botDir.y * adjustedBorders.z, 0f);

			Vector2 leftBotBorder = leftDir * adjustedBorders.y;
			Vector3 v01 = new Vector3(bl.x - leftBotBorder.x, bl.y - leftBotBorder.y, 0f);
			Vector3 v11 = new Vector3(v10.x - leftBotBorder.x, v10.y - leftBotBorder.y, 0f);

			Vector2 rightBotBorder = rightDir * adjustedBorders.y;
			Vector3 v21 = new Vector3(v20.x - rightBotBorder.x, v20.y - rightBotBorder.y, 0f);
			Vector3 v31 = new Vector3(br.x - rightBotBorder.x, br.y - rightBotBorder.y, 0f);

			Vector2 leftTopBorder = leftDir * adjustedBorders.w;
			Vector3 v02 = new Vector3(tl.x + leftTopBorder.x, tl.y + leftTopBorder.y, 0f);
			Vector3 v13 = new Vector3(tl.x + topDir.x * adjustedBorders.x, tl.y + topDir.y * adjustedBorders.x, 0f);
			Vector3 v12 = new Vector3(v13.x + leftTopBorder.x, v13.y + leftTopBorder.y, 0f);

			Vector2 rightTopBorder = rightDir * adjustedBorders.w;
			Vector3 v23 = new Vector3(tr.x - topDir.x * adjustedBorders.z, tr.y - topDir.y * adjustedBorders.z, 0f);
			Vector3 v22 = new Vector3(v23.x + rightTopBorder.x, v23.y + rightTopBorder.y, 0f);
			Vector3 v32 = new Vector3(tr.x + rightTopBorder.x, tr.y + rightTopBorder.y, 0f);

			_vertScratch[1, 0] = v10;
			_vertScratch[2, 0] = v20;
			_vertScratch[0, 1] = v01;
			_vertScratch[1, 1] = v11;
			_vertScratch[2, 1] = v21;
			_vertScratch[3, 1] = v31;
			_vertScratch[0, 2] = v02;
			_vertScratch[1, 2] = v12;
			_vertScratch[2, 2] = v22;
			_vertScratch[3, 2] = v32;
			_vertScratch[1, 3] = v13;
			_vertScratch[2, 3] = v23;

			_UVScratch[1, 0] = new Vector2(inner.x, outer.y);
			_UVScratch[2, 0] = new Vector2(inner.z, outer.y);
			_UVScratch[0, 1] = new Vector2(outer.x, inner.y);
			_UVScratch[1, 1] = new Vector2(inner.x, inner.y);
			_UVScratch[2, 1] = new Vector2(inner.z, inner.y);
			_UVScratch[3, 1] = new Vector2(outer.z, inner.y);
			_UVScratch[0, 2] = new Vector2(outer.x, inner.w);
			_UVScratch[1, 2] = new Vector2(inner.x, inner.w);
			_UVScratch[2, 2] = new Vector2(inner.z, inner.w);
			_UVScratch[3, 2] = new Vector2(outer.z, inner.w);
			_UVScratch[1, 3] = new Vector2(inner.x, outer.w);
			_UVScratch[2, 3] = new Vector2(inner.z, outer.w);

			for (int x = 0; x < 4; x++)
			{
				for (int y = 0; y < 4; y++)
				{
					toFill.AddVert(_vertScratch[x, y], vertColor, AdjustUVs(_UVScratch[x, y], _offsetUVs, _adjustedScaleUVs));
				}
			}

			int rowBase = startVertIndex;
			for (int x = 0; x < 3; x++)
			{
				for (int y = 0; y < 3; y++)
				{
					int v = rowBase + y;
					toFill.AddTriangle(v, v + 4, v + 5);
					toFill.AddTriangle(v + 5, v + 1, v);
				}
				rowBase += 4;
			}
		}

		private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
		{
			Rect rect = rectTransform.rect;
			for (int axis = 0; axis <= 1; axis++)
			{
				if (rect.size[axis] != 0f)
				{
					float scaleRatio = adjustedRect.size[axis] / rect.size[axis];
					border[axis] *= scaleRatio;
					border[axis + 2] *= scaleRatio;
				}
				float combined = border[axis] + border[axis + 2];
				if (combined != 0f && adjustedRect.size[axis] < combined)
				{
					float borderScale = adjustedRect.size[axis] / combined;
					border[axis] *= borderScale;
					border[axis + 2] *= borderScale;
				}
			}
			return border;
		}

		private static Vector2 CalculateUV(Vector3 vert, Rect dimensions)
		{
			float u = (vert.x - dimensions.x) / (dimensions.width - dimensions.x);
			float v = (vert.y - dimensions.y) / (dimensions.height - dimensions.y);
			return new Vector2(u, v);
		}

		private static Vector2 AdjustUVs(Vector2 uvs, Vector2 offset, Vector2 scale)
		{
			return new Vector2(offset.x + uvs.x * scale.x, offset.y + uvs.y * scale.y);
		}

		private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize)
		{
			float spriteRatio = spriteSize.x / spriteSize.y;
			float rectRatio = rect.width / rect.height;
			if (spriteRatio > rectRatio)
			{
				float oldHeight = rect.height;
				rect.height = rect.width * (1f / spriteRatio);
				rect.y += (oldHeight - rect.height) * rectTransform.pivot.y;
			}
			else
			{
				float oldWidth = rect.width;
				rect.width = rect.height * spriteRatio;
				rect.x += (oldWidth - rect.width) * rectTransform.pivot.x;
			}
		}
	}
}
