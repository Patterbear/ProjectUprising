using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000611 RID: 1553
public class EZAnimator : MonoBehaviour
{
	// Token: 0x17000760 RID: 1888
	// (get) Token: 0x06002B71 RID: 11121 RVA: 0x000AEA34 File Offset: 0x000ACC34
	public static EZAnimator instance
	{
		get
		{
			if (EZAnimator.s_Instance == null)
			{
				GameObject gameObject = new GameObject("EZAnimator");
				EZAnimator.s_Instance = (EZAnimator)gameObject.AddComponent(typeof(EZAnimator));
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			return EZAnimator.s_Instance;
		}
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x000AEA84 File Offset: 0x000ACC84
	public static bool Exists()
	{
		return EZAnimator.s_Instance != null;
	}

	// Token: 0x06002B73 RID: 11123 RVA: 0x000AEA94 File Offset: 0x000ACC94
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x06002B74 RID: 11124 RVA: 0x000AEA9C File Offset: 0x000ACC9C
	private void OnLevelWasLoaded(int level)
	{
		if (EZAnimator.animations == null)
		{
			return;
		}
	}

	// Token: 0x06002B75 RID: 11125 RVA: 0x000AEAAC File Offset: 0x000ACCAC
	protected static IEnumerator AnimPump(bool isRT)
	{
		float startTime = Time.realtimeSinceStartup;
		EZLinkedListIterator<EZAnimation> i = EZAnimator.animations.Begin();
		EZAnimator.pumpIsDone = false;
		while (EZAnimator.pumpIsRunning)
		{
			float elapsed;
			if (isRT)
			{
				float time = Time.realtimeSinceStartup;
				elapsed = time - startTime;
				startTime = time;
			}
			else
			{
				elapsed = Time.deltaTime;
			}
			i.Begin(EZAnimator.animations);
			while (!i.Done)
			{
				if (!i.Current.Step(elapsed))
				{
					EZAnimation anim = i.Current;
					EZAnimator.animations.Remove(anim);
					EZAnimator.ReturnAnimToPool(anim);
				}
				i.NextNoRemove();
			}
			yield return null;
		}
		EZAnimator.pumpIsDone = true;
		yield break;
	}

	// Token: 0x06002B76 RID: 11126 RVA: 0x000AEAD0 File Offset: 0x000ACCD0
	public void StartAnimationPump()
	{
		if (!EZAnimator.pumpIsRunning)
		{
			EZAnimator.pumpIsRunning = true;
			base.StartCoroutine(this.PumpStarter());
		}
	}

	// Token: 0x06002B77 RID: 11127 RVA: 0x000AEAF0 File Offset: 0x000ACCF0
	public void StartAnimationPump(bool isRT)
	{
		if (!EZAnimator.pumpIsRunning)
		{
			EZAnimator.pumpIsRunning = true;
			base.StartCoroutine(this.PumpStarter(isRT));
		}
	}

	// Token: 0x06002B78 RID: 11128 RVA: 0x000AEB10 File Offset: 0x000ACD10
	protected IEnumerator PumpStarter()
	{
		while (!EZAnimator.pumpIsDone)
		{
			yield return null;
		}
		base.StartCoroutine(EZAnimator.AnimPump(false));
		yield break;
	}

	// Token: 0x06002B79 RID: 11129 RVA: 0x000AEB2C File Offset: 0x000ACD2C
	protected IEnumerator PumpStarter(bool isRT)
	{
		while (!EZAnimator.pumpIsDone)
		{
			yield return null;
		}
		base.StartCoroutine(EZAnimator.AnimPump(isRT));
		yield break;
	}

	// Token: 0x06002B7A RID: 11130 RVA: 0x000AEB58 File Offset: 0x000ACD58
	public static void StopAnimationPump()
	{
	}

	// Token: 0x06002B7B RID: 11131 RVA: 0x000AEB5C File Offset: 0x000ACD5C
	protected EZAnimation CreateNewAnimation(EZAnimation.ANIM_TYPE type)
	{
		switch (type)
		{
		case EZAnimation.ANIM_TYPE.AnimClip:
			return new RunAnimClip();
		case EZAnimation.ANIM_TYPE.Translate:
			return new AnimatePosition();
		case EZAnimation.ANIM_TYPE.PunchPosition:
			return new PunchPosition();
		case EZAnimation.ANIM_TYPE.Crash:
			return new Crash();
		case EZAnimation.ANIM_TYPE.SmoothCrash:
			return new SmoothCrash();
		case EZAnimation.ANIM_TYPE.Shake:
			return new Shake();
		case EZAnimation.ANIM_TYPE.Scale:
			return new AnimateScale();
		case EZAnimation.ANIM_TYPE.PunchScale:
			return new PunchScale();
		case EZAnimation.ANIM_TYPE.Rotate:
			return new AnimateRotation();
		case EZAnimation.ANIM_TYPE.PunchRotation:
			return new PunchRotation();
		case EZAnimation.ANIM_TYPE.ShakeRotation:
			return new ShakeRotation();
		case EZAnimation.ANIM_TYPE.CrashRotation:
			return new CrashRotation();
		case EZAnimation.ANIM_TYPE.FadeAudio:
			return new FadeAudio();
		case EZAnimation.ANIM_TYPE.TuneAudio:
			return new TuneAudio();
		}
		return null;
	}

	// Token: 0x06002B7C RID: 11132 RVA: 0x000AEC10 File Offset: 0x000ACE10
	public EZAnimation GetAnimation(EZAnimation.ANIM_TYPE type)
	{
		EZLinkedList<EZAnimation> ezlinkedList;
		if (EZAnimator.freeAnimPool.TryGetValue(type, out ezlinkedList) && !ezlinkedList.Empty)
		{
			EZAnimation head = ezlinkedList.Head;
			ezlinkedList.Remove(head);
			return head;
		}
		return this.CreateNewAnimation(type);
	}

	// Token: 0x06002B7D RID: 11133 RVA: 0x000AEC54 File Offset: 0x000ACE54
	protected static void ReturnAnimToPool(EZAnimation anim)
	{
		anim.Clear();
		EZLinkedList<EZAnimation> ezlinkedList;
		if (!EZAnimator.freeAnimPool.TryGetValue(anim.type, out ezlinkedList))
		{
			ezlinkedList = new EZLinkedList<EZAnimation>();
			EZAnimator.freeAnimPool.Add(anim.type, ezlinkedList);
		}
		ezlinkedList.Add(anim);
	}

	// Token: 0x06002B7E RID: 11134 RVA: 0x000AEC9C File Offset: 0x000ACE9C
	public void AddAnimation(EZAnimation a)
	{
		if (!a.running)
		{
			EZAnimator.animations.Add(a);
			a.running = true;
		}
		this.StartAnimationPump();
	}

	// Token: 0x06002B7F RID: 11135 RVA: 0x000AECC4 File Offset: 0x000ACEC4
	public void AddAnimation(EZAnimation a, bool isRT)
	{
		if (!a.running)
		{
			EZAnimator.animations.Add(a);
			a.running = true;
		}
		this.StartAnimationPump(isRT);
	}

	// Token: 0x06002B80 RID: 11136 RVA: 0x000AECF8 File Offset: 0x000ACEF8
	public void AddTransition(EZTransition t)
	{
		if (t.animationTypes == null)
		{
			return;
		}
		for (int i = 0; i < t.animationTypes.Length; i++)
		{
			EZAnimation.ANIM_TYPE anim_TYPE = t.animationTypes[i];
			if (anim_TYPE == EZAnimation.ANIM_TYPE.FadeSprite || anim_TYPE == EZAnimation.ANIM_TYPE.FadeText || anim_TYPE == EZAnimation.ANIM_TYPE.FadeMaterial || anim_TYPE == EZAnimation.ANIM_TYPE.AnimClip)
			{
				EZLinkedList<EZLinkedListNode<GameObject>> subSubjects = t.SubSubjects;
				if (subSubjects.Rewind())
				{
					do
					{
						EZAnimation animation = this.GetAnimation(anim_TYPE);
						t.animParams[i].transition = t;
						if (!animation.Start(subSubjects.Current.val, t.animParams[i]))
						{
							EZAnimator.ReturnAnimToPool(animation);
						}
						else if (animation.running)
						{
							EZLinkedListNode<EZAnimation> ezlinkedListNode = t.AddRunningAnim();
							ezlinkedListNode.val = animation;
							animation.Data = ezlinkedListNode;
						}
					}
					while (subSubjects.MoveNext());
				}
			}
			if (!(t.MainSubject == null))
			{
				EZAnimation animation = this.GetAnimation(anim_TYPE);
				t.animParams[i].transition = t;
				if (!animation.Start(t.MainSubject, t.animParams[i]))
				{
					EZAnimator.ReturnAnimToPool(animation);
				}
				else if (animation.running)
				{
					EZLinkedListNode<EZAnimation> ezlinkedListNode = t.AddRunningAnim();
					ezlinkedListNode.val = animation;
					animation.Data = ezlinkedListNode;
				}
			}
		}
	}

	// Token: 0x06002B81 RID: 11137 RVA: 0x000AEE44 File Offset: 0x000AD044
	public void StopAnimation(EZAnimation a)
	{
		this.StopAnimation(a, false);
	}

	// Token: 0x06002B82 RID: 11138 RVA: 0x000AEE50 File Offset: 0x000AD050
	public void StopAnimation(EZAnimation a, bool end)
	{
		if (!a.running)
		{
			return;
		}
		if (end)
		{
			a._end();
		}
		else
		{
			a._stop();
		}
		EZAnimator.animations.Remove(a);
		EZAnimator.ReturnAnimToPool(a);
		if (EZAnimator.animations.Empty)
		{
			EZAnimator.StopAnimationPump();
		}
	}

	// Token: 0x06002B83 RID: 11139 RVA: 0x000AEEA8 File Offset: 0x000AD0A8
	public void Stop(object obj)
	{
		this.Stop(obj, false);
	}

	// Token: 0x06002B84 RID: 11140 RVA: 0x000AEEB4 File Offset: 0x000AD0B4
	public void Stop(object obj, bool end)
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			if (ezlinkedListIterator.Current.GetSubject() == obj)
			{
				EZAnimation ezanimation = ezlinkedListIterator.Current;
				if (ezanimation.running)
				{
					if (end)
					{
						ezanimation._end();
					}
					else
					{
						ezanimation._stop();
					}
					EZAnimator.animations.Remove(ezanimation);
					EZAnimator.ReturnAnimToPool(ezanimation);
				}
			}
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B85 RID: 11141 RVA: 0x000AEF30 File Offset: 0x000AD130
	public void Stop(object obj, EZAnimation.ANIM_TYPE type, bool end)
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			if (ezlinkedListIterator.Current.GetSubject() == obj && ezlinkedListIterator.Current.type == type)
			{
				EZAnimation ezanimation = ezlinkedListIterator.Current;
				if (ezanimation.running)
				{
					if (end)
					{
						ezanimation._end();
					}
					else
					{
						ezanimation._stop();
					}
					EZAnimator.animations.Remove(ezanimation);
					EZAnimator.ReturnAnimToPool(ezanimation);
				}
			}
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B86 RID: 11142 RVA: 0x000AEFBC File Offset: 0x000AD1BC
	public void End(object obj)
	{
		this.Stop(obj, true);
	}

	// Token: 0x06002B87 RID: 11143 RVA: 0x000AEFC8 File Offset: 0x000AD1C8
	public void EndAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.End();
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B88 RID: 11144 RVA: 0x000AF004 File Offset: 0x000AD204
	public void StopAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.Stop();
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B89 RID: 11145 RVA: 0x000AF040 File Offset: 0x000AD240
	public void PauseAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.paused = true;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B8A RID: 11146 RVA: 0x000AF07C File Offset: 0x000AD27C
	public void UnpauseAll()
	{
		EZLinkedListIterator<EZAnimation> ezlinkedListIterator = EZAnimator.animations.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.paused = false;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B8B RID: 11147 RVA: 0x000AF0B8 File Offset: 0x000AD2B8
	public static int GetNumAnimations()
	{
		return EZAnimator.animations.Count;
	}

	// Token: 0x04001A2D RID: 6701
	private static EZAnimator s_Instance = null;

	// Token: 0x04001A2E RID: 6702
	protected static Dictionary<EZAnimation.ANIM_TYPE, EZLinkedList<EZAnimation>> freeAnimPool = new Dictionary<EZAnimation.ANIM_TYPE, EZLinkedList<EZAnimation>>();

	// Token: 0x04001A2F RID: 6703
	protected static EZLinkedList<EZAnimation> animations = new EZLinkedList<EZAnimation>();

	// Token: 0x04001A30 RID: 6704
	protected static bool pumpIsRunning = false;

	// Token: 0x04001A31 RID: 6705
	protected static bool pumpIsDone = true;
}
