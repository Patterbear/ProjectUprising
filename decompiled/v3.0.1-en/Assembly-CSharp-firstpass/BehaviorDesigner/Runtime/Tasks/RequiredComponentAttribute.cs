using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000250 RID: 592
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
	public class RequiredComponentAttribute : Attribute
	{
		// Token: 0x06000AC3 RID: 2755 RVA: 0x00024244 File Offset: 0x00022444
		public RequiredComponentAttribute(Type componentType)
		{
			this.mComponentType = componentType;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00024254 File Offset: 0x00022454
		public Type ComponentType
		{
			get
			{
				return this.mComponentType;
			}
		}

		// Token: 0x040007E0 RID: 2016
		public readonly Type mComponentType;
	}
}
