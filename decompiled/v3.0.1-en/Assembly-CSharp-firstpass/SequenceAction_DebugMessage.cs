using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200042B RID: 1067
[MenuItem(Path = "Actions/Print Debug Message")]
public class SequenceAction_DebugMessage : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A63 RID: 6755 RVA: 0x000715AC File Offset: 0x0006F7AC
	[Entry]
	public void Fire()
	{
		switch (this._logType)
		{
		case 0:
			Debug.Log(this.Text, new object[0]);
			break;
		case 1:
			Debug.LogWarning(this.Text, new object[0]);
			break;
		case 2:
			Debug.LogError(this.Text, new object[0]);
			break;
		}
		this.Finished.Invoke();
	}

	// Token: 0x040011AE RID: 4526
	[Property(MapTo = typeof(SequenceAction_DebugMessage.LOG_TYPE))]
	public int _logType = 1;

	// Token: 0x040011AF RID: 4527
	[Property]
	public string Text = string.Empty;

	// Token: 0x040011B0 RID: 4528
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x0200042C RID: 1068
	private enum LOG_TYPE
	{
		// Token: 0x040011B2 RID: 4530
		LOG,
		// Token: 0x040011B3 RID: 4531
		WARNING,
		// Token: 0x040011B4 RID: 4532
		ERROR
	}
}
