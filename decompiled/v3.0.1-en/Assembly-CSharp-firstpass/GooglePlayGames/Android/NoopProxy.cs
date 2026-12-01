using System;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006C0 RID: 1728
	internal class NoopProxy : AndroidJavaProxy
	{
		// Token: 0x06003004 RID: 12292 RVA: 0x000CB620 File Offset: 0x000C9820
		internal NoopProxy(string javaInterfaceClass) : base(javaInterfaceClass)
		{
			this.mInterfaceClass = javaInterfaceClass;
		}

		// Token: 0x06003005 RID: 12293 RVA: 0x000CB630 File Offset: 0x000C9830
		public override AndroidJavaObject Invoke(string methodName, object[] args)
		{
			GooglePlayGames.OurUtils.Logger.d("NoopProxy for " + this.mInterfaceClass + " got call to " + methodName);
			return null;
		}

		// Token: 0x06003006 RID: 12294 RVA: 0x000CB650 File Offset: 0x000C9850
		public override AndroidJavaObject Invoke(string methodName, AndroidJavaObject[] javaArgs)
		{
			GooglePlayGames.OurUtils.Logger.d("NoopProxy for " + this.mInterfaceClass + " got call to " + methodName);
			return null;
		}

		// Token: 0x04001E9B RID: 7835
		private string mInterfaceClass;
	}
}
