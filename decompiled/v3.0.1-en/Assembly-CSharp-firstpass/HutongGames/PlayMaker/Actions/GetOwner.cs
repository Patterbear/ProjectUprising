using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CA RID: 1994
	[Tooltip("Gets the Game Object that owns the FSM and stores it in a game object variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetOwner : FsmStateAction
	{
		// Token: 0x060035B0 RID: 13744 RVA: 0x000E57DC File Offset: 0x000E39DC
		public override void Reset()
		{
			this.storeGameObject = null;
		}

		// Token: 0x060035B1 RID: 13745 RVA: 0x000E57E8 File Offset: 0x000E39E8
		public override void OnEnter()
		{
			this.storeGameObject.Value = base.Owner;
			base.Finish();
		}

		// Token: 0x0400241F RID: 9247
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject storeGameObject;
	}
}
