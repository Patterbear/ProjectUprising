using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BD RID: 1981
	[Tooltip("Gets a Game Object's Layer and stores it in an Int Variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetLayer : FsmStateAction
	{
		// Token: 0x0600357C RID: 13692 RVA: 0x000E4EF0 File Offset: 0x000E30F0
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x000E4F08 File Offset: 0x000E3108
		public override void OnEnter()
		{
			this.DoGetLayer();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x000E4F24 File Offset: 0x000E3124
		public override void OnUpdate()
		{
			this.DoGetLayer();
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x000E4F2C File Offset: 0x000E312C
		private void DoGetLayer()
		{
			if (this.gameObject.Value == null)
			{
				return;
			}
			this.storeResult.Value = this.gameObject.Value.layer;
		}

		// Token: 0x040023F4 RID: 9204
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x040023F5 RID: 9205
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeResult;

		// Token: 0x040023F6 RID: 9206
		public bool everyFrame;
	}
}
