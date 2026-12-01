using System;

// Token: 0x02000A45 RID: 2629
public class PauseScreenUI : FusionScreenUI
{
	// Token: 0x06005012 RID: 20498 RVA: 0x0019B658 File Offset: 0x00199858
	public void OnEnable()
	{
		GameVars.paused = true;
	}

	// Token: 0x06005013 RID: 20499 RVA: 0x0019B660 File Offset: 0x00199860
	public void OnDisable()
	{
		GameVars.paused = false;
	}
}
