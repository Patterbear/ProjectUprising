using System;
using UnityEngine;

// Token: 0x02000946 RID: 2374
public class QuickChatButton : MonoBehaviour
{
	// Token: 0x060047BA RID: 18362 RVA: 0x00171FA0 File Offset: 0x001701A0
	public void OnClick()
	{
		this.quickChatMenu.OnQuickChat(base.gameObject);
	}

	// Token: 0x04004D0D RID: 19725
	public QuickChatMenuUI quickChatMenu;
}
