using System;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200045F RID: 1119
	[Serializable]
	public class Link
	{
		// Token: 0x04001258 RID: 4696
		public int outId;

		// Token: 0x04001259 RID: 4697
		public string outName = string.Empty;

		// Token: 0x0400125A RID: 4698
		public int inId;

		// Token: 0x0400125B RID: 4699
		public string inName = string.Empty;
	}
}
