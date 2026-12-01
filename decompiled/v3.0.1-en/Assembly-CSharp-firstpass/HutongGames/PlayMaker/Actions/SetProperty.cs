using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008AC RID: 2220
	[ActionCategory(ActionCategory.UnityObject)]
	[Note("\n\nDO NOT USE THIS IT WILL CRASH ON DEVICE!!!\n\n")]
	[Tooltip("Sets the value of any public property or field on the targeted Unity Object. E.g., Drag and drop any component attached to a Game Object to access its properties.")]
	public class SetProperty : FsmStateAction
	{
		// Token: 0x0600396D RID: 14701 RVA: 0x000F17B4 File Offset: 0x000EF9B4
		public override void Reset()
		{
			this.targetProperty = new FsmProperty
			{
				setProperty = true
			};
			this.everyFrame = false;
		}

		// Token: 0x0600396E RID: 14702 RVA: 0x000F17DC File Offset: 0x000EF9DC
		public override void OnEnter()
		{
			this.targetProperty.SetValue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600396F RID: 14703 RVA: 0x000F17FC File Offset: 0x000EF9FC
		public override void OnUpdate()
		{
			this.targetProperty.SetValue();
		}

		// Token: 0x040027DF RID: 10207
		public FsmProperty targetProperty;

		// Token: 0x040027E0 RID: 10208
		public bool everyFrame;
	}
}
