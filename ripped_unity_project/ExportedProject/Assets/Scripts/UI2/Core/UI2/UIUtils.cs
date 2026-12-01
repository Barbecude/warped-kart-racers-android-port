using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Core.UI2
{
	public static class UIUtils
	{
		public enum PreserveAspectRatioType
		{
			None = 0,
			ScaleToFill = 1,
			ScaleToFit = 2
		}

		private static Vector3[] corners = new Vector3[4];

		public static bool TryGetScreenBehaviourFromGameObject(GameObject gameObject, out UIScreenBehaviour behaviour)
		{
			if (gameObject)
			{
				behaviour = gameObject.GetComponentInParent<UIScreenBehaviour>(true);
				return behaviour;
			}

			behaviour = null;
			return false;
		}

		public static bool TryGetScreenLayerFromGameObject(GameObject gameObject, out int layerIndex)
		{
			if (TryGetScreenBehaviourFromGameObject(gameObject, out UIScreenBehaviour behaviour))
			{
				layerIndex = behaviour.LayerIndex;
				return true;
			}

			layerIndex = 0;
			return false;
		}

		public static int GetScreenLayerFromGameObject(GameObject gameObject)
		{
			return TryGetScreenLayerFromGameObject(gameObject, out int layerIndex) ? layerIndex : 0;
		}

		public static Vector2 CalculatePreserveAspectRatioScale(
			Vector2 destinationDimensions,
			Vector2 sourceDimensions,
			PreserveAspectRatioType preserveAspectRatioType)
		{
			if (preserveAspectRatioType == PreserveAspectRatioType.None)
			{
				return Vector2.one;
			}

			float ratio = (sourceDimensions.x / sourceDimensions.y) / (destinationDimensions.x / destinationDimensions.y);
			float invRatio = 1f / ratio;

			if ((preserveAspectRatioType == PreserveAspectRatioType.ScaleToFill && invRatio > 1f) ||
				(preserveAspectRatioType == PreserveAspectRatioType.ScaleToFit && invRatio < 1f))
			{
				return new Vector2(1f, 1f / invRatio);
			}

			return new Vector2(invRatio, 1f);
		}

		public static Vector4 CalculateCentredSTCoordsForScaleFactor(Vector2 scale)
		{
			float z = (1f - 1f / scale.x) * -0.5f * scale.x;
			float w = (1f - 1f / scale.y) * -0.5f * scale.y;
			return new Vector4(scale.x, scale.y, z, w);
		}

		public static string GetSizeFormattedProgressString(int currentValue, int maxValue, float currentValueSizePercent)
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("<size=");
			sb.Append(currentValueSizePercent);
			sb.Append("%>");
			sb.Append(currentValue);
			sb.Append("</size>/");
			sb.Append(maxValue);
			return sb.ToString();
		}

		public static Bounds TransformBoundsTo(this RectTransform source, Transform target)
		{
			Bounds result = default(Bounds);
			if (source != null)
			{
				source.GetWorldCorners(corners);
				Matrix4x4 worldToLocal = target.worldToLocalMatrix;

				Vector3 min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
				Vector3 max = new Vector3(float.MinValue, float.MinValue, float.MinValue);

				for (int i = 0; i < 4; i++)
				{
					Vector3 pt = worldToLocal.MultiplyPoint3x4(corners[i]);
					min = Vector3.Min(pt, min);
					max = Vector3.Max(pt, max);
				}

				result = new Bounds(min, Vector3.zero);
				result.Encapsulate(max);
			}

			return result;
		}

		public static float NormalizeScrollDistance(this ScrollRect scrollRect, int axis, float distance)
		{
			RectTransform viewport = scrollRect.viewport;
			RectTransform viewRect = viewport != null ? viewport : scrollRect.GetComponent<RectTransform>();
			Bounds viewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);
			Bounds contentBounds = scrollRect.content != null
				? scrollRect.content.TransformBoundsTo(viewRect)
				: new Bounds();

			return distance / (contentBounds.size[axis] - viewBounds.size[axis]);
		}

		public static float ScrollTargetNormalizedPosition(this ScrollRect scrollRect, RectTransform target, RectTransform.Axis axis = RectTransform.Axis.Horizontal)
		{
			RectTransform viewport = scrollRect.viewport;
			if (viewport == null)
			{
				viewport = scrollRect.GetComponent<RectTransform>();
			}

			Bounds targetBounds = target.TransformBoundsTo(viewport);
			Vector2 viewCenter = viewport.rect.center;

			if (axis == RectTransform.Axis.Vertical)
			{
				float delta = viewCenter.y - targetBounds.center.y;
				float normalizedDelta = scrollRect.NormalizeScrollDistance(1, delta);
				return Mathf.Clamp01(scrollRect.verticalNormalizedPosition - normalizedDelta);
			}
			else
			{
				float delta = viewCenter.x - targetBounds.center.x;
				float normalizedDelta = scrollRect.NormalizeScrollDistance(0, delta);
				return Mathf.Clamp01(scrollRect.horizontalNormalizedPosition - normalizedDelta);
			}
		}

		public static void SnapToCenter(this ScrollRect scrollRect, RectTransform target, RectTransform.Axis axis = RectTransform.Axis.Horizontal)
		{
			float pos = scrollRect.ScrollTargetNormalizedPosition(target, axis);
			if (axis == RectTransform.Axis.Vertical)
			{
				scrollRect.verticalNormalizedPosition = pos;
			}
			else
			{
				scrollRect.horizontalNormalizedPosition = pos;
			}
		}

		public static Rect GetWorldRect(RectTransform rt)
		{
			Vector3[] worldCorners = new Vector3[4];
			rt.GetWorldCorners(worldCorners);
			Vector3 bottomLeft = worldCorners[0];
			Vector3 topRight = worldCorners[2];
			return new Rect(bottomLeft, topRight - bottomLeft);
		}

		public static bool RectContainsRectHorizontally(RectTransform lhsRect, RectTransform rhsRect)
		{
			Rect outer = GetWorldRect(lhsRect);
			Rect inner = GetWorldRect(rhsRect);
			return outer.Contains(new Vector2(inner.xMin, inner.center.y))
				&& outer.Contains(new Vector2(inner.xMax, inner.center.y));
		}
	}
}
