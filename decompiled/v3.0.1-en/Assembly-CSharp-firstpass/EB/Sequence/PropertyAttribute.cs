using System;

namespace EB.Sequence
{
	// Token: 0x02000465 RID: 1125
	public class PropertyAttribute : Attribute
	{
		// Token: 0x04001280 RID: 4736
		public string Description = string.Empty;

		// Token: 0x04001281 RID: 4737
		public Type MapTo;

		// Token: 0x04001282 RID: 4738
		public string Hint = string.Empty;

		// Token: 0x04001283 RID: 4739
		public bool NonEditable;
	}
}
