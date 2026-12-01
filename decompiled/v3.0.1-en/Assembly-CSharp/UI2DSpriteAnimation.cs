using System;
using UnityEngine;

// Token: 0x02000169 RID: 361
public class UI2DSpriteAnimation : MonoBehaviour
{
	// Token: 0x1700019C RID: 412
	// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0006FEB4 File Offset: 0x0006E0B4
	public bool isPlaying
	{
		get
		{
			return base.enabled;
		}
	}

	// Token: 0x1700019D RID: 413
	// (get) Token: 0x06000D1D RID: 3357 RVA: 0x0006FEBC File Offset: 0x0006E0BC
	// (set) Token: 0x06000D1E RID: 3358 RVA: 0x0006FEC4 File Offset: 0x0006E0C4
	public int framesPerSecond
	{
		get
		{
			return this.framerate;
		}
		set
		{
			this.framerate = value;
		}
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x0006FED0 File Offset: 0x0006E0D0
	public void Play()
	{
		if (this.frames != null && this.frames.Length > 0)
		{
			if (!base.enabled && !this.loop)
			{
				int num = (this.framerate <= 0) ? (this.mIndex - 1) : (this.mIndex + 1);
				if (num < 0 || num >= this.frames.Length)
				{
					this.mIndex = ((this.framerate >= 0) ? 0 : (this.frames.Length - 1));
				}
			}
			base.enabled = true;
			this.UpdateSprite();
		}
	}

	// Token: 0x06000D20 RID: 3360 RVA: 0x0006FF74 File Offset: 0x0006E174
	public void Pause()
	{
		base.enabled = false;
	}

	// Token: 0x06000D21 RID: 3361 RVA: 0x0006FF80 File Offset: 0x0006E180
	public void ResetToBeginning()
	{
		this.mIndex = ((this.framerate >= 0) ? 0 : (this.frames.Length - 1));
		this.UpdateSprite();
	}

	// Token: 0x06000D22 RID: 3362 RVA: 0x0006FFB8 File Offset: 0x0006E1B8
	private void Start()
	{
		this.Play();
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x0006FFC0 File Offset: 0x0006E1C0
	private void Update()
	{
		if (this.frames == null || this.frames.Length == 0)
		{
			base.enabled = false;
		}
		else if (this.framerate != 0)
		{
			float num = (!this.ignoreTimeScale) ? Time.time : RealTime.time;
			if (this.mUpdate < num)
			{
				this.mUpdate = num;
				int num2 = (this.framerate <= 0) ? (this.mIndex - 1) : (this.mIndex + 1);
				if (!this.loop && (num2 < 0 || num2 >= this.frames.Length))
				{
					base.enabled = false;
					return;
				}
				this.mIndex = NGUIMath.RepeatIndex(num2, this.frames.Length);
				this.UpdateSprite();
			}
		}
	}

	// Token: 0x06000D24 RID: 3364 RVA: 0x00070090 File Offset: 0x0006E290
	private void UpdateSprite()
	{
		if (this.mUnitySprite == null && this.mNguiSprite == null)
		{
			this.mUnitySprite = base.GetComponent<SpriteRenderer>();
			this.mNguiSprite = base.GetComponent<UI2DSprite>();
			if (this.mUnitySprite == null && this.mNguiSprite == null)
			{
				base.enabled = false;
				return;
			}
		}
		float num = (!this.ignoreTimeScale) ? Time.time : RealTime.time;
		if (this.framerate != 0)
		{
			this.mUpdate = num + Mathf.Abs(1f / (float)this.framerate);
		}
		if (this.mUnitySprite != null)
		{
			this.mUnitySprite.sprite = this.frames[this.mIndex];
		}
		else if (this.mNguiSprite != null)
		{
			this.mNguiSprite.nextSprite = this.frames[this.mIndex];
		}
	}

	// Token: 0x04000A41 RID: 2625
	[SerializeField]
	protected int framerate = 20;

	// Token: 0x04000A42 RID: 2626
	public bool ignoreTimeScale = true;

	// Token: 0x04000A43 RID: 2627
	public bool loop = true;

	// Token: 0x04000A44 RID: 2628
	public Sprite[] frames;

	// Token: 0x04000A45 RID: 2629
	private SpriteRenderer mUnitySprite;

	// Token: 0x04000A46 RID: 2630
	private UI2DSprite mNguiSprite;

	// Token: 0x04000A47 RID: 2631
	private int mIndex;

	// Token: 0x04000A48 RID: 2632
	private float mUpdate;
}
