using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformOverride : MonoBehaviour
{
	public Vector3 targetPosition;
	public Vector3 targetRotation;
	public Vector3 targetScale;
	public bool overrideAnimation;
	[SerializeField] private bool position;
	[SerializeField] private bool rotation;
	[SerializeField] private bool scale;
	private void Start() { }
	private void LateUpdate() { }
}
