using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000B23 RID: 2851
public class UITweenActivator
{
	// Token: 0x06005722 RID: 22306 RVA: 0x001C0F08 File Offset: 0x001BF108
	public UITweenActivator(GameObject target, int group = 0, bool includeChildren = true)
	{
		List<UITweener> list = new List<UITweener>((!includeChildren) ? target.GetComponents<UITweener>() : target.GetComponentsInChildren<UITweener>());
		list.RemoveAll((UITweener tweener) => tweener == null || (group >= 0 && tweener.tweenGroup != group));
		this.Tweeners = list.ToArray();
	}

	// Token: 0x06005723 RID: 22307 RVA: 0x001C0F70 File Offset: 0x001BF170
	public UITweenActivator(params UITweener[] tweeners)
	{
		List<UITweener> list = new List<UITweener>(tweeners);
		list.RemoveAll((UITweener tw) => tw == null);
		this.Tweeners = list.ToArray();
	}

	// Token: 0x140000F9 RID: 249
	// (add) Token: 0x06005724 RID: 22308 RVA: 0x001C0FC8 File Offset: 0x001BF1C8
	// (remove) Token: 0x06005725 RID: 22309 RVA: 0x001C0FE4 File Offset: 0x001BF1E4
	public event System.Action onFinished;

	// Token: 0x17000DD5 RID: 3541
	// (get) Token: 0x06005726 RID: 22310 RVA: 0x001C1000 File Offset: 0x001BF200
	// (set) Token: 0x06005727 RID: 22311 RVA: 0x001C1008 File Offset: 0x001BF208
	public UITweener[] Tweeners { get; private set; }

	// Token: 0x17000DD6 RID: 3542
	// (get) Token: 0x06005728 RID: 22312 RVA: 0x001C1014 File Offset: 0x001BF214
	// (set) Token: 0x06005729 RID: 22313 RVA: 0x001C101C File Offset: 0x001BF21C
	public bool PlayingForward { get; private set; }

	// Token: 0x17000DD7 RID: 3543
	// (get) Token: 0x0600572A RID: 22314 RVA: 0x001C1028 File Offset: 0x001BF228
	public bool IsRunning
	{
		get
		{
			return this._activeTweeners.Count > 0;
		}
	}

	// Token: 0x0600572B RID: 22315 RVA: 0x001C1038 File Offset: 0x001BF238
	[ContextMenu("Play Forward")]
	public void PlayForward()
	{
		this.Play(true);
	}

	// Token: 0x0600572C RID: 22316 RVA: 0x001C1044 File Offset: 0x001BF244
	[ContextMenu("Play Reverse")]
	public void PlayReverse()
	{
		this.Play(false);
	}

	// Token: 0x0600572D RID: 22317 RVA: 0x001C1050 File Offset: 0x001BF250
	private void Play(bool forward)
	{
		this.PlayingForward = forward;
		this.ClearActiveTweening();
		for (int i = 0; i < this.Tweeners.Length; i++)
		{
			UITweener uitweener = this.Tweeners[i];
			if (uitweener.gameObject.activeInHierarchy)
			{
				this.ClearDelegateFromPreviousActivators(uitweener.onFinished);
				EventDelegate.Add(uitweener.onFinished, new EventDelegate.Callback(this.OnFinished));
				this._activeTweeners.Add(uitweener);
			}
		}
		if (this._activeTweeners.Count == 0)
		{
			if (this.onFinished != null)
			{
				this.onFinished();
			}
		}
		else
		{
			int j = 0;
			while (j < this._activeTweeners.Count)
			{
				int count = this._activeTweeners.Count;
				UITweener curTweener = this._activeTweeners[j];
				curTweener.tweenFactor = ((!forward) ? 1f : 0f);
				if (UITweener.current != null)
				{
					Coroutines.NextFrame(delegate
					{
						if (curTweener == null)
						{
							return;
						}
						curTweener.Play(forward);
					});
				}
				else
				{
					curTweener.Play(forward);
				}
				if (this._activeTweeners.Count >= count)
				{
					j++;
				}
			}
		}
	}

	// Token: 0x0600572E RID: 22318 RVA: 0x001C11D0 File Offset: 0x001BF3D0
	public void ResetToBeginning()
	{
		this.ClearActiveTweening();
		for (int i = 0; i < this.Tweeners.Length; i++)
		{
			this.Tweeners[i].ResetToBeginning();
			this.Tweeners[i].enabled = false;
		}
	}

	// Token: 0x0600572F RID: 22319 RVA: 0x001C1218 File Offset: 0x001BF418
	public void ForceToEnd()
	{
		this.ClearActiveTweening();
		for (int i = 0; i < this.Tweeners.Length; i++)
		{
			this.Tweeners[i].ResetToBeginning();
			this.Tweeners[i].Sample(1f, false);
			this.Tweeners[i].enabled = false;
		}
	}

	// Token: 0x06005730 RID: 22320 RVA: 0x001C1274 File Offset: 0x001BF474
	private void OnFinished()
	{
		EventDelegate.Remove(UITweener.current.onFinished, new EventDelegate.Callback(this.OnFinished));
		if (this._activeTweeners.Remove(UITweener.current) && this._activeTweeners.Count == 0 && this.onFinished != null)
		{
			this.onFinished();
		}
	}

	// Token: 0x06005731 RID: 22321 RVA: 0x001C12D8 File Offset: 0x001BF4D8
	public void SetDelayTime(float delayTime)
	{
		foreach (UITweener uitweener in this.Tweeners)
		{
			uitweener.delay = delayTime;
		}
	}

	// Token: 0x06005732 RID: 22322 RVA: 0x001C130C File Offset: 0x001BF50C
	public List<GameObject> GetAllGameObjects()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (UITweener uitweener in this.Tweeners)
		{
			GameObject gameObject = uitweener.gameObject;
			if (!list.Contains(gameObject))
			{
				list.Add(gameObject);
			}
		}
		return list;
	}

	// Token: 0x06005733 RID: 22323 RVA: 0x001C135C File Offset: 0x001BF55C
	public void SetGameObjectsInvisible()
	{
		foreach (UITweener uitweener in this.Tweeners)
		{
			UIWidget component = uitweener.gameObject.GetComponent<UIWidget>();
			if (component != null)
			{
				component.alpha = 0f;
			}
			UIPanel component2 = uitweener.gameObject.GetComponent<UIPanel>();
			if (component2 != null)
			{
				component2.alpha = 0f;
			}
		}
	}

	// Token: 0x06005734 RID: 22324 RVA: 0x001C13D4 File Offset: 0x001BF5D4
	private void ClearActiveTweening()
	{
		for (int i = 0; i < this._activeTweeners.Count; i++)
		{
			EventDelegate.Remove(this._activeTweeners[i].onFinished, new EventDelegate.Callback(this.OnFinished));
		}
		this._activeTweeners.Clear();
	}

	// Token: 0x06005735 RID: 22325 RVA: 0x001C142C File Offset: 0x001BF62C
	private void ClearDelegateFromPreviousActivators(List<EventDelegate> events)
	{
		if (events == null || events.Count == 0)
		{
			return;
		}
		events.RemoveAll((EventDelegate del) => del.callback != null && del.callback.Target is UITweenActivator);
	}

	// Token: 0x04005BD0 RID: 23504
	private List<UITweener> _activeTweeners = new List<UITweener>();
}
