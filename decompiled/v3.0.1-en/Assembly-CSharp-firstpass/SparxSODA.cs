using System;
using Kabam;

// Token: 0x02000609 RID: 1545
public class SparxSODA : KabamSODA
{
	// Token: 0x17000753 RID: 1875
	// (get) Token: 0x06002B27 RID: 11047 RVA: 0x000AD9DC File Offset: 0x000ABBDC
	// (set) Token: 0x06002B28 RID: 11048 RVA: 0x000AD9E4 File Offset: 0x000ABBE4
	public bool Valid { get; private set; }

	// Token: 0x06002B29 RID: 11049 RVA: 0x000AD9F0 File Offset: 0x000ABBF0
	public void Init(string clientId, string mobileKey, string wskeUrl)
	{
		base.SODAInit(clientId, mobileKey, wskeUrl, false);
		this.Valid = (!string.IsNullOrEmpty(clientId) && !string.IsNullOrEmpty(mobileKey) && !string.IsNullOrEmpty(wskeUrl));
	}

	// Token: 0x06002B2A RID: 11050 RVA: 0x000ADA30 File Offset: 0x000ABC30
	public void KabamAccountLogin(bool showUI)
	{
		if (showUI)
		{
			base.KabamAccountLogin(KabamAccountView.KABAM_ACCOUNT_LOGIN);
		}
		else
		{
			base.KabamAccountLogin();
		}
	}
}
