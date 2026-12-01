using System;
using EB.Sparx;

// Token: 0x02000736 RID: 1846
public class LocalNotificationManager
{
	// Token: 0x060035F2 RID: 13810 RVA: 0x0013031C File Offset: 0x0012E51C
	public static void ScheduleGameNotifications()
	{
		FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
		if (ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Preparation)
		{
			NotificationsManager manager = Hub.Instance.GetManager<NotificationsManager>();
			if (manager != null)
			{
				manager.ScheduleClientLocalNotification("sector_battle_starts", "sector_battle_starts", GlobalStringData.GetLocalizedString("ID_UI_NOFITICATION_SECTORBATTLE_START", true), ongoingBattle.LivedAt, string.Empty, string.Empty, 1);
			}
		}
	}
}
