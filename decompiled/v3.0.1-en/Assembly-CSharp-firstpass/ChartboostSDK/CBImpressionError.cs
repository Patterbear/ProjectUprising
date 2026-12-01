using System;

namespace ChartboostSDK
{
	// Token: 0x02000276 RID: 630
	public enum CBImpressionError
	{
		// Token: 0x04000849 RID: 2121
		Internal,
		// Token: 0x0400084A RID: 2122
		InternetUnavailable,
		// Token: 0x0400084B RID: 2123
		TooManyConnections,
		// Token: 0x0400084C RID: 2124
		WrongOrientation,
		// Token: 0x0400084D RID: 2125
		FirstSessionInterstitialsDisabled,
		// Token: 0x0400084E RID: 2126
		NetworkFailure,
		// Token: 0x0400084F RID: 2127
		NoAdFound,
		// Token: 0x04000850 RID: 2128
		ImpressionAlreadyVisible = 8,
		// Token: 0x04000851 RID: 2129
		NoHostActivity,
		// Token: 0x04000852 RID: 2130
		UserCancellation
	}
}
