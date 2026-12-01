using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformBroadcaster : MonoBehaviour
{
	private Transform m_masterTransform;
	private Vector3 pos;
	private Vector3 scale;
	private Vector3 OrigPos;
	private Vector3 OrigScale;
	private Quaternion rot;
	private Quaternion OrigRot;
	public bool autoFillName;
	public string nameToSearch;
	public string startsWithToSearch;
	public string endsWithToSearch;
	public string containsToSearch;
	public string doesntEqualToSearch;
	public bool active;
	private void OnValidate() { }
	private void Awake() { }
	private void Update() { }
}
