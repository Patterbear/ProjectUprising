using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200024E RID: 590
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class TaskCategoryAttribute : Attribute
	{
		// Token: 0x06000ABF RID: 2751 RVA: 0x00024214 File Offset: 0x00022414
		public TaskCategoryAttribute(string category)
		{
			this.mCategory = category;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x00024224 File Offset: 0x00022424
		public string Category
		{
			get
			{
				return this.mCategory;
			}
		}

		// Token: 0x040007DE RID: 2014
		public readonly string mCategory;
	}
}
