using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000841 RID: 2113
	[Tooltip("Set a named bool property in a Substance material. NOTE: Use Rebuild Textures after setting Substance properties.")]
	[ActionCategory("Substance")]
	public class SetProceduralBoolean : FsmStateAction
	{
		// Token: 0x06003795 RID: 14229 RVA: 0x000EB7AC File Offset: 0x000E99AC
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.boolProperty = string.Empty;
			this.boolValue = false;
			this.everyFrame = false;
		}

		// Token: 0x06003796 RID: 14230 RVA: 0x000EB7E4 File Offset: 0x000E99E4
		public override void OnEnter()
		{
			this.DoSetProceduralFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003797 RID: 14231 RVA: 0x000EB800 File Offset: 0x000E9A00
		public override void OnUpdate()
		{
			this.DoSetProceduralFloat();
		}

		// Token: 0x06003798 RID: 14232 RVA: 0x000EB808 File Offset: 0x000E9A08
		private void DoSetProceduralFloat()
		{
		}

		// Token: 0x04002617 RID: 9751
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002618 RID: 9752
		[RequiredField]
		public FsmString boolProperty;

		// Token: 0x04002619 RID: 9753
		[RequiredField]
		public FsmBool boolValue;

		// Token: 0x0400261A RID: 9754
		[Tooltip("NOTE: Updating procedural materials every frame can be very slow!")]
		public bool everyFrame;
	}
}
