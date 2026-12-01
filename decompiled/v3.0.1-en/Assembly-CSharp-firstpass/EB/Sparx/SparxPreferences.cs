using System;

namespace EB.Sparx
{
	// Token: 0x020005FC RID: 1532
	public static class SparxPreferences
	{
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000ABDA8 File Offset: 0x000A9FA8
		public static bool DumpNetworkResponses
		{
			get
			{
				return SparxPreferences._dump;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x000ABDB0 File Offset: 0x000A9FB0
		public static string DumpPath
		{
			get
			{
				return SparxPreferences._dumpPath;
			}
		}

		// Token: 0x040019CF RID: 6607
		private static bool _dump;

		// Token: 0x040019D0 RID: 6608
		private static string _dumpPath = "../requestDumps/";
	}
}
