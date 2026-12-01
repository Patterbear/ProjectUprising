using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080A RID: 2058
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Register this server on the master server.\n\nIf the master server address information has not been changed the default Unity master server will be used.")]
	public class MasterServerRegisterHost : FsmStateAction
	{
		// Token: 0x060036C4 RID: 14020 RVA: 0x000E8E98 File Offset: 0x000E7098
		public override void Reset()
		{
			this.gameTypeName = null;
			this.gameName = null;
			this.comment = null;
		}

		// Token: 0x060036C5 RID: 14021 RVA: 0x000E8EB0 File Offset: 0x000E70B0
		public override void OnEnter()
		{
			this.DoMasterServerRegisterHost();
			base.Finish();
		}

		// Token: 0x060036C6 RID: 14022 RVA: 0x000E8EC0 File Offset: 0x000E70C0
		private void DoMasterServerRegisterHost()
		{
			MasterServer.RegisterHost(this.gameTypeName.Value, this.gameName.Value, this.comment.Value);
		}

		// Token: 0x04002555 RID: 9557
		[RequiredField]
		[Tooltip("The unique game type name.")]
		public FsmString gameTypeName;

		// Token: 0x04002556 RID: 9558
		[RequiredField]
		[Tooltip("The game name.")]
		public FsmString gameName;

		// Token: 0x04002557 RID: 9559
		[Tooltip("Optional comment")]
		public FsmString comment;
	}
}
