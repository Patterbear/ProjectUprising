using System;
using UnityEngine;

// Token: 0x020002EA RID: 746
[DialogueActionUsage(false)]
[Serializable]
public class DialogueActionWait : DialogueActionBase
{
	// Token: 0x060018A3 RID: 6307 RVA: 0x000AA274 File Offset: 0x000A8474
	public override string GetDescriptionText()
	{
		return string.Format("Wait for {0}", this.waitTimeSeconds);
	}

	// Token: 0x060018A4 RID: 6308 RVA: 0x000AA28C File Offset: 0x000A848C
	public override Color GetBackgroundColor()
	{
		return new Color(0.3f, 0.3f, 0.3f);
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x000AA2A4 File Offset: 0x000A84A4
	protected override void Execute()
	{
		this._startTime = Time.time;
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x000AA2B4 File Offset: 0x000A84B4
	public override bool IsStallingExecution()
	{
		return !base.IsExecuting() || !GameUtils.HasGameTimeBeenReached(this._startTime + this.waitTimeSeconds);
	}

	// Token: 0x040013E7 RID: 5095
	[Parameter("Wait time (seconds)", "")]
	public float waitTimeSeconds = 1f;

	// Token: 0x040013E8 RID: 5096
	private float _startTime = -1f;
}
