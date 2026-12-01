using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200042F RID: 1071
[MenuItem(Path = "Actions/Fire Game Event")]
public class SequenceAction_FireGameEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A69 RID: 6761 RVA: 0x00071760 File Offset: 0x0006F960
	[Entry]
	public void FireGameEvent()
	{
		Event.Activate(null, this.GameEventName, typeof(SequenceEvent_GameEvent));
		this.Out.Invoke();
	}

	// Token: 0x040011BB RID: 4539
	[Property]
	public string GameEventName = string.Empty;

	// Token: 0x040011BC RID: 4540
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
