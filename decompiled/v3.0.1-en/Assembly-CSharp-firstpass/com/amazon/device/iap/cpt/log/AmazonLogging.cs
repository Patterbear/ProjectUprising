using System;
using UnityEngine;

namespace com.amazon.device.iap.cpt.log
{
	// Token: 0x02000017 RID: 23
	public class AmazonLogging
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x00004440 File Offset: 0x00002640
		public static void LogError(AmazonLogging.AmazonLoggingLevel reportLevel, string service, string message)
		{
			if (reportLevel == AmazonLogging.AmazonLoggingLevel.Silent)
			{
				return;
			}
			string message2 = string.Format("{0} error: {1}", service, message);
			switch (reportLevel)
			{
			case AmazonLogging.AmazonLoggingLevel.Critical:
			case AmazonLogging.AmazonLoggingLevel.Errors:
			case AmazonLogging.AmazonLoggingLevel.Warnings:
			case AmazonLogging.AmazonLoggingLevel.Verbose:
				Debug.LogError(message2);
				break;
			case AmazonLogging.AmazonLoggingLevel.ErrorsAsExceptions:
				throw new Exception(message2);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000449C File Offset: 0x0000269C
		public static void LogWarning(AmazonLogging.AmazonLoggingLevel reportLevel, string service, string message)
		{
			switch (reportLevel)
			{
			case AmazonLogging.AmazonLoggingLevel.Warnings:
			case AmazonLogging.AmazonLoggingLevel.Verbose:
				Debug.LogWarning(string.Format("{0} warning: {1}", service, message));
				break;
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000044EC File Offset: 0x000026EC
		public static void Log(AmazonLogging.AmazonLoggingLevel reportLevel, string service, string message)
		{
			if (reportLevel != AmazonLogging.AmazonLoggingLevel.Verbose)
			{
				return;
			}
			Debug.Log(string.Format("{0}: {1}", service, message));
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004508 File Offset: 0x00002708
		public static AmazonLogging.SDKLoggingLevel pluginToSDKLoggingLevel(AmazonLogging.AmazonLoggingLevel pluginLoggingLevel)
		{
			switch (pluginLoggingLevel)
			{
			case AmazonLogging.AmazonLoggingLevel.Silent:
				return AmazonLogging.SDKLoggingLevel.LogOff;
			case AmazonLogging.AmazonLoggingLevel.Critical:
				return AmazonLogging.SDKLoggingLevel.LogCritical;
			case AmazonLogging.AmazonLoggingLevel.ErrorsAsExceptions:
			case AmazonLogging.AmazonLoggingLevel.Errors:
				return AmazonLogging.SDKLoggingLevel.LogError;
			case AmazonLogging.AmazonLoggingLevel.Warnings:
			case AmazonLogging.AmazonLoggingLevel.Verbose:
				return AmazonLogging.SDKLoggingLevel.LogWarning;
			default:
				return AmazonLogging.SDKLoggingLevel.LogWarning;
			}
		}

		// Token: 0x04000054 RID: 84
		private const string errorMessage = "{0} error: {1}";

		// Token: 0x04000055 RID: 85
		private const string warningMessage = "{0} warning: {1}";

		// Token: 0x04000056 RID: 86
		private const string logMessage = "{0}: {1}";

		// Token: 0x02000018 RID: 24
		public enum AmazonLoggingLevel
		{
			// Token: 0x04000058 RID: 88
			Silent,
			// Token: 0x04000059 RID: 89
			Critical,
			// Token: 0x0400005A RID: 90
			ErrorsAsExceptions,
			// Token: 0x0400005B RID: 91
			Errors,
			// Token: 0x0400005C RID: 92
			Warnings,
			// Token: 0x0400005D RID: 93
			Verbose
		}

		// Token: 0x02000019 RID: 25
		public enum SDKLoggingLevel
		{
			// Token: 0x0400005F RID: 95
			LogOff,
			// Token: 0x04000060 RID: 96
			LogCritical,
			// Token: 0x04000061 RID: 97
			LogError,
			// Token: 0x04000062 RID: 98
			LogWarning
		}
	}
}
