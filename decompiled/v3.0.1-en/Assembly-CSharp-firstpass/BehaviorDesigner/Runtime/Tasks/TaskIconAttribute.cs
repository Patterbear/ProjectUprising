using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200024C RID: 588
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class TaskIconAttribute : Attribute
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x000241E4 File Offset: 0x000223E4
		public TaskIconAttribute(string iconPath)
		{
			this.mIconPath = iconPath;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x000241F4 File Offset: 0x000223F4
		public string IconPath
		{
			get
			{
				return this.mIconPath;
			}
		}

		// Token: 0x040007DC RID: 2012
		public readonly string mIconPath;
	}
}
