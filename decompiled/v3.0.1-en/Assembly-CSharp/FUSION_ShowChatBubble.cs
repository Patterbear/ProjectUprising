using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006A7 RID: 1703
[ActionCategory("Fusion")]
public class FUSION_ShowChatBubble : FsmStateAction
{
	// Token: 0x06003423 RID: 13347 RVA: 0x00127468 File Offset: 0x00125668
	public override void OnEnter()
	{
		if (this.target != null && null != this.target.Value)
		{
			ShowChatBubble component = this.target.Value.GetComponent<ShowChatBubble>();
			if (null != component)
			{
				component.Show(this.chatText, 4f);
			}
			else
			{
				Debug.LogWarning("FUSION_ShowChatBubble.OnEnter() : target does not have a ShowChatBubble component");
			}
		}
		else
		{
			Debug.LogWarning("FUSION_ShowChatBubble.OnEnter() : target has not been set");
		}
		base.Finish();
	}

	// Token: 0x04003C3D RID: 15421
	public string chatText = string.Empty;

	// Token: 0x04003C3E RID: 15422
	public FsmGameObject target;
}
