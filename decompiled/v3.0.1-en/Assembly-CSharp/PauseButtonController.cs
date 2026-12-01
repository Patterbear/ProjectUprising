using System;

// Token: 0x02000A44 RID: 2628
public class PauseButtonController : FusionUIButtonController
{
	// Token: 0x06005010 RID: 20496 RVA: 0x0019B638 File Offset: 0x00199838
	private void OnApplicationFocus(bool focus)
	{
		if (!focus && !GameVars.paused)
		{
			base.OnButtonClick();
		}
	}
}
