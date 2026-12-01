using System;
using UnityEngine;

// Token: 0x0200036B RID: 875
public class UIButtonAppearComponent : MonoBehaviour
{
	// Token: 0x06001F44 RID: 8004 RVA: 0x000C9E70 File Offset: 0x000C8070
	private void Start()
	{
		EventManager.instance.Raise(new UIButtonAppearEvent(this.ButtonType));
	}

	// Token: 0x040017DF RID: 6111
	public UIButtonAppearEvent.eButtonType ButtonType;
}
