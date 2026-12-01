using System;

namespace EB.Replication
{
	// Token: 0x02000418 RID: 1048
	public interface ISerializable
	{
		// Token: 0x060019B8 RID: 6584
		void Serialize(BitStream bs);
	}
}
