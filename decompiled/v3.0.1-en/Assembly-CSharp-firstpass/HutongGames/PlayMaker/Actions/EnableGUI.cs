using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074A RID: 1866
	[Tooltip("Enables/Disables the PlayMakerGUI component in the scene. Note, you need a PlayMakerGUI component in the scene to see OnGUI actions. However, OnGUI can be very expensive on mobile devices. This action lets you turn OnGUI on/off (e.g., turn it on for a menu, and off during gameplay).")]
	[ActionCategory(ActionCategory.GUI)]
	public class EnableGUI : FsmStateAction
	{
		// Token: 0x060033BD RID: 13245 RVA: 0x000DEC40 File Offset: 0x000DCE40
		public override void Reset()
		{
			this.enableGUI = true;
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x000DEC50 File Offset: 0x000DCE50
		public override void OnEnter()
		{
			PlayMakerGUI.Instance.enabled = this.enableGUI.Value;
			base.Finish();
		}

		// Token: 0x040021D8 RID: 8664
		[Tooltip("Set to True to enable, False to disable.")]
		public FsmBool enableGUI;
	}
}
