using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200024B RID: 587
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
	public class TooltipAttribute : Attribute
	{
		// Token: 0x06000AB9 RID: 2745 RVA: 0x000241CC File Offset: 0x000223CC
		public TooltipAttribute(string tooltip)
		{
			this.mTooltip = tooltip;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x000241DC File Offset: 0x000223DC
		public string Tooltip
		{
			get
			{
				return this.mTooltip;
			}
		}

		// Token: 0x040007DB RID: 2011
		public readonly string mTooltip;
	}
}
