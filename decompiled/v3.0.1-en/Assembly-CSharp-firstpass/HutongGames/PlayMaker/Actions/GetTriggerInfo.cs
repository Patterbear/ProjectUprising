using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E5 RID: 2021
	[Tooltip("Gets info on the last Trigger event and store in variables.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetTriggerInfo : FsmStateAction
	{
		// Token: 0x06003622 RID: 13858 RVA: 0x000E6A90 File Offset: 0x000E4C90
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.physicsMaterialName = null;
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x000E6AA0 File Offset: 0x000E4CA0
		private void StoreTriggerInfo()
		{
			if (base.Fsm.TriggerCollider == null)
			{
				return;
			}
			this.gameObjectHit.Value = base.Fsm.TriggerCollider.gameObject;
			this.physicsMaterialName.Value = base.Fsm.TriggerCollider.material.name;
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x000E6B00 File Offset: 0x000E4D00
		public override void OnEnter()
		{
			this.StoreTriggerInfo();
			base.Finish();
		}

		// Token: 0x04002488 RID: 9352
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectHit;

		// Token: 0x04002489 RID: 9353
		[UIHint(UIHint.Variable)]
		[Tooltip("Useful for triggering different effects. Audio, particles...")]
		public FsmString physicsMaterialName;
	}
}
