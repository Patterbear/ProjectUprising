using System;
using UnityEngine;

// Token: 0x02000367 RID: 871
public class TitleCinematicEventListener : MonoBehaviour
{
	// Token: 0x1400005A RID: 90
	// (add) Token: 0x06001F1F RID: 7967 RVA: 0x000C9874 File Offset: 0x000C7A74
	// (remove) Token: 0x06001F20 RID: 7968 RVA: 0x000C9890 File Offset: 0x000C7A90
	public event Action AnimationEndEvent;

	// Token: 0x1400005B RID: 91
	// (add) Token: 0x06001F21 RID: 7969 RVA: 0x000C98AC File Offset: 0x000C7AAC
	// (remove) Token: 0x06001F22 RID: 7970 RVA: 0x000C98C8 File Offset: 0x000C7AC8
	public event Action PlayNextAnimationEvent;

	// Token: 0x1400005C RID: 92
	// (add) Token: 0x06001F23 RID: 7971 RVA: 0x000C98E4 File Offset: 0x000C7AE4
	// (remove) Token: 0x06001F24 RID: 7972 RVA: 0x000C9900 File Offset: 0x000C7B00
	public event Action EndAllAnimationEvent;

	// Token: 0x06001F25 RID: 7973 RVA: 0x000C991C File Offset: 0x000C7B1C
	public void EndAnimation()
	{
		if (this.AnimationEndEvent != null)
		{
			this.AnimationEndEvent();
		}
		this.animActive = false;
		base.gameObject.SetActive(false);
	}

	// Token: 0x06001F26 RID: 7974 RVA: 0x000C9948 File Offset: 0x000C7B48
	public void PlayNextAnimation()
	{
		if (this.PlayNextAnimationEvent != null)
		{
			this.PlayNextAnimationEvent();
		}
	}

	// Token: 0x06001F27 RID: 7975 RVA: 0x000C9960 File Offset: 0x000C7B60
	public void EndAllAnimation()
	{
		if (this.EndAllAnimationEvent != null)
		{
			this.EndAllAnimationEvent();
		}
	}

	// Token: 0x040017CF RID: 6095
	public bool animActive;
}
