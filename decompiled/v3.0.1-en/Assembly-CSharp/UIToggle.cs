using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x02000128 RID: 296
[AddComponentMenu("NGUI/Interaction/Toggle")]
[ExecuteInEditMode]
public class UIToggle : UIWidgetContainer
{
	// Token: 0x17000106 RID: 262
	// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0005AB18 File Offset: 0x00058D18
	// (set) Token: 0x06000A2C RID: 2604 RVA: 0x0005AB38 File Offset: 0x00058D38
	public bool value
	{
		get
		{
			return (!this.mStarted) ? this.startsActive : this.mIsActive;
		}
		set
		{
			if (!this.mStarted)
			{
				this.startsActive = value;
			}
			else if (this.group == 0 || value || this.optionCanBeNone || !this.mStarted)
			{
				this.Set(value);
			}
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0005AB8C File Offset: 0x00058D8C
	// (set) Token: 0x06000A2E RID: 2606 RVA: 0x0005AB94 File Offset: 0x00058D94
	[Obsolete("Use 'value' instead")]
	public bool isChecked
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x06000A2F RID: 2607 RVA: 0x0005ABA0 File Offset: 0x00058DA0
	public static UIToggle GetActiveToggle(int group)
	{
		for (int i = 0; i < UIToggle.list.size; i++)
		{
			UIToggle uitoggle = UIToggle.list[i];
			if (uitoggle != null && uitoggle.group == group && uitoggle.mIsActive)
			{
				return uitoggle;
			}
		}
		return null;
	}

	// Token: 0x06000A30 RID: 2608 RVA: 0x0005ABFC File Offset: 0x00058DFC
	private void OnEnable()
	{
		UIToggle.list.Add(this);
	}

	// Token: 0x06000A31 RID: 2609 RVA: 0x0005AC0C File Offset: 0x00058E0C
	private void OnDisable()
	{
		UIToggle.list.Remove(this);
	}

	// Token: 0x06000A32 RID: 2610 RVA: 0x0005AC1C File Offset: 0x00058E1C
	private void Start()
	{
		if (this.startsChecked)
		{
			this.startsChecked = false;
			this.startsActive = true;
		}
		if (!Application.isPlaying)
		{
			if (this.checkSprite != null && this.activeSprite == null)
			{
				this.activeSprite = this.checkSprite;
				this.checkSprite = null;
			}
			if (this.checkAnimation != null && this.activeAnimation == null)
			{
				this.activeAnimation = this.checkAnimation;
				this.checkAnimation = null;
			}
			if (Application.isPlaying && this.activeSprite != null)
			{
				this.activeSprite.alpha = ((!this.startsActive) ? 0f : 1f);
			}
			if (EventDelegate.IsValid(this.onChange))
			{
				this.eventReceiver = null;
				this.functionName = null;
			}
		}
		else
		{
			this.mIsActive = !this.startsActive;
			this.mStarted = true;
			bool flag = this.instantTween;
			this.instantTween = true;
			this.Set(this.startsActive);
			this.instantTween = flag;
		}
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x0005AD50 File Offset: 0x00058F50
	private void OnClick()
	{
		if (base.enabled)
		{
			this.value = !this.value;
		}
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0005AD6C File Offset: 0x00058F6C
	private void Set(bool state)
	{
		if (!this.mStarted)
		{
			this.mIsActive = state;
			this.startsActive = state;
			if (this.activeSprite != null)
			{
				this.activeSprite.alpha = ((!state) ? 0f : 1f);
			}
		}
		else if (this.mIsActive != state)
		{
			if (this.group != 0 && state)
			{
				int i = 0;
				int size = UIToggle.list.size;
				while (i < size)
				{
					UIToggle uitoggle = UIToggle.list[i];
					if (uitoggle != this && uitoggle.group == this.group)
					{
						uitoggle.Set(false);
					}
					if (UIToggle.list.size != size)
					{
						size = UIToggle.list.size;
						i = 0;
					}
					else
					{
						i++;
					}
				}
			}
			this.mIsActive = state;
			if (this.activeSprite != null)
			{
				if (this.instantTween || !NGUITools.GetActive(this))
				{
					this.activeSprite.alpha = ((!this.mIsActive) ? 0f : 1f);
				}
				else
				{
					TweenAlpha.Begin(this.activeSprite.gameObject, 0.15f, (!this.mIsActive) ? 0f : 1f);
				}
			}
			if (UIToggle.current == null)
			{
				UIToggle.current = this;
				if (EventDelegate.IsValid(this.onChange))
				{
					EventDelegate.Execute(this.onChange);
				}
				else if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
				{
					this.eventReceiver.SendMessage(this.functionName, this.mIsActive, SendMessageOptions.DontRequireReceiver);
				}
				UIToggle.current = null;
			}
			if (this.activeAnimation != null)
			{
				ActiveAnimation activeAnimation = ActiveAnimation.Play(this.activeAnimation, null, (!state) ? Direction.Reverse : Direction.Forward, EnableCondition.IgnoreDisabledState, DisableCondition.DoNotDisable);
				if (this.instantTween || !NGUITools.GetActive(this))
				{
					activeAnimation.Finish();
				}
			}
		}
	}

	// Token: 0x0400085A RID: 2138
	public static BetterList<UIToggle> list = new BetterList<UIToggle>();

	// Token: 0x0400085B RID: 2139
	public static UIToggle current;

	// Token: 0x0400085C RID: 2140
	public int group;

	// Token: 0x0400085D RID: 2141
	public UIWidget activeSprite;

	// Token: 0x0400085E RID: 2142
	public Animation activeAnimation;

	// Token: 0x0400085F RID: 2143
	public bool startsActive;

	// Token: 0x04000860 RID: 2144
	public bool instantTween;

	// Token: 0x04000861 RID: 2145
	public bool optionCanBeNone;

	// Token: 0x04000862 RID: 2146
	public List<EventDelegate> onChange = new List<EventDelegate>();

	// Token: 0x04000863 RID: 2147
	[SerializeField]
	[HideInInspector]
	private UISprite checkSprite;

	// Token: 0x04000864 RID: 2148
	[SerializeField]
	[HideInInspector]
	private Animation checkAnimation;

	// Token: 0x04000865 RID: 2149
	[HideInInspector]
	[SerializeField]
	private GameObject eventReceiver;

	// Token: 0x04000866 RID: 2150
	[SerializeField]
	[HideInInspector]
	private string functionName = "OnActivate";

	// Token: 0x04000867 RID: 2151
	[HideInInspector]
	[SerializeField]
	private bool startsChecked;

	// Token: 0x04000868 RID: 2152
	private bool mIsActive = true;

	// Token: 0x04000869 RID: 2153
	private bool mStarted;
}
