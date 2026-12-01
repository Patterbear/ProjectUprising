using System;

namespace com.adjust.sdk
{
	// Token: 0x02000016 RID: 22
	public interface IAdjust
	{
		// Token: 0x060000BF RID: 191
		bool isEnabled();

		// Token: 0x060000C0 RID: 192
		void onPause();

		// Token: 0x060000C1 RID: 193
		void onResume();

		// Token: 0x060000C2 RID: 194
		void setEnabled(bool enabled);

		// Token: 0x060000C3 RID: 195
		void setOfflineMode(bool enabled);

		// Token: 0x060000C4 RID: 196
		void start(AdjustConfig adjustConfig);

		// Token: 0x060000C5 RID: 197
		void trackEvent(AdjustEvent adjustEvent);
	}
}
