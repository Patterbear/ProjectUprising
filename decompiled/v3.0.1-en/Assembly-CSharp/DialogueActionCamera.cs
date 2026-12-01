using System;
using UnityEngine;

// Token: 0x020002D5 RID: 725
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionCamera : DialogueActionBase
{
	// Token: 0x06001849 RID: 6217 RVA: 0x000A8BD0 File Offset: 0x000A6DD0
	public override Color GetBackgroundColor()
	{
		return DialogueActionCamera._actionCamera;
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x000A8BD8 File Offset: 0x000A6DD8
	protected override void Execute()
	{
		this.camera.Execute();
	}

	// Token: 0x04001387 RID: 4999
	private static readonly Color _actionCamera = new Color(0.762f, 0.485f, 1f);

	// Token: 0x04001388 RID: 5000
	public Dialogue.DialogueData.DialoguePointCamera camera = new Dialogue.DialogueData.DialoguePointCamera();
}
