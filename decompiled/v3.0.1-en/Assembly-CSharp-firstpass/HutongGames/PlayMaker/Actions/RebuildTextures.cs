using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000840 RID: 2112
	[ActionCategory("Substance")]
	[Tooltip("Rebuilds all dirty textures. By default the rebuild is spread over multiple frames so it won't halt the game. Check Immediately to rebuild all textures in a single frame.")]
	public class RebuildTextures : FsmStateAction
	{
		// Token: 0x06003790 RID: 14224 RVA: 0x000EB760 File Offset: 0x000E9960
		public override void Reset()
		{
			this.substanceMaterial = null;
			this.immediately = false;
			this.everyFrame = false;
		}

		// Token: 0x06003791 RID: 14225 RVA: 0x000EB77C File Offset: 0x000E997C
		public override void OnEnter()
		{
			this.DoRebuildTextures();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003792 RID: 14226 RVA: 0x000EB798 File Offset: 0x000E9998
		public override void OnUpdate()
		{
			this.DoRebuildTextures();
		}

		// Token: 0x06003793 RID: 14227 RVA: 0x000EB7A0 File Offset: 0x000E99A0
		private void DoRebuildTextures()
		{
		}

		// Token: 0x04002614 RID: 9748
		[RequiredField]
		public FsmMaterial substanceMaterial;

		// Token: 0x04002615 RID: 9749
		[RequiredField]
		public FsmBool immediately;

		// Token: 0x04002616 RID: 9750
		public bool everyFrame;
	}
}
