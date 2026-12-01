using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000937 RID: 2359
public class ButtonStateController : MonoBehaviour
{
	// Token: 0x06004719 RID: 18201 RVA: 0x0016EC38 File Offset: 0x0016CE38
	protected void Start()
	{
		if (this.button == null)
		{
			Debug.LogWarning("ButtonStateController can't update button state because no button is assigned!");
			return;
		}
		bool flag = false;
		foreach (eGameState eGameState in this.gameStates)
		{
			if (eGameState == GameStateManager.Instance.State)
			{
				flag = true;
				break;
			}
		}
		if (this.shouldDestroy && !flag)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			this.button.isEnabled = flag;
		}
	}

	// Token: 0x04004C8E RID: 19598
	public List<eGameState> gameStates;

	// Token: 0x04004C8F RID: 19599
	public UIButton button;

	// Token: 0x04004C90 RID: 19600
	public bool shouldDestroy;
}
