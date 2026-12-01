using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200060F RID: 1551
[Serializable]
public class EZTransition
{
	// Token: 0x06002B54 RID: 11092 RVA: 0x000AE2D4 File Offset: 0x000AC4D4
	public EZTransition(string n)
	{
		this.name = n;
		this.runningAnims = null;
	}

	// Token: 0x06002B55 RID: 11093 RVA: 0x000AE330 File Offset: 0x000AC530
	public void AddTransitionEndDelegate(EZTransition.OnTransitionEndDelegate del)
	{
		this.onEndDelegates = (EZTransition.OnTransitionEndDelegate)Delegate.Combine(this.onEndDelegates, del);
	}

	// Token: 0x06002B56 RID: 11094 RVA: 0x000AE34C File Offset: 0x000AC54C
	public void RemoveTransitionEndDelegate(EZTransition.OnTransitionEndDelegate del)
	{
		this.onEndDelegates = (EZTransition.OnTransitionEndDelegate)Delegate.Remove(this.onEndDelegates, del);
	}

	// Token: 0x06002B57 RID: 11095 RVA: 0x000AE368 File Offset: 0x000AC568
	public void Copy(EZTransition src)
	{
		this.initialized = false;
		if (src.animationTypes == null)
		{
			return;
		}
		this.animationTypes = new EZAnimation.ANIM_TYPE[src.animationTypes.Length];
		src.animationTypes.CopyTo(this.animationTypes, 0);
		this.animParams = new AnimParams[src.animParams.Length];
		for (int i = 0; i < this.animParams.Length; i++)
		{
			this.animParams[i] = new AnimParams(this);
			this.animParams[i].Copy(src.animParams[i]);
		}
	}

	// Token: 0x1700075E RID: 1886
	// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000AE3FC File Offset: 0x000AC5FC
	public EZLinkedList<EZLinkedListNode<GameObject>> SubSubjects
	{
		get
		{
			return this.subSubjects;
		}
	}

	// Token: 0x1700075F RID: 1887
	// (get) Token: 0x06002B59 RID: 11097 RVA: 0x000AE404 File Offset: 0x000AC604
	// (set) Token: 0x06002B5A RID: 11098 RVA: 0x000AE40C File Offset: 0x000AC60C
	public GameObject MainSubject
	{
		get
		{
			return this.mainSubject;
		}
		set
		{
			this.mainSubject = value;
		}
	}

