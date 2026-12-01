using System;

namespace EB.Sparx
{
	// Token: 0x020004EC RID: 1260
	public interface OTAListener
	{
		// Token: 0x06002049 RID: 8265
		void OnOTADownloadStarted(string name, long size, bool background, int downloadCount, int totalDownloads);

		// Token: 0x0600204A RID: 8266
		void OnOTADownloadProgress(string name, float progress);

		// Token: 0x0600204B RID: 8267
		void OnOTADownloadFinished(string name);

		// Token: 0x0600204C RID: 8268
		void OnOTAError(OTAError error);

		// Token: 0x0600204D RID: 8269
		void OnOTAMountAvailable();

		// Token: 0x0600204E RID: 8270
		void OnOTAMounted(string name);

		// Token: 0x0600204F RID: 8271
		void OnOTAUpdateRequiresRestart();
	}
}
