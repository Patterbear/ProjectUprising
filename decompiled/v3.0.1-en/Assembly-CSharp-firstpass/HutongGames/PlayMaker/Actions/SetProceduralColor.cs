using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000842 RID: 2114
	[Tooltip("Set a named color property in a Substance material. NOTE: Use Rebuild Textures after setting Substance properties.")]
	[ActionCategory("Substance")]
	public class SetProceduralColor : FsmStateAction
	{
		// Token: 0x0600379A RID: 14234 RVA: 0x000EB814 File Offset: 0x000E9A14
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.colorProperty = string.Empty;
			this.colorValue = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x000EB850 File Offset: 0x000E9A50
		public override void OnEnter()
		{
			this.DoSetProceduralFloat();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x000EB86C File Offset: 0x000E9A6C
		public override void OnUpdate()
		{
			this.DoSetProceduralFloat();
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x000EB874 File Offset: 0x000E9A74
		private void DoSetProceduralFloat()
		{
		}

		// Token: 0x0400261B RID: 9755
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x0400261C RID: 9756
		[RequiredField]
		public FsmString colorProperty;

		// Token: 0x0400261D RID: 9757
		[RequiredField]
		public FsmColor colorValue;

		// Token: 0x0400261E RID: 9758
		[Tooltip("NOTE: Updating procedural materials every frame can be very slow!")]
		public bool everyFrame;
	}
}
