using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200062F RID: 1583
	public abstract class EBGenericPoolType : MonoBehaviour
	{
		// Token: 0x06002CAD RID: 11437
		public abstract void Play();

		// Token: 0x06002CAE RID: 11438
		public abstract void Stop();

		// Token: 0x04001B36 RID: 6966
		[NonSerialized]
		public bool IsPlaying;
	}
}
