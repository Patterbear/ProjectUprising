using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000439 RID: 1081
[MenuItem(Path = "Actions/Send Message")]
public class SequenceAction_SendMessage : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A8B RID: 6795 RVA: 0x000721E4 File Offset: 0x000703E4
	[Entry]
	public void Fire()
	{
		GameObject gameObject = (GameObject)this.target.Value;
		if (gameObject != null && this.arg.Value != null)
		{
			gameObject.SendMessage(this.functionName, this.arg.Value, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject != null)
		{
			gameObject.SendMessage(this.functionName, SendMessageOptions.RequireReceiver);
		}
		else if (gameObject == null)
		{
			EB.Debug.LogWarning("GameObject is null at: " + this.ToString(), new object[0]);
		}
		else if (this.arg.Value == null)
		{
			EB.Debug.LogWarning("Argument is null at: " + this.ToString(), new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x040011EA RID: 4586
	[EB.Sequence.Property]
	public string functionName = string.Empty;

	// Token: 0x040011EB RID: 4587
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable target = Variable.Null;

	// Token: 0x040011EC RID: 4588
	[Variable]
	public Variable arg = Variable.Null;

	// Token: 0x040011ED RID: 4589
	[Trigger]
	public Trigger Finished = new Trigger();
}
