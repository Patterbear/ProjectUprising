using System;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200024D RID: 589
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public class HelpURLAttribute : Attribute
	{
		// Token: 0x06000ABD RID: 2749 RVA: 0x000241FC File Offset: 0x000223FC
		public HelpURLAttribute(string url)
		{
			this.mURL = url;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x0002420C File Offset: 0x0002240C
		public string URL
		{
			get
			{
				return this.mURL;
			}
		}

		// Token: 0x040007DD RID: 2013
		private readonly string mURL;
	}
}
