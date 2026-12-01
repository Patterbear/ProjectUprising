using System;
using UnityEngine;

// Token: 0x02000283 RID: 643
[Serializable]
public class GenderAnimClipPair : ScriptableObject
{
	// Token: 0x170002FC RID: 764
	// (get) Token: 0x060014AC RID: 5292 RVA: 0x00097CB4 File Offset: 0x00095EB4
	[HideInInspector]
	public AnimationClip maleAnimationClip
	{
		get
		{
			return this.maleAnimation.Value as AnimationClip;
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x060014AD RID: 5293 RVA: 0x00097CC8 File Offset: 0x00095EC8
	[HideInInspector]
	public AnimationClip femaleAnimationClip
	{
		get
		{
			return this.femaleAnimation.Value as AnimationClip;
		}
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x00097CDC File Offset: 0x00095EDC
	public void Preload()
	{
		if (!string.IsNullOrEmpty(this.maleAnimation.fileName))
		{
			AnimationClip animationClip = this.maleAnimation.Value as AnimationClip;
		}
		if (!string.IsNullOrEmpty(this.femaleAnimation.fileName))
		{
			AnimationClip animationClip2 = this.femaleAnimation.Value as AnimationClip;
		}
	}

	// Token: 0x0400118C RID: 4492
	public bool isExpanded = true;

	// Token: 0x0400118D RID: 4493
	public ResourcesReference maleAnimation;

	// Token: 0x0400118E RID: 4494
	public ResourcesReference femaleAnimation;
}
