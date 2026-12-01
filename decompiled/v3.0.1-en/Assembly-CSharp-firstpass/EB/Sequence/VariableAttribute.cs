using System;

namespace EB.Sequence
{
	// Token: 0x02000467 RID: 1127
	public class VariableAttribute : Attribute
	{
		// Token: 0x04001288 RID: 4744
		public Type ExpectedType;

		// Token: 0x04001289 RID: 4745
		public Direction Direction;

		// Token: 0x0400128A RID: 4746
		public bool Show = true;
	}
}
