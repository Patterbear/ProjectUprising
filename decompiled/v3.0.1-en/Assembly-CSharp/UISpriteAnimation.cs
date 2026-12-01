using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000187 RID: 391
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Sprite Animation")]
[RequireComponent(typeof(UISprite))]
public class UISpriteAnimation : MonoBehaviour
{
	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0007D010 File Offset: 0x0007B210
	public int frames
	{
		get
		{
			return this.mSpriteNames.Count;
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x0007D020 File Offset: 0x0007B220
	// (set) Token: 0x06000EBA RID: 3770 RVA: 0x0007D028 File Offset: 0x0007B228
	public int framesPerSecond
	{
		get
		{
			return this.mFPS;
		}
		set
		{
			this.mFPS = value;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000EBB RID: 3771 RVA: 0x0007D034 File Offset: 0x0007B234
	// (set) Token: 0x06000EBC RID: 3772 RVA: 0x0007D03C File Offset: 0x0007B23C
	public string namePrefix
	{
		get
		{
			return this.mPrefix;
		}
		set
		{
			if (this.mPrefix != value)
			{
				this.mPrefix = value;
				this.RebuildSpriteList();
			}
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0007D05C File Offset: 0x0007B25C
	// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0007D064 File Offset: 0x0007B264
	public bool loop
	{
		get
		{
			return this.mLoop;
		}
		set
		{
			this.mLoop = value;
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000EBF RID: 3775 RVA: 0x0007D070 File Offset: 0x0007B270
	public bool isPlaying
	{
		get
		{
			return this.mActive;
		}
	}

	// Token: 0x06000EC0 RID: 3776 RVA: 0x0007D078 File Offset: 0x0007B278
	protected virtual void Start()
	{
		this.RebuildSpriteList();
	}

	// Token: 0x06000EC1 RID: 3777 RVA: 0x0007D080 File Offset: 0x0007B280
	protected virtual void Update()
	{
		if (this.mActive && this.mSpriteNames.Count > 1 && Application.isPlaying && this.mFPS > 0)
		{
			this.mDelta += RealTime.deltaTime;
			float num = 1f / (float)this.mFPS;
			if (num < this.mDelta)
			{
				this.mDelta = ((num <= 0f) ? 0f : (this.mDelta - num));
				if (++this.mIndex >= this.mSpriteNames.Count)
				{
					this.mIndex = 0;
					this.mActive = this.mLoop;
				}
				if (this.mActive)
				{
					this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
					if (this.mSnap)
					{
						this.mSprite.MakePixelPerfect();
					}
				}
			}
		}
	}

	// Token: 0x06000EC2 RID: 3778 RVA: 0x0007D180 File Offset: 0x0007B380
	public void RebuildSpriteList()
	{
		if (this.mSprite == null)
		{
			this.mSprite = base.GetComponent<UISprite>();
		}
		this.mSpriteNames.Clear();
		if (this.mSprite != null && this.mSprite.atlas != null)
		{
			List<UISpriteData> spriteList = this.mSprite.atlas.spriteList;
			int i = 0;
			int count = spriteList.Count;
			while (i < count)
			{
				UISpriteData uispriteData = spriteList[i];
				if (string.IsNullOrEmpty(this.mPrefix) || uispriteData.name.StartsWith(this.mPrefix))
				{
					this.mSpriteNames.Add(uispriteData.name);
				}
				i++;
			}
			this.mSpriteNames.Sort();
		}
	}

	// Token: 0x06000EC3 RID: 3779 RVA: 0x0007D250 File Offset: 0x0007B450
	public void Play()
	{
		this.mActive = true;
	}

	// Token: 0x06000EC4 RID: 3780 RVA: 0x0007D25C File Offset: 0x0007B45C
	public void Pause()
	{
		this.mActive = false;
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x0007D268 File Offset: 0x0007B468
	public void ResetToBeginning()
	{
		this.mActive = true;
		this.mIndex = 0;
		if (this.mSprite != null && this.mSpriteNames.Count > 0)
		{
			this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
			if (this.mSnap)
			{
				this.mSprite.MakePixelPerfect();
			}
		}
	}

	// Token: 0x04000BA0 RID: 2976
	[HideInInspector]
	[SerializeField]
	protected int mFPS = 30;

	// Token: 0x04000BA1 RID: 2977
	[SerializeField]
	[HideInInspector]
	protected string mPrefix = string.Empty;

	// Token: 0x04000BA2 RID: 2978
	[HideInInspector]
	[SerializeField]
	protected bool mLoop = true;

	// Token: 0x04000BA3 RID: 2979
	[SerializeField]
	[HideInInspector]
	protected bool mSnap = true;

	// Token: 0x04000BA4 RID: 2980
	protected UISprite mSprite;

	// Token: 0x04000BA5 RID: 2981
	protected float mDelta;

	// Token: 0x04000BA6 RID: 2982
	protected int mIndex;

	// Token: 0x04000BA7 RID: 2983
	protected bool mActive = true;

	// Token: 0x04000BA8 RID: 2984
	protected List<string> mSpriteNames = new List<string>();
}
