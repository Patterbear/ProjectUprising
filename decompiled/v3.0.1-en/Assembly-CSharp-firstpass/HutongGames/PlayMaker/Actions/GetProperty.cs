using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CE RID: 1998
	[Note("\n\nDO NOT USE THIS IT WILL CRASH ON DEVICE!!!\n\n")]
	[Tooltip("Gets the value of any public property or field on the targeted Unity Object and stores it in a variable. E.g., Drag and drop any component attached to a Game Object to access its properties.")]
	[ActionCategory(ActionCategory.UnityObject)]
	public class GetProperty : FsmStateAction
	{
		// Token: 0x060035BE RID: 13758 RVA: 0x000E59F0 File Offset: 0x000E3BF0
		public override void Reset()
		{
			this.targetProperty = new FsmProperty
			{
				setProperty = false
			};
			this.everyFrame = false;
		}

		// Token: 0x060035BF RID: 13759 RVA: 0x000E5A18 File Offset: 0x000E3C18
		public override void OnEnter()
		{
			this.targetProperty.GetValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x000E5A38 File Offset: 0x000E3C38
		public override void OnUpdate()
		{
			this.targetProperty.GetValue();
		}

		// Token: 0x0400242A RID: 9258
		public FsmProperty targetProperty;

		// Token: 0x0400242B RID: 9259
		public bool everyFrame;
	}
}
