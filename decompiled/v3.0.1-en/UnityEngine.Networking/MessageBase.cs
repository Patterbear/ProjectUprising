using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200000D RID: 13
	public abstract class MessageBase
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00004214 File Offset: 0x00002414
		public virtual void Deserialize(NetworkReader reader)
		{
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004218 File Offset: 0x00002418
		public virtual void Serialize(NetworkWriter writer)
		{
		}
	}
}
