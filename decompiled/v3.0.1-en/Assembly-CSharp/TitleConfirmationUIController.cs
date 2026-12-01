using System;
using UnityEngine;

// Token: 0x02000AB8 RID: 2744
public class TitleConfirmationUIController : FusionScreenUI
{
	// Token: 0x06005444 RID: 21572 RVA: 0x001B2F28 File Offset: 0x001B1128
	public void Init(string name, string description)
	{
		this._titleName.LiteralText = name;
		this._titleDescription.LiteralText = description;
	}

	// Token: 0x06005445 RID: 21573 RVA: 0x001B2F44 File Offset: 0x001B1144
	public void OnContinueClick()
	{
		base.Close();
	}

	// Token: 0x040058ED RID: 22765
	[SerializeField]
	private UILabel _titleName;

	// Token: 0x040058EE RID: 22766
	[SerializeField]
	private UILabel _titleDescription;
}
