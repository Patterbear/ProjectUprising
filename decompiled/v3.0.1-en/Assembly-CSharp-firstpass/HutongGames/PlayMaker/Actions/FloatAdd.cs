using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000752 RID: 1874
	[Tooltip("Adds a value to a Float Variable.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatAdd : FsmStateAction
	{
		// Token: 0x060033DF RID: 13279 RVA: 0x000DF32C File Offset: 0x000DD52C
		public override void Reset()
		{
			this.floatVariable = null;
			this.add = null;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x060033E0 RID: 13280 RVA: 0x000DF34C File Offset: 0x000DD54C
		public override void OnEnter()
		{
			this.DoFloatAdd();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000DF368 File Offset: 0x000DD568
		public override void OnUpdate()
		{
			this.DoFloatAdd();
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x000DF370 File Offset: 0x000DD570
		private void DoFloatAdd()
		{
			if (!this.perSecond)
			{
				this.floatVariable.Value += this.add.Value;
			}
			else
			{
				this.floatVariable.Value += this.add.Value * Time.deltaTime;
			}
		}

		// Token: 0x040021F8 RID: 8696
		[Tooltip("The Float variable to add to.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040021F9 RID: 8697
		[Tooltip("Amount to add.")]
		[RequiredField]
		public FsmFloat add;

		// Token: 0x040021FA RID: 8698
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x040021FB RID: 8699
		[Tooltip("Used with Every Frame. Adds the value over one second to make the operation frame rate independent.")]
		public bool perSecond;
	}
}
