using System;
using UnityEngine;

// Token: 0x02000163 RID: 355
[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("NGUI/Tween/Tween Volume")]
public class TweenVolume : UITweener
{
	// Token: 0x1700018C RID: 396
	// (get) Token: 0x06000CDD RID: 3293 RVA: 0x0006EB10 File Offset: 0x0006CD10
	public AudioSource audioSource
	{
		get
		{
			if (this.mSource == null)
			{
				this.mSource = base.GetComponent<AudioSource>();
				if (this.mSource == null)
				{
					this.mSource = base.GetComponent<AudioSource>();
					if (this.mSource == null)
					{
						Debug.LogError("TweenVolume needs an AudioSource to work with", this);
						base.enabled = false;
					}
				}
			}
			return this.mSource;
		}
	}

	// Token: 0x1700018D RID: 397
	// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0006EB80 File Offset: 0x0006CD80
	// (set) Token: 0x06000CDF RID: 3295 RVA: 0x0006EB88 File Offset: 0x0006CD88
	[Obsolete("Use 'value' instead")]
	public float volume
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

	// Token: 0x1700018E RID: 398
	// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x0006EB94 File Offset: 0x0006CD94
	// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x0006EBC8 File Offset: 0x0006CDC8
	public float value
	{
		get
		{
			return (!(this.audioSource != null)) ? 0f : this.mSource.volume;
		}
		set
		{
			if (this.audioSource != null)
			{
				this.mSource.volume = value;
			}
		}
	}

	// Token: 0x06000CE2 RID: 3298 RVA: 0x0006EBE8 File Offset: 0x0006CDE8
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
		this.mSource.enabled = (this.mSource.volume > 0.01f);
	}

	// Token: 0x06000CE3 RID: 3299 RVA: 0x0006EC30 File Offset: 0x0006CE30
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume)
	{
		TweenVolume tweenVolume = UITweener.Begin<TweenVolume>(go, duration);
		tweenVolume.from = tweenVolume.value;
		tweenVolume.to = targetVolume;
		return tweenVolume;
	}

	// Token: 0x06000CE4 RID: 3300 RVA: 0x0006EC5C File Offset: 0x0006CE5C
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CE5 RID: 3301 RVA: 0x0006EC6C File Offset: 0x0006CE6C
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x04000A16 RID: 2582
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x04000A17 RID: 2583
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x04000A18 RID: 2584
	private AudioSource mSource;
}
