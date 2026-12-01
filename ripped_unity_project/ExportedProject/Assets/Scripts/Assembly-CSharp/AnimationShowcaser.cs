using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[Serializable]
public class AnimInstruction
{
	public enum InstructionType
	{
		Float = 0,
		Trigger = 1,
		Int = 2,
		Bool = 3,
		UIText = 4,
		LayerWeight = 5,
	}

	public string id;
	public InstructionType instructionType;
	public float floatFromValue;
	public float floatToValue;
	public int intValue;
	public float floatLerpTime;
	public float instructionTime;
	public bool boolValue;
	public int layerIndex;
}

public class AnimationShowcaser : MonoBehaviour
{
	private Animator[] m_animators;
	public TextMeshPro m_uiText;
	public AnimInstruction[] m_animInstructions;
	private float m_timer;
	private AnimInstruction m_currentInstruction;
	private int m_instructionIndex;
	private bool m_playing;
	public bool Playing { get => default; }
	public void StartSequence() { }
	public void StopSequence() { }
	private void Update() { }
	private void TriggerInstruction(AnimInstruction thisInstruction) { }
	private IEnumerator LerpFloatInstruction(Animator animator, AnimInstruction thisInstruction) { return default; }
	private IEnumerator LerpLayerWeightInstruction(Animator animator, AnimInstruction thisInstruction) { return default; }
}
