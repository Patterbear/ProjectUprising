using System;
using UnityEngine;

namespace GooglePlayGames.OurUtils
{
	// Token: 0x020006A8 RID: 1704
	public class Logger
	{
		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x000C64C4 File Offset: 0x000C46C4
		// (set) Token: 0x06002F25 RID: 12069 RVA: 0x000C64CC File Offset: 0x000C46CC
		public static bool DebugLogEnabled
		{
			get
			{
				return Logger.debugLogEnabled;
			}
			set
			{
				Logger.debugLogEnabled = value;
			}
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000C64D4 File Offset: 0x000C46D4
		public static void d(string msg)
		{
			if (Logger.debugLogEnabled)
			{
				Debug.Log(Logger.LOG_PREF + msg);
			}
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x000C64F0 File Offset: 0x000C46F0
		public static void w(string msg)
		{
			Debug.LogWarning("!!! " + Logger.LOG_PREF + " WARNING: " + msg);
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x000C650C File Offset: 0x000C470C
		public static void e(string msg)
		{
			Debug.LogWarning("*** " + Logger.LOG_PREF + " ERROR: " + msg);
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x000C6528 File Offset: 0x000C4728
		public static string describe(byte[] b)
		{
			return (b != null) ? ("byte[" + b.Length + "]") : "(null)";
		}

		// Token: 0x04001E0B RID: 7691
		private static string LOG_PREF = "[Play Games Plugin DLL] ";

		// Token: 0x04001E0C RID: 7692
		private static bool debugLogEnabled;
	}
}
