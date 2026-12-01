using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006D4 RID: 1748
public class LeanTweenDescr
{
	// Token: 0x060030BC RID: 12476 RVA: 0x000CDC34 File Offset: 0x000CBE34
	public string TweenToString()
	{
		return string.Concat(new object[]
		{
			"gameObject:",
			this.trans.gameObject,
			" toggle:",
			this.toggle,
			" passed:",
			this.passed,
			" time:",
			this.time,
			" delay:",
			this.delay,
			" from:",
			this.from,
			" to:",
			this.to,
			" type:",
			this.type,
			" useEstimatedTime:",
			this.useEstimatedTime,
			" id:",
			this.id
		});
	}

	// Token: 0x04001EED RID: 7917
	public bool toggle;

	// Token: 0x04001EEE RID: 7918
	public Transform trans;

	// Token: 0x04001EEF RID: 7919
	public LTRect ltRect;

	// Token: 0x04001EF0 RID: 7920
	public Vector3 from;

	// Token: 0x04001EF1 RID: 7921
	public Vector3 to;

	// Token: 0x04001EF2 RID: 7922
	public Vector3 diff;

	// Token: 0x04001EF3 RID: 7923
	public LTBezierPath path;

	// Token: 0x04001EF4 RID: 7924
	public float time;

	// Token: 0x04001EF5 RID: 7925
	public bool useEstimatedTime;

	// Token: 0x04001EF6 RID: 7926
	public bool useFrames;

	// Token: 0x04001EF7 RID: 7927
	public float passed;

	// Token: 0x04001EF8 RID: 7928
	public TweenAction type;

	// Token: 0x04001EF9 RID: 7929
	public Hashtable optional;

	// Token: 0x04001EFA RID: 7930
	public float delay;

	// Token: 0x04001EFB RID: 7931
	public string tweenFunc;

	// Token: 0x04001EFC RID: 7932
	public LeanTweenType tweenType;

	// Token: 0x04001EFD RID: 7933
	public AnimationCurve animationCurve;

	// Token: 0x04001EFE RID: 7934
	public int id;

	// Token: 0x04001EFF RID: 7935
	public LeanTweenType loopType;

	// Token: 0x04001F00 RID: 7936
	public int loopCount;

	// Token: 0x04001F01 RID: 7937
	public float direction;
}
