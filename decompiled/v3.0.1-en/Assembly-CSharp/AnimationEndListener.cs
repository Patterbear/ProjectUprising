using System;
using UnityEngine;

// Token: 0x02000292 RID: 658
public class AnimationEndListener : MonoBehaviour
{
	// Token: 0x1400001A RID: 26
	// (add) Token: 0x06001561 RID: 5473 RVA: 0x0009C734 File Offset: 0x0009A934
	// (remove) Token: 0x06001562 RID: 5474 RVA: 0x0009C750 File Offset: 0x0009A950
	public event Action AnimationEndEvent;

	// Token: 0x06001563 RID: 5475 RVA: 0x0009C76C File Offset: 0x0009A96C
	public void Stop()
	{
		this._animationEnded = true;
		if (this.AnimationEndEvent != null)
		{
			this.AnimationEndEvent();
		}
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x0009C78C File Offset: 0x0009A98C
	public void Update()
	{
		if (!this._animationEnded && this.animator != null && this.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
		{
			this.Stop();
		}
	}

	// Token: 0x040011DE RID: 4574
	public Animator animator;

	// Token: 0x040011DF RID: 4575
	private bool _animationEnded;
}
