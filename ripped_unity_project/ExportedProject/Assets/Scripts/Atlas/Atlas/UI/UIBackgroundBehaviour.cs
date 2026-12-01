using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Atlas.Analytics;
using Atlas.Arcade;
using Atlas.Audio;
using Atlas.Contexts;
using Atlas.Debugging;
using Atlas.Definitions;
using Atlas.FrontEnd;
using Atlas.Gameplay;
using Atlas.Gameplay.FTUE;
using Atlas.Gameplay.Kart;
using Atlas.Gameplay.Pickups;
using Atlas.Gameplay.Player;
using Atlas.Gameplay.Usables;
using Atlas.Geometry;
using Atlas.Helpers;
using Atlas.Input;
using Atlas.League;
using Atlas.Lighting;
using Atlas.Maps;
using Atlas.Maths;
using Atlas.Networking;
using Atlas.Rendering;
using Atlas.Save;
using Atlas.Settings;
using Atlas.Stats;
using Atlas.UI;
using Atlas.UI.League;
using Atlas.UI.Screens;
using Cinemachine;
using Code.Atlas.Geometry;
using Core.Actors;
using Core.Analytics;
using Core.Application;
using Core.Assets;
using Core.Audio;
using Core.Cameras;
using Core.Containers;
using Core.Contexts;
using Core.DebugMenu;
using Core.Definitions;
using Core.Environment;
using Core.Input;
using Core.Localisation;
using Core.Networking;
using Core.Scenes;
using Core.Services;
using Core.Settings;
using Core.StateManagement;
using Core.UI2;
using DG.Tweening;
using FMOD;
using FMOD.Studio;
using TMPro;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.Timeline;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using Network = Atlas.Networking.Network;
using NetworkPlayer = Core.Networking.NetworkPlayer;
using ProfilerMarker = Unity.Profiling.ProfilerMarker;
using NetworkEventStanding = Core.Networking.NetworkEventStanding;
using EventInstance = FMOD.Studio.EventInstance;
using Random = Unity.Mathematics.Random;
using Usable = Atlas.Gameplay.Usables.Usable;

namespace Atlas.UI
{
	public class UIBackgroundBehaviour : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
	{
		[Serializable]
		public struct FilledLocation
		{
			public int X;
			public int Y;
		}
		[Serializable]
		public struct Dot
		{
			public Vector2 VertPosition0;
			public Vector2 VertPosition1;
			public Vector2 VertPosition2;
			public Vector2 VertPosition3;
			public Vector2 UV0;
			public Vector2 UV1;
			public Vector2 UV2;
			public Vector2 UV3;
		}
		[SerializeField] private Sprite _sprite;
		[SerializeField] private float _skewX;
		[SerializeField] private Vector2 _offsetUVs;
		[SerializeField] private Vector2 _scaleUVs;
		[SerializeField] private int _gridCountY;
		[SerializeField] private bool _hideBackground;
		[SerializeField] private int _maxDotsFullyVisible;
		[SerializeField] private int _minDotsFullyVisible;
		[SerializeField] private int _maxDotsFlipped;
		[SerializeField] private float _fadeInOutTime;
		[SerializeField] private float _changeLayoutTime;
		[SerializeField] private int _possibleDotLocationCount;
		[SerializeField] private float _removeDotsDistanceFromCenter;
		[SerializeField] private float _fadeInDotsOverDistance;
		[SerializeField] private int _randomSeed;
		private UIBackgroundBehaviour.FilledLocation[] _filledLocations;
		private UIBackgroundBehaviour.Dot[] _dots;
		private float _updateTimer;
		private Color32 _fadeInColour;
		private Color32 _fadeOutColour;
		private bool _fading;
		private int _generatedSeed;
		private float _generatedWidth;
		private float _generatedHeight;
		private int _generatedPossibleDotLocationCount;
		private int _generatedGridCountY;
		private ReorderArray<int> _fullyVisibleDotIndices;
		private ReorderArray<int> _fullyInvisibleDotIndices;
		private ReorderArray<int> _fadingOutDotIndices;
		private ReorderArray<int> _fadingInDotIndices;
		private float m_CachedReferencePixelsPerUnit;
		public Sprite Sprite { set { } }
		public virtual float minWidth { get => default; }
		public virtual float preferredWidth { get => default; }
		public virtual float flexibleWidth { get => default; }
		public virtual float minHeight { get => default; }
		public virtual float preferredHeight { get => default; }
		public virtual float flexibleHeight { get => default; }
		public virtual int layoutPriority { get => default; }
		public override Texture mainTexture { get => default; }
		public float pixelsPerUnit { get => default; }
		public virtual void CalculateLayoutInputHorizontal() { }
		public virtual void CalculateLayoutInputVertical() { }
		public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera) { return default; }
		private void Update() { }
		private void InitDotIndices() { }
		private void UpdateDots() { }
		private void GenerateDots(Vector2 min, Vector2 orgSize) { }
		protected override void OnPopulateMesh(VertexHelper vh) { }
		private void AddDotsToVertexHelper(ReorderArray<int> dotIndices, UIBackgroundBehaviour.Dot[] dots, Color32 colour, VertexHelper vh) { }
		private void AddDotsToVertexHelper(UIBackgroundBehaviour.Dot[] dots, Color32 colour, VertexHelper vh) { }
		private void AddDotToVertexHelper(ref UIBackgroundBehaviour.Dot dot, Color32 colour, VertexHelper vh) { }
		private void AddQuad(Vector2 minCorner, Vector2 maxCorner, Color32 colour32, Vector2 min, Vector2 orgSize, VertexHelper vh) { }
		private UIBackgroundBehaviour.Dot CreateDot(Vector2 minCorner, Vector2 maxCorner, Vector2 min, Vector2 orgSize) { return default; }
		private Vector4 CreateVector4(float x, float y, Vector2 yw) { return default; }
		private Vector4 AdjustUVs(Vector2 uvs, Vector2 offset, Vector2 scale) { return default; }
	}
}
