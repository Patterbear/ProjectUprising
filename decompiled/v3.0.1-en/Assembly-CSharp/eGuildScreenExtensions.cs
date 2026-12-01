using System;
using EB;
using UnityEngine;

// Token: 0x020009AF RID: 2479
public static class eGuildScreenExtensions
{
	// Token: 0x06004B21 RID: 19233 RVA: 0x001834D0 File Offset: 0x001816D0
	public static GameObject GetPrefab(this eGuildScreen screen)
	{
		switch (screen)
		{
		case eGuildScreen.Create:
			return (GameObject)FusionLoader.Load("UIPrefabs/Guild/UI_GuildCreate_Container", eFileExtension.PREFAB);
		case eGuildScreen.Find:
			return (GameObject)FusionLoader.Load("UIPrefabs/Guild/UI_GuildSearch_Container", eFileExtension.PREFAB);
		case eGuildScreen.Leaderboard:
			return (GameObject)FusionLoader.Load("UIPrefabs/Guild/UI_GuildLeaderboards_Container", eFileExtension.PREFAB);
		case eGuildScreen.Rewards:
			return (GameObject)FusionLoader.Load("UIPrefabs/Guild/UI_GuildPerks_Container", eFileExtension.PREFAB);
		case eGuildScreen.GuildDetails:
			return (GameObject)FusionLoader.Load("UIPrefabs/Guild/UI_GuildDetail_Container", eFileExtension.PREFAB);
		default:
			return null;
		}
	}

	// Token: 0x06004B22 RID: 19234 RVA: 0x00183554 File Offset: 0x00181754
	public static string GetTabTitle(this eGuildScreen screen)
	{
		return "ID_UI_Guild_Tab_" + screen.ToString();
	}
}