	// Token: 0x06002B5B RID: 11099 RVA: 0x000AE418 File Offset: 0x000AC618
	public void AddSubSubject(GameObject go)
	{
		if (this.subSubjects == null)
		{
			this.subSubjects = new EZLinkedList<EZLinkedListNode<GameObject>>();
		}
		this.subSubjects.Add(new EZLinkedListNode<GameObject>(go));
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x000AE444 File Offset: 0x000AC644
	public void RemoveSubSubject(GameObject go)
	{
		if (this.subSubjects == null)
		{
			return;
		}
		EZLinkedListNode<GameObject> value = this.subSubjects.Current;
		if (this.subSubjects.Rewind())
		{
			while (!(this.subSubjects.Current.val == go))
			{
				if (!this.subSubjects.MoveNext())
				{
					goto IL_6E;
				}
			}
			this.subSubjects.Remove(this.subSubjects.Current);
		}
		IL_6E:
		this.subSubjects.Current = value;
	}

	// Token: 0x06002B5D RID: 11101 RVA: 0x000AE4CC File Offset: 0x000AC6CC
	public void OnAnimEnd(EZAnimation anim)
	{
		EZLinkedListNode<EZAnimation> ezlinkedListNode = (EZLinkedListNode<EZAnimation>)anim.Data;
		if (ezlinkedListNode == null)
		{
			return;
		}
		if (this.runningAnims == null)
		{
			return;
		}
		ezlinkedListNode.val = null;
		this.runningAnims.Remove(ezlinkedListNode);
		this.idleAnims.Add(ezlinkedListNode);
		if (this.onEndDelegates == null || this.forcedStop)
		{
			return;
		}
		EZLinkedListNode<EZAnimation> value = this.runningAnims.Current;
		if (this.runningAnims.Rewind())
		{
			while (this.runningAnims.Current.val.Duration <= 0f)
			{
				if (!this.runningAnims.MoveNext())
				{
					goto IL_A1;
				}
			}
			return;
		}
		IL_A1:
		this.runningAnims.Current = value;
		this.CallEndDelegates();
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x000AE58C File Offset: 0x000AC78C
	public EZLinkedListNode<EZAnimation> AddRunningAnim()
	{
		if (this.runningAnims == null)
		{
			this.runningAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();
			if (this.idleAnims == null)
			{
				this.idleAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();
			}
		}
		EZLinkedListNode<EZAnimation> ezlinkedListNode;
		if (this.idleAnims.Count > 0)
		{
			ezlinkedListNode = this.idleAnims.Head;
			this.idleAnims.Remove(ezlinkedListNode);
		}
		else
		{
			ezlinkedListNode = new EZLinkedListNode<EZAnimation>(null);
		}
		this.runningAnims.Add(ezlinkedListNode);
		return ezlinkedListNode;
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x000AE608 File Offset: 0x000AC808
	public void Start()
	{
		if (this.mainSubject == null)
		{
			if (this.subSubjects == null)
			{
				return;
			}
			if (this.subSubjects.Count < 1)
			{
				return;
			}
		}
		this.StopSafe();
		EZAnimator.instance.AddTransition(this);
		if (this.runningAnims != null)
		{
			if (this.runningAnims.Count >= 1)
			{
				return;
			}
		}
		this.CallEndDelegates();
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x000AE684 File Offset: 0x000AC884
	public void End()
	{
		if (this.runningAnims == null)
		{
			return;
		}
		if (this.runningAnims.Rewind())
		{
			this.forcedStop = true;
			do
			{
				EZLinkedListNode<EZAnimation> ezlinkedListNode = this.runningAnims.Current;
				EZAnimation val = ezlinkedListNode.val;
				if (val != null)
				{
					val.CompletedDelegate = null;
					EZAnimator.instance.StopAnimation(val, true);
				}
				this.runningAnims.Remove(ezlinkedListNode);
				this.idleAnims.Add(ezlinkedListNode);
				ezlinkedListNode.val = null;
			}
			while (this.runningAnims.MoveNext());
			this.forcedStop = false;
			this.CallEndDelegates();
		}
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x000AE71C File Offset: 0x000AC91C
	public void StopSafe()
	{
		if (this.runningAnims == null)
		{
			return;
		}
		EZLinkedListNode<EZAnimation> value = this.runningAnims.Current;
		if (this.runningAnims.Rewind())
		{
			this.forcedStop = true;
			do
			{
				EZLinkedListNode<EZAnimation> ezlinkedListNode = this.runningAnims.Current;
				EZAnimation val = ezlinkedListNode.val;
				if (val != null)
				{
					val.CompletedDelegate = null;
					if (val.Mode == EZAnimation.ANIM_MODE.By)
					{
						EZAnimator.instance.StopAnimation(val, true);
					}
					else
					{
						EZAnimator.instance.StopAnimation(val, false);
					}
				}
				this.runningAnims.Remove(ezlinkedListNode);
				this.idleAnims.Add(ezlinkedListNode);
				ezlinkedListNode.val = null;
			}
			while (this.runningAnims.MoveNext());
			this.forcedStop = false;
			this.CallEndDelegates();
		}
		this.runningAnims.Current = value;
	}

	// Token: 0x06002B62 RID: 11106 RVA: 0x000AE7E8 File Offset: 0x000AC9E8
	public void Pause()
	{
		EZLinkedListIterator<EZLinkedListNode<EZAnimation>> ezlinkedListIterator = this.runningAnims.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.val.paused = true;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B63 RID: 11107 RVA: 0x000AE82C File Offset: 0x000ACA2C
	public void Unpause()
	{
		EZLinkedListIterator<EZLinkedListNode<EZAnimation>> ezlinkedListIterator = this.runningAnims.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.val.paused = false;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06002B64 RID: 11108 RVA: 0x000AE870 File Offset: 0x000ACA70
	protected void CallEndDelegates()
	{
		if (this.forcedStop)
		{
			return;
		}
		if (this.onEndDelegates != null)
		{
			this.onEndDelegates(this);
		}
	}

	// Token: 0x06002B65 RID: 11109 RVA: 0x000AE898 File Offset: 0x000ACA98
	public int Add()
	{
		this.initialized = true;
		List<EZAnimation.ANIM_TYPE> list = new List<EZAnimation.ANIM_TYPE>();
		if (this.animationTypes.Length > 0)
		{
			list.AddRange(this.animationTypes);
		}
		list.Add(EZAnimation.ANIM_TYPE.Translate);
		this.animationTypes = list.ToArray();
		List<AnimParams> list2 = new List<AnimParams>();
		if (this.animParams.Length > 0)
		{
			list2.AddRange(this.animParams);
		}
		list2.Add(new AnimParams(this));
		this.animParams = list2.ToArray();
		return this.animationTypes.Length - 1;
	}

	// Token: 0x06002B66 RID: 11110 RVA: 0x000AE924 File Offset: 0x000ACB24
	public AnimParams AddElement(EZAnimation.ANIM_TYPE type)
	{
		int num = this.Add();
		this.animationTypes[num] = type;
		return this.animParams[num];
	}

	// Token: 0x06002B67 RID: 11111 RVA: 0x000AE94C File Offset: 0x000ACB4C
	public void Remove(int index)
	{
		this.initialized = true;
		List<EZAnimation.ANIM_TYPE> list = new List<EZAnimation.ANIM_TYPE>();
		if (this.animationTypes.Length > 0)
		{
			list.AddRange(this.animationTypes);
		}
		list.RemoveAt(index);
		this.animationTypes = list.ToArray();
		List<AnimParams> list2 = new List<AnimParams>();
		if (this.animParams.Length > 0)
		{
			list2.AddRange(this.animParams);
		}
		list2.RemoveAt(index);
		this.animParams = list2.ToArray();
	}

	// Token: 0x06002B68 RID: 11112 RVA: 0x000AE9C8 File Offset: 0x000ACBC8
	public void SetElementType(int index, EZAnimation.ANIM_TYPE type)
	{
		if (index >= this.animationTypes.Length)
		{
			return;
		}
		if (this.animationTypes[index] != type)
		{
			this.initialized = true;
		}
		this.animationTypes[index] = type;
	}

	// Token: 0x04001A23 RID: 6691
	public string name;

	// Token: 0x04001A24 RID: 6692
	public EZAnimation.ANIM_TYPE[] animationTypes = new EZAnimation.ANIM_TYPE[0];

	// Token: 0x04001A25 RID: 6693
	public AnimParams[] animParams = new AnimParams[0];

	// Token: 0x04001A26 RID: 6694
	[NonSerialized]
	protected EZLinkedList<EZLinkedListNode<EZAnimation>> runningAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();

	// Token: 0x04001A27 RID: 6695
	protected EZLinkedList<EZLinkedListNode<EZAnimation>> idleAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();

	// Token: 0x04001A28 RID: 6696
	[NonSerialized]
	protected GameObject mainSubject;

	// Token: 0x04001A29 RID: 6697
	[NonSerialized]
	protected EZLinkedList<EZLinkedListNode<GameObject>> subSubjects = new EZLinkedList<EZLinkedListNode<GameObject>>();

	// Token: 0x04001A2A RID: 6698
	[NonSerialized]
	protected EZTransition.OnTransitionEndDelegate onEndDelegates;

	// Token: 0x04001A2B RID: 6699
	public bool initialized;

	// Token: 0x04001A2C RID: 6700
	protected bool forcedStop;

	// Token: 0x02000936 RID: 2358
	// (Invoke) Token: 0x06003CA9 RID: 15529
	public delegate void OnTransitionEndDelegate(EZTransition transition);
}
