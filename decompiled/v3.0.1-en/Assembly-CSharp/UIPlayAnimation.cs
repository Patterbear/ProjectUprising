using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x02000113 RID: 275
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Play Animation")]
public class UIPlayAnimation : MonoBehaviour
{
	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000978 RID: 2424 RVA: 0x00054F10 File Offset: 0x00053110
	private bool dualState
	{
		get
		{
			return this.trigger == Trigger.OnPress || this.trigger == Trigger.OnHover;
		}
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x00054F2C File Offset: 0x0005312C
	private void Awake()
	{
		UIButton component = base.GetComponent<UIButton>();
		if (component != null)
		{
			this.dragHighlight = component.dragHighlight;
		}
		if (this.eventReceiver != null && EventDelegate.IsValid(this.onFinished))
		{
			this.eventReceiver = null;
			this.callWhenFinished = null;
		}
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x00054F88 File Offset: 0x00053188
	private void Start()
	{
		this.mStarted = true;
		if (this.target == null && this.animator == null)
		{
			this.animator = base.GetComponentInChildren<Animator>();
		}
		if (this.animator != null)
		{
			if (this.animator.enabled)
			{
				this.animator.enabled = false;
			}
			return;
		}
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<Animation>();
		}
		if (this.target != null && this.target.enabled)
		{
			this.target.enabled = false;
		}
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x00055044 File Offset: 0x00053244
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
		if (UICamera.currentTouch != null)
		{
			if (this.trigger == Trigger.OnPress || this.trigger == Trigger.OnPressTrue)
			{
				this.mActivated = (UICamera.currentTouch.pressed == base.gameObject);
			}
			if (this.trigger == Trigger.OnHover || this.trigger == Trigger.OnHoverTrue)
			{
				this.mActivated = (UICamera.currentTouch.current == base.gameObject);
			}
		}
		UIToggle component = base.GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.OnToggle));
		}
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00055108 File Offset: 0x00053308
	private void OnDisable()
	{
		UIToggle component = base.GetComponent<UIToggle>();
		if (component != null)
		{
			EventDelegate.Remove(component.onChange, new EventDelegate.Callback(this.OnToggle));
		}
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00055140 File Offset: 0x00053340
	private void OnHover(bool isOver)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnHover || (this.trigger == Trigger.OnHoverTrue && isOver) || (this.trigger == Trigger.OnHoverFalse && !isOver))
		{
			this.Play(isOver, this.dualState);
		}
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x00055198 File Offset: 0x00053398
	private void OnPress(bool isPressed)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnPress || (this.trigger == Trigger.OnPressTrue && isPressed) || (this.trigger == Trigger.OnPressFalse && !isPressed))
		{
			this.Play(isPressed, this.dualState);
		}
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x000551F0 File Offset: 0x000533F0
	private void OnClick()
	{
		if (base.enabled && this.trigger == Trigger.OnClick)
		{
			this.Play(true, false);
		}
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x00055210 File Offset: 0x00053410
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == Trigger.OnDoubleClick)
		{
			this.Play(true, false);
		}
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x00055240 File Offset: 0x00053440
	private void OnSelect(bool isSelected)
	{
		if (!base.enabled)
		{
			return;
		}
		if (this.trigger == Trigger.OnSelect || (this.trigger == Trigger.OnSelectTrue && isSelected) || (this.trigger == Trigger.OnSelectFalse && !isSelected))
		{
			this.Play(isSelected, this.dualState);
		}
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x0005529C File Offset: 0x0005349C
	private void OnToggle()
	{
		if (!base.enabled || UIToggle.current == null)
		{
			return;
		}
		if (this.trigger == Trigger.OnActivate || (this.trigger == Trigger.OnActivateTrue && UIToggle.current.value) || (this.trigger == Trigger.OnActivateFalse && !UIToggle.current.value))
		{
			this.Play(UIToggle.current.value, this.dualState);
		}
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x00055320 File Offset: 0x00053520
	private void OnDragOver()
	{
		if (base.enabled && this.dualState)
		{
			if (UICamera.currentTouch.dragged == base.gameObject)
			{
				this.Play(true, true);
			}
			else if (this.dragHighlight && this.trigger == Trigger.OnPress)
			{
				this.Play(true, true);
			}
		}
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x0005538C File Offset: 0x0005358C
	private void OnDragOut()
	{
		if (base.enabled && this.dualState && UICamera.hoveredObject != base.gameObject)
		{
			this.Play(false, true);
		}
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x000553CC File Offset: 0x000535CC
	private void OnDrop(GameObject go)
	{
		if (base.enabled && this.trigger == Trigger.OnPress && UICamera.currentTouch.dragged != base.gameObject)
		{
			this.Play(false, true);
		}
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x00055414 File Offset: 0x00053614
	public void Play(bool forward)
	{
		this.Play(forward, true);
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x00055420 File Offset: 0x00053620
	public void Play(bool forward, bool onlyIfDifferent)
	{
		if (this.target || this.animator)
		{
			if (onlyIfDifferent)
			{
				if (this.mActivated == forward)
				{
					return;
				}
				this.mActivated = forward;
			}
			if (this.clearSelection && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			int num = (int)(-(int)this.playDirection);
			Direction direction = (Direction)((!forward) ? num : ((int)this.playDirection));
			ActiveAnimation activeAnimation = (!this.target) ? ActiveAnimation.Play(this.animator, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished) : ActiveAnimation.Play(this.target, this.clipName, direction, this.ifDisabledOnPlay, this.disableWhenFinished);
			if (activeAnimation != null)
			{
				if (this.resetOnPlay)
				{
					activeAnimation.Reset();
				}
				for (int i = 0; i < this.onFinished.Count; i++)
				{
					EventDelegate.Add(activeAnimation.onFinished, new EventDelegate.Callback(this.OnFinished), true);
				}
			}
		}
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0005554C File Offset: 0x0005374C
	private void OnFinished()
	{
		if (UIPlayAnimation.current == null)
		{
			UIPlayAnimation.current = this;
			EventDelegate.Execute(this.onFinished);
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
			{
				this.eventReceiver.SendMessage(this.callWhenFinished, SendMessageOptions.DontRequireReceiver);
			}
			this.eventReceiver = null;
			UIPlayAnimation.current = null;
		}
	}

	// Token: 0x04000794 RID: 1940
	public static UIPlayAnimation current;

	// Token: 0x04000795 RID: 1941
	public Animation target;

	// Token: 0x04000796 RID: 1942
	public Animator animator;

	// Token: 0x04000797 RID: 1943
	public string clipName;

	// Token: 0x04000798 RID: 1944
	public Trigger trigger;

	// Token: 0x04000799 RID: 1945
	public Direction playDirection = Direction.Forward;

	// Token: 0x0400079A RID: 1946
	public bool resetOnPlay;

	// Token: 0x0400079B RID: 1947
	public bool clearSelection;

	// Token: 0x0400079C RID: 1948
	public EnableCondition ifDisabledOnPlay;

	// Token: 0x0400079D RID: 1949
	public DisableCondition disableWhenFinished;

	// Token: 0x0400079E RID: 1950
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x0400079F RID: 1951
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x040007A0 RID: 1952
	[SerializeField]
	[HideInInspector]
	private string callWhenFinished;

	// Token: 0x040007A1 RID: 1953
	private bool mStarted;

	// Token: 0x040007A2 RID: 1954
	private bool mActivated;

	// Token: 0x040007A3 RID: 1955
	private bool dragHighlight;
}
