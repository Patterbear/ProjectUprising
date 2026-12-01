using System;
using UnityEngine;

// Token: 0x02000145 RID: 325
public class RealTime : MonoBehaviour
{
	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00066798 File Offset: 0x00064998
	public static float time
	{
		get
		{
			return Time.unscaledTime;
		}
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000B9A RID: 2970 RVA: 0x000667A0 File Offset: 0x000649A0
	public static float deltaTime
	{
		get
		{
			return Time.unscaledDeltaTime;
		}
	}
}
