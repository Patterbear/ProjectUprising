using System;

namespace UnityEngine.Networking
{
	// Token: 0x0200000B RID: 11
	public class LogFilter
	{
		// Token: 0x17000007 RID: 7
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000041B4 File Offset: 0x000023B4
		public static int currentLogLevel
		{
			set
			{
				LogFilter.s_CurrentLogLevel = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000041BC File Offset: 0x000023BC
		internal static bool logDev
		{
			get
			{
				return LogFilter.s_CurrentLogLevel <= 0;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000041CC File Offset: 0x000023CC
		public static bool logDebug
		{
			get
			{
				return LogFilter.s_CurrentLogLevel <= 1;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000041DC File Offset: 0x000023DC
		public static bool logInfo
		{
			get
			{
				return LogFilter.s_CurrentLogLevel <= 2;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000041EC File Offset: 0x000023EC
		public static bool logWarn
		{
			get
			{
				return LogFilter.s_CurrentLogLevel <= 3;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000041FC File Offset: 0x000023FC
		public static bool logError
		{
			get
			{
				return LogFilter.s_CurrentLogLevel <= 4;
			}
		}

		// Token: 0x04000039 RID: 57
		internal const int Developer = 0;

		// Token: 0x0400003A RID: 58
		public const int Debug = 1;

		// Token: 0x0400003B RID: 59
		public const int Info = 2;

		// Token: 0x0400003C RID: 60
		public const int Warn = 3;

		// Token: 0x0400003D RID: 61
		public const int Error = 4;

		// Token: 0x0400003E RID: 62
		public const int Fatal = 5;

		// Token: 0x0400003F RID: 63
		public static LogFilter.FilterLevel current = LogFilter.FilterLevel.Info;

		// Token: 0x04000040 RID: 64
		private static int s_CurrentLogLevel = 2;

		// Token: 0x0200000C RID: 12
		public enum FilterLevel
		{
			// Token: 0x04000042 RID: 66
			Developer,
			// Token: 0x04000043 RID: 67
			Debug,
			// Token: 0x04000044 RID: 68
			Info,
			// Token: 0x04000045 RID: 69
			Warn,
			// Token: 0x04000046 RID: 70
			Error,
			// Token: 0x04000047 RID: 71
			Fatal
		}
	}
}
