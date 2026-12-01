using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073F RID: 1855
	[Tooltip("Causes the device to vibrate for half a second.")]
	[ActionCategory(ActionCategory.Device)]
	public class DeviceVibrate : FsmStateAction
	{
		// Token: 0x06003394 RID: 13204 RVA: 0x000DE2E4 File Offset: 0x000DC4E4
		public override void Reset()
		{
		}

		// Token: 0x06003395 RID: 13205 RVA: 0x000DE2E8 File Offset: 0x000DC4E8
		public override void OnEnter()
		{
			Handheld.Vibrate();
			base.Finish();
		}
	}
}
