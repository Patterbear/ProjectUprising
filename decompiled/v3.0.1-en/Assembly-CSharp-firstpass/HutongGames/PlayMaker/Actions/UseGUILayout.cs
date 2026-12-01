using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D7 RID: 2263
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Turn GUILayout on/off. If you don't use GUILayout actions you can get some performace back by turning GUILayout off. This can make a difference on iOS platforms.")]
	public class UseGUILayout : FsmStateAction
	{
		// Token: 0x06003A2D RID: 14893 RVA: 0x000F4B74 File Offset: 0x000F2D74
		public override void Reset()
		{
			this.turnOffGUIlayout = true;
		}

		// Token: 0x06003A2E RID: 14894 RVA: 0x000F4B80 File Offset: 0x000F2D80
		public override void OnEnter()
		{
			base.Fsm.Owner.useGUILayout = !this.turnOffGUIlayout;
			base.Finish();
		}

		// Token: 0x040028C3 RID: 10435
		[RequiredField]
		public bool turnOffGUIlayout;
	}
}
