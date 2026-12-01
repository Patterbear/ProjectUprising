using System;
using EB.Sparx;

// Token: 0x020005C1 RID: 1473
public static class Telemetry
{
	// Token: 0x1700069A RID: 1690
	// (set) Token: 0x0600289C RID: 10396 RVA: 0x000A57E4 File Offset: 0x000A39E4
	public static int UserLevel
	{
		set
		{
			TelemetryManager.UserLevel = value;
		}
	}

	// Token: 0x0600289D RID: 10397 RVA: 0x000A57EC File Offset: 0x000A39EC
	public static void Event(string name, int value = 1, object eventData = null)
	{
		TelemetryManager.Event(name, value, eventData);
	}

	// Token: 0x0600289E RID: 10398 RVA: 0x000A57F8 File Offset: 0x000A39F8
	public static void Flush()
	{
		if (Hub.Instance != null)
		{
			Hub.Instance.TelemetryManager.Flush();
		}
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x000A581C File Offset: 0x000A3A1C
	public static void TutorialComplete()
	{
		if (Hub.Instance != null)
		{
			Hub.Instance.TelemetryManager.TutorialComplete();
		}
	}
}
