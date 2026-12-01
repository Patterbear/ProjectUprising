using System;

namespace EB.Sparx
{
	// Token: 0x020004E4 RID: 1252
	public class DefaultOTAListener : OTAListener
	{
		// Token: 0x06002012 RID: 8210 RVA: 0x00083F0C File Offset: 0x0008210C
		public void OnOTADownloadStarted(string name, long size, bool background, int downloadCount, int totalDownloads)
		{
			Debug.Log("OnOTADownloadStarted: {0}, {1}, {2} [ {3} / {4} ]", new object[]
			{
				name,
				size,
				background,
				downloadCount,
				totalDownloads
			});
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x00083F54 File Offset: 0x00082154
		public void OnOTADownloadProgress(string name, float progress)
		{
			Debug.Log("OnOTADownloadProgress: {0}, {1}", new object[]
			{
				name,
				progress
			});
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00083F74 File Offset: 0x00082174
		public void OnOTADownloadFinished(string name)
		{
			Debug.Log("OnOTADownloadFinished: {0}", new object[]
			{
				name
			});
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x00083F8C File Offset: 0x0008218C
		public void OnOTAError(OTAError error)
		{
			Debug.Log("OnOTEError: " + error.ErrorType.ToString(), new object[0]);
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x00083FB4 File Offset: 0x000821B4
		public void OnOTAMountAvailable()
		{
			Debug.Log("OnOTAMountAvailable", new object[0]);
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x00083FC8 File Offset: 0x000821C8
		public void OnOTAMounted(string name)
		{
			Debug.Log("OnOTAMounted: ", new object[]
			{
				name
			});
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x00083FE0 File Offset: 0x000821E0
		public void OnOTAUpdateRequiresRestart()
		{
		}
	}
}
