using System;

namespace EB
{
	// Token: 0x02000397 RID: 919
	public interface ISerializable
	{
		// Token: 0x060016BE RID: 5822
		object Serialize();

		// Token: 0x060016BF RID: 5823
		void Deserialize(object src);
	}
}
