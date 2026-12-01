using System;
using UnityEngine;

// Token: 0x020002DA RID: 730
public abstract class GenericPoolType : MonoBehaviour
{
	// Token: 0x0600111E RID: 4382
	public abstract void Play();

	// Token: 0x0600111F RID: 4383
	public abstract void Stop();

	// Token: 0x04000C16 RID: 3094
	[NonSerialized]
	public bool IsPlaying;
}
