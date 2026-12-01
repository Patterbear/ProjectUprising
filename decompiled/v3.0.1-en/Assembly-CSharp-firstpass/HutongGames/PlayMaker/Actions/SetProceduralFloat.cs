using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000843 RID: 2115
	[ActionCategory("Substance")]
	[Tooltip("Set a named float property in a Substance material. NOTE: Use Rebuild Textures after setting Substance properties.")]
	public class SetProceduralFloat : FsmStateAction
	{
		// Token: 0x0600379F RID: 14239 RVA: 0x000EB880 File Offset: 0x000E9A80
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.floatProperty = string.Empty;
			this.floatValue = 0f;
			this.everyFrame = false;
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x000EB8BC File Offset: 0x000E9ABC
		public override void OnEnter()
		{
			this.DoSetProceduralFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x000EB8D8 File Offset: 0x000E9AD8
		public override void OnUpdate()
		{
			this.DoSetProceduralFloat();
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x000EB8E0 File Offset: 0x000E9AE0
		private void DoSetProceduralFloat()
		{
		}

		// Token: 0x0400261F RID: 9759
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002620 RID: 9760
		[RequiredField]
		public FsmString floatProperty;

		// Token: 0x04002621 RID: 9761
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002622 RID: 9762
		[Tooltip("NOTE: Updating procedural materials every frame can be very slow!")]
		public bool everyFrame;
	}
}
