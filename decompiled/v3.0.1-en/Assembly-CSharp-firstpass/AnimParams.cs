using System;
using UnityEngine;

// Token: 0x02000624 RID: 1572
[Serializable]
public class AnimParams
{
	// Token: 0x06002C5A RID: 11354 RVA: 0x000B3428 File Offset: 0x000B1628
	public AnimParams(EZTransition trans)
	{
		this.m_transition = trans;
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x000B3460 File Offset: 0x000B1660
	public void Copy(AnimParams src)
	{
		this.mode = src.mode;
		this.delay = src.delay;
		this.duration = src.duration;
		this.easing = src.easing;
		this.color = src.color;
		this.vec = src.vec;
		this.axis = src.axis;
		this.floatVal = src.floatVal;
		this.color2 = src.color2;
		this.vec2 = src.vec2;
		this.floatVal2 = src.floatVal2;
		this.strVal = src.strVal;
		this.pingPong = src.pingPong;
		this.repeatDelay = src.repeatDelay;
		this.restartOnRepeat = src.restartOnRepeat;
	}

	// Token: 0x17000769 RID: 1897
	// (get) Token: 0x06002C5C RID: 11356 RVA: 0x000B3524 File Offset: 0x000B1724
	// (set) Token: 0x06002C5D RID: 11357 RVA: 0x000B352C File Offset: 0x000B172C
	public EZTransition transition
	{
		get
		{
			return this.m_transition;
		}
		set
		{
			this.m_transition = value;
		}
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x000B3538 File Offset: 0x000B1738
	public virtual void DrawGUI(EZAnimation.ANIM_TYPE type, GameObject go, IGUIHelper gui, bool inspector)
	{
		float pixels = 0f;
		float pixels2 = 0f;
		bool changed = GUI.changed;
		GUI.changed = false;
		this.delay = gui.FloatField("Delay:", this.delay);
		if (!inspector)
		{
			GUILayout.Space(pixels);
		}
		this.duration = gui.FloatField("Duration:", this.duration);
		if (this.duration < 0f)
		{
			this.repeatDelay = GUILayout.Toggle(this.repeatDelay, new GUIContent("Rep. Delay", "Repeats the delay on each loop iteration"), new GUILayoutOption[0]);
			if (type != EZAnimation.ANIM_TYPE.AnimClip || type != EZAnimation.ANIM_TYPE.Crash || type != EZAnimation.ANIM_TYPE.CrashRotation || type != EZAnimation.ANIM_TYPE.PunchPosition || type != EZAnimation.ANIM_TYPE.PunchRotation || type != EZAnimation.ANIM_TYPE.PunchScale || type != EZAnimation.ANIM_TYPE.Shake || type != EZAnimation.ANIM_TYPE.ShakeRotation || type != EZAnimation.ANIM_TYPE.SmoothCrash)
			{
				this.pingPong = GUILayout.Toggle(this.pingPong, new GUIContent("PingPong", "Ping-Pong: Causes the animated value to go back and forth as it loops."), new GUILayoutOption[0]);
			}
		}
		if (!inspector)
		{
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.Space(pixels2);
		}
		if (type == EZAnimation.ANIM_TYPE.FadeMaterial || type == EZAnimation.ANIM_TYPE.FadeSprite || type == EZAnimation.ANIM_TYPE.FadeAudio || type == EZAnimation.ANIM_TYPE.TuneAudio || type == EZAnimation.ANIM_TYPE.FadeText || type == EZAnimation.ANIM_TYPE.Rotate || type == EZAnimation.ANIM_TYPE.Scale || type == EZAnimation.ANIM_TYPE.Translate)
		{
			this.easing = (EZAnimation.EASING_TYPE)gui.EnumField("Easing:", this.easing);
		}
		if (!inspector)
		{
			GUILayout.Space(pixels);
		}
		if (type == EZAnimation.ANIM_TYPE.FadeMaterial || type == EZAnimation.ANIM_TYPE.FadeSprite || type == EZAnimation.ANIM_TYPE.FadeAudio || type == EZAnimation.ANIM_TYPE.TuneAudio || type == EZAnimation.ANIM_TYPE.FadeText || type == EZAnimation.ANIM_TYPE.Rotate || type == EZAnimation.ANIM_TYPE.Scale || type == EZAnimation.ANIM_TYPE.Translate)
		{
			this.mode = (EZAnimation.ANIM_MODE)gui.EnumField("Mode:", this.mode);
		}
		if (this.duration < 0f && (type == EZAnimation.ANIM_TYPE.FadeMaterial || type == EZAnimation.ANIM_TYPE.FadeSprite || type == EZAnimation.ANIM_TYPE.FadeAudio || type == EZAnimation.ANIM_TYPE.TuneAudio || type == EZAnimation.ANIM_TYPE.FadeText || type == EZAnimation.ANIM_TYPE.Rotate || type == EZAnimation.ANIM_TYPE.Scale || type == EZAnimation.ANIM_TYPE.Translate))
		{
			this.restartOnRepeat = GUILayout.Toggle(this.restartOnRepeat, new GUIContent("Restart on Loop", "Resets the starting value on each loop iteration. Set this to false if you want something like continuous movement in the same direction without going back to the starting point."), new GUILayoutOption[0]);
		}
		if (!inspector)
		{
			GUILayout.EndHorizontal();
		}
		switch (type)
		{
		case EZAnimation.ANIM_TYPE.AnimClip:
			this.strVal = gui.TextField("Anim Clip:", this.strVal);
			if (!inspector)
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				this.floatVal = Mathf.Clamp01(gui.FloatField("Blend Weight:", this.floatVal));
				GUILayout.Space(15f);
				this.floatVal = GUILayout.HorizontalSlider(this.floatVal, 0f, 1f, new GUILayoutOption[]
				{
					GUILayout.Width(200f)
				});
				GUILayout.EndHorizontal();
			}
			else
			{
				this.floatVal = Mathf.Clamp01(gui.FloatField("Blend Weight:", this.floatVal));
			}
			break;
		case EZAnimation.ANIM_TYPE.FadeSprite:
		case EZAnimation.ANIM_TYPE.FadeMaterial:
		case EZAnimation.ANIM_TYPE.FadeText:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.color = gui.ColorField("Start Color:", this.color);
				this.color2 = gui.ColorField("End Color:", this.color2);
			}
			else
			{
				this.color = gui.ColorField("Color:", this.color);
			}
			break;
		case EZAnimation.ANIM_TYPE.Translate:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.vec = gui.Vector3Field("Start Pos:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localPosition;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localPosition = this.vec;
				}
				GUILayout.EndHorizontal();
				this.vec2 = gui.Vector3Field("End Pos:", this.vec2);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec2 = go.transform.localPosition;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localPosition = this.vec2;
				}
				GUILayout.EndHorizontal();
			}
			else if (this.mode == EZAnimation.ANIM_MODE.By)
			{
				this.vec = gui.Vector3Field("Vector:", this.vec);
			}
			else
			{
				this.vec = gui.Vector3Field("Pos:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localPosition;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localPosition = this.vec;
				}
				GUILayout.EndHorizontal();
			}
			break;
		case EZAnimation.ANIM_TYPE.PunchPosition:
		case EZAnimation.ANIM_TYPE.Crash:
		case EZAnimation.ANIM_TYPE.PunchScale:
		case EZAnimation.ANIM_TYPE.PunchRotation:
			this.vec = gui.Vector3Field("Magnitude:", this.vec);
			break;
		case EZAnimation.ANIM_TYPE.SmoothCrash:
		case EZAnimation.ANIM_TYPE.CrashRotation:
			this.vec = gui.Vector3Field("Magnitude:", this.vec);
			this.vec2 = gui.Vector3Field("Oscillations:", this.vec2);
			break;
		case EZAnimation.ANIM_TYPE.Shake:
		case EZAnimation.ANIM_TYPE.ShakeRotation:
			this.vec = gui.Vector3Field("Magnitude:", this.vec);
			this.floatVal = gui.FloatField("Oscillations:", this.floatVal);
			break;
		case EZAnimation.ANIM_TYPE.Scale:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.vec = gui.Vector3Field("Start Scale:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localScale;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localScale = this.vec;
				}
				GUILayout.EndHorizontal();
				this.vec2 = gui.Vector3Field("End Scale:", this.vec2);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec2 = go.transform.localScale;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localScale = this.vec2;
				}
				GUILayout.EndHorizontal();
			}
			else
			{
				this.vec = gui.Vector3Field("Scale:", this.vec);
				if (this.mode == EZAnimation.ANIM_MODE.To)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
					{
						this.vec = go.transform.localScale;
						GUI.changed = true;
					}
					if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
					{
						go.transform.localScale = this.vec;
					}
					GUILayout.EndHorizontal();
				}
			}
			break;
		case EZAnimation.ANIM_TYPE.Rotate:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.vec = gui.Vector3Field("Start Angles:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localEulerAngles;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localEulerAngles = this.vec;
				}
				GUILayout.EndHorizontal();
				this.vec2 = gui.Vector3Field("End Angles:", this.vec2);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec2 = go.transform.localEulerAngles;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localEulerAngles = this.vec2;
				}
				GUILayout.EndHorizontal();
			}
			else
			{
				this.vec = gui.Vector3Field("Angles:", this.vec);
				if (this.mode == EZAnimation.ANIM_MODE.To)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
					{
						this.vec = go.transform.localEulerAngles;
						GUI.changed = true;
					}
					if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
					{
						go.transform.localEulerAngles = this.vec;
					}
					GUILayout.EndHorizontal();
				}
			}
			break;
		case EZAnimation.ANIM_TYPE.FadeAudio:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.floatVal = gui.FloatField("Start Volume:", this.floatVal);
				this.floatVal2 = gui.FloatField("End Volume:", this.floatVal2);
			}
			else
			{
				this.floatVal = gui.FloatField("Volume:", this.floatVal);
			}
			break;
		case EZAnimation.ANIM_TYPE.TuneAudio:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.floatVal = gui.FloatField("Start pitch:", this.floatVal);
				this.floatVal2 = gui.FloatField("End pitch:", this.floatVal2);
			}
			else
			{
				this.floatVal = gui.FloatField("Pitch:", this.floatVal);
			}
			break;
		}
		if (GUI.changed)
		{
			this.m_transition.initialized = true;
		}
		GUI.changed = (changed || GUI.changed);
	}

	// Token: 0x04001AE2 RID: 6882
	public EZAnimation.ANIM_MODE mode = EZAnimation.ANIM_MODE.To;

	// Token: 0x04001AE3 RID: 6883
	public float delay;

	// Token: 0x04001AE4 RID: 6884
	public float duration;

	// Token: 0x04001AE5 RID: 6885
	public bool pingPong;

	// Token: 0x04001AE6 RID: 6886
	public bool restartOnRepeat;

	// Token: 0x04001AE7 RID: 6887
	public bool repeatDelay;

	// Token: 0x04001AE8 RID: 6888
	public EZAnimation.EASING_TYPE easing;

	// Token: 0x04001AE9 RID: 6889
	[NonSerialized]
	protected EZTransition m_transition;

	// Token: 0x04001AEA RID: 6890
	public Color color = Color.white;

	// Token: 0x04001AEB RID: 6891
	public Color color2 = Color.white;

	// Token: 0x04001AEC RID: 6892
	public Vector3 vec;

	// Token: 0x04001AED RID: 6893
	public Vector3 vec2;

	// Token: 0x04001AEE RID: 6894
	public Vector3 axis;

	// Token: 0x04001AEF RID: 6895
	public float floatVal;

	// Token: 0x04001AF0 RID: 6896
	public float floatVal2;

	// Token: 0x04001AF1 RID: 6897
	public string strVal = string.Empty;
}
