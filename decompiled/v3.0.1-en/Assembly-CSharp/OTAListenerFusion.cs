using System;
using EB.Sparx;

// Token: 0x0200060F RID: 1551
public class OTAListenerFusion : OTAListener
{
	// Token: 0x140000A0 RID: 160
	// (add) Token: 0x06003216 RID: 12822 RVA: 0x0011CFD4 File Offset: 0x0011B1D4
	// (remove) Token: 0x06003217 RID: 12823 RVA: 0x0011CFF0 File Offset: 0x0011B1F0
	public event OTAListenerFusion.OTADownloadStartedHandler m_onOTAStarted;

	// Token: 0x140000A1 RID: 161
	// (add) Token: 0x06003218 RID: 12824 RVA: 0x0011D00C File Offset: 0x0011B20C
	// (remove) Token: 0x06003219 RID: 12825 RVA: 0x0011D028 File Offset: 0x0011B228
	public event OTAListenerFusion.OTAProgressHandler m_onOTAProgress;

	// Token: 0x140000A2 RID: 162
	// (add) Token: 0x0600321A RID: 12826 RVA: 0x0011D044 File Offset: 0x0011B244
	// (remove) Token: 0x0600321B RID: 12827 RVA: 0x0011D060 File Offset: 0x0011B260
	public event OTAListenerFusion.OTAErrorHandler m_onOTAError;

	// Token: 0x140000A3 RID: 163
	// (add) Token: 0x0600321C RID: 12828 RVA: 0x0011D07C File Offset: 0x0011B27C
	// (remove) Token: 0x0600321D RID: 12829 RVA: 0x0011D098 File Offset: 0x0011B298
	public event OTAListenerFusion.OTAMountAvailableHandler m_onOTAMountAvailable;

	// Token: 0x140000A4 RID: 164
	// (add) Token: 0x0600321E RID: 12830 RVA: 0x0011D0B4 File Offset: 0x0011B2B4
	// (remove) Token: 0x0600321F RID: 12831 RVA: 0x0011D0D0 File Offset: 0x0011B2D0
	public event OTAListenerFusion.OTAMountedHandler m_onOTAMounted;

	// Token: 0x140000A5 RID: 165
	// (add) Token: 0x06003220 RID: 12832 RVA: 0x0011D0EC File Offset: 0x0011B2EC
	// (remove) Token: 0x06003221 RID: 12833 RVA: 0x0011D108 File Offset: 0x0011B308
	public event OTAListenerFusion.OTAUpdateRequiresRestartHandler m_onOTAUpdateRequiresRestart;

	// Token: 0x06003222 RID: 12834 RVA: 0x0011D124 File Offset: 0x0011B324
	public void OnOTADownloadStarted(string name, long size, bool background, int downloadCount, int totalDownloads)
	{
		if (this.m_onOTAStarted != null)
		{
			this.m_onOTAStarted(name, size, downloadCount, totalDownloads);
		}
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x0011D144 File Offset: 0x0011B344
	public void OnOTADownloadProgress(string name, float progress)
	{
		if (this.m_onOTAProgress != null)
		{
			this.m_onOTAProgress(name, progress);
		}
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x0011D160 File Offset: 0x0011B360
	public void OnOTADownloadFinished(string name)
	{
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x0011D164 File Offset: 0x0011B364
	public void OnOTAError(OTAError error)
	{
		if (this.m_onOTAError != null)
		{
			this.m_onOTAError(error);
		}
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x0011D180 File Offset: 0x0011B380
	public void OnOTAMountAvailable()
	{
		if (this.m_onOTAMountAvailable != null)
		{
			this.m_onOTAMountAvailable();
		}
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x0011D198 File Offset: 0x0011B398
	public void OnOTAMounted(string name)
	{
		if (this.m_onOTAMounted != null)
		{
			this.m_onOTAMounted(name);
		}
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x0011D1B4 File Offset: 0x0011B3B4
	public void OnOTAUpdateRequiresRestart()
	{
		if (this.m_onOTAUpdateRequiresRestart != null)
		{
			this.m_onOTAUpdateRequiresRestart();
		}
	}

	// Token: 0x02000B97 RID: 2967
	// (Invoke) Token: 0x06005998 RID: 22936
	public delegate void OTADownloadStartedHandler(string n, long size, int num, int total);

	// Token: 0x02000B98 RID: 2968
	// (Invoke) Token: 0x0600599C RID: 22940
	public delegate void OTAProgressHandler(string name, float p);

	// Token: 0x02000B99 RID: 2969
	// (Invoke) Token: 0x060059A0 RID: 22944
	public delegate void OTAErrorHandler(OTAError error);

	// Token: 0x02000B9A RID: 2970
	// (Invoke) Token: 0x060059A4 RID: 22948
	public delegate void OTAMountAvailableHandler();

	// Token: 0x02000B9B RID: 2971
	// (Invoke) Token: 0x060059A8 RID: 22952
	public delegate void OTAMountedHandler(string name);

	// Token: 0x02000B9C RID: 2972
	// (Invoke) Token: 0x060059AC RID: 22956
	public delegate void OTAUpdateRequiresRestartHandler();
}
