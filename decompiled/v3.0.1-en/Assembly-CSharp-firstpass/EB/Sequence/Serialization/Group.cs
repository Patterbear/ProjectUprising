using System;
using System.Collections.Generic;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200045E RID: 1118
	[Serializable]
	public class Group
	{
		// Token: 0x04001255 RID: 4693
		public string Description = string.Empty;

		// Token: 0x04001256 RID: 4694
		public string Colour = "Yellow";

		// Token: 0x04001257 RID: 4695
		public List<int> Ids = new List<int>();
	}
}
