using System;
using HutongGames.PlayMaker;

// Token: 0x020006AA RID: 1706
[ActionCategory("Fusion")]
public class FUSION_ShowGeneralNotification : FsmStateAction
{
	// Token: 0x0600342B RID: 13355 RVA: 0x001276D4 File Offset: 0x001258D4
	public override void OnEnter()
	{
		if (GeneralNotificationHUDLogic.Instance())
		{
			GeneralNotificationHUDLogic.Instance().Show(this.notificationText, this.displayTimeSeconds);
		}
		base.Finish();
	}

	// Token: 0x04003C46 RID: 15430
	public string notificationText = string.Empty;

	// Token: 0x04003C47 RID: 15431
	public float displayTimeSeconds = GeneralNotificationHUDLogic.GetStandardDisplayTime();
}
