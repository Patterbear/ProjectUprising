using System;
using UnityEngine;

// Token: 0x02000A2F RID: 2607
public class UIModalToSWindow : UIModalWindow
{
	// Token: 0x06004F6E RID: 20334 RVA: 0x00198884 File Offset: 0x00196A84
	public void SetURLs(string policyUrl, string tosUrl)
	{
		this._policyUrl = policyUrl;
		this._tosUrl = tosUrl;
	}

	// Token: 0x06004F6F RID: 20335 RVA: 0x00198894 File Offset: 0x00196A94
	public void OnPolicyButton()
	{
		Application.OpenURL(this._policyUrl);
	}

	// Token: 0x06004F70 RID: 20336 RVA: 0x001988A4 File Offset: 0x00196AA4
	public void OnTosButton()
	{
		Application.OpenURL(this._tosUrl);
	}

	// Token: 0x0400541A RID: 21530
	private string _policyUrl;

	// Token: 0x0400541B RID: 21531
	private string _tosUrl;
}
