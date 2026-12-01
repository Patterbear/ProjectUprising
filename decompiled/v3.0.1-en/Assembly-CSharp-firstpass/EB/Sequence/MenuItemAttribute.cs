using System;

namespace EB.Sequence
{
	// Token: 0x0200046A RID: 1130
	public class MenuItemAttribute : Attribute
	{
		// Token: 0x0400128D RID: 4749
		public string Path = string.Empty;

		// Token: 0x0400128E RID: 4750
		public Type VariableType;
	}
}
