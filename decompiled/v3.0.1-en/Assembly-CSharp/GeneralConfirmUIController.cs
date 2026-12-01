using System;

// Token: 0x02000993 RID: 2451
public class GeneralConfirmUIController : FusionScreenUI
{
	// Token: 0x17000C3E RID: 3134
	// (get) Token: 0x06004A3A RID: 19002 RVA: 0x0017F010 File Offset: 0x0017D210
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004A3B RID: 19003 RVA: 0x0017F014 File Offset: 0x0017D214
	public void SetConfirmText(string confirmText)
	{
		this._confirmTextLabel.text = confirmText;
	}

	// Token: 0x04004F59 RID: 20313
	public UILabel _confirmTextLabel;
}
