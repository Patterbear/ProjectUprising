using System;

// Token: 0x020004C9 RID: 1225
public static class TeamEnumExtensions
{
	// Token: 0x06002843 RID: 10307 RVA: 0x000EEC58 File Offset: 0x000ECE58
	public static bool IsEnemy(this eTeamId us, eTeamId them)
	{
		return them != eTeamId.Interactable && us != eTeamId.Interactable && them != eTeamId.NonInteractable && us != eTeamId.NonInteractable && us != them;
	}

	// Token: 0x06002844 RID: 10308 RVA: 0x000EEC80 File Offset: 0x000ECE80
	public static bool IsAlly(this eTeamId us, eTeamId them)
	{
		return them == eTeamId.Interactable || us == eTeamId.Interactable || them == eTeamId.NonInteractable || us == eTeamId.NonInteractable || us == them;
	}
}
