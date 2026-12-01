using System;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084F RID: 2127
	[ActionCategory(ActionCategory.Level)]
	[Tooltip("Restarts current level.")]
	public class RestartLevel : FsmStateAction
	{
		// Token: 0x060037CD RID: 14285 RVA: 0x000EC478 File Offset: 0x000EA678
		public override void OnEnter()
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().path);
			base.Finish();
		}
	}
}
