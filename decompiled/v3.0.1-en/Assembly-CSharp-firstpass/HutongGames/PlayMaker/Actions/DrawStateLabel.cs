using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000744 RID: 1860
	[Tooltip("Draws a state label for this FSM in the Game View. The label is drawn on the game object that owns the FSM. Use this to override the global setting in the PlayMaker Debug menu.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DrawStateLabel : FsmStateAction
	{
		// Token: 0x060033A3 RID: 13219 RVA: 0x000DE50C File Offset: 0x000DC70C
		public override void Reset()
		{
			this.showLabel = true;
		}

		// Token: 0x060033A4 RID: 13220 RVA: 0x000DE51C File Offset: 0x000DC71C
		public override void OnEnter()
		{
			base.Fsm.ShowStateLabel = this.showLabel.Value;
			base.Finish();
		}

		// Token: 0x040021BA RID: 8634
		[Tooltip("Set to True to show State labels, or Fals to hide them.")]
		[RequiredField]
		public FsmBool showLabel;
	}
}
