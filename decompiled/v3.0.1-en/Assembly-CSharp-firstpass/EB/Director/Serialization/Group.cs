using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020003D2 RID: 978
	[Serializable]
	public class Group
	{
		// Token: 0x04000F8B RID: 3979
		public int id = -1;

		// Token: 0x04000F8C RID: 3980
		public string name = string.Empty;

		// Token: 0x04000F8D RID: 3981
		public string targetName = string.Empty;

		// Token: 0x04000F8E RID: 3982
		public GroupType type;

		// Token: 0x04000F8F RID: 3983
		public List<Track> tracks = new List<Track>();
	}
}
