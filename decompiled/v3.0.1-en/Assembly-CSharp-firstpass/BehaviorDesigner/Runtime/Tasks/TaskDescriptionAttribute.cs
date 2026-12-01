using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200024F RID: 591
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class TaskDescriptionAttribute : Attribute
	{
		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002422C File Offset: 0x0002242C
		public TaskDescriptionAttribute(string description)
		{
			this.mDescription = description;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x0002423C File Offset: 0x0002243C
		public string Description
		{
			get
			{
				return this.mDescription;
			}
		}

		// Token: 0x040007DF RID: 2015
		public readonly string mDescription;
	}
}
