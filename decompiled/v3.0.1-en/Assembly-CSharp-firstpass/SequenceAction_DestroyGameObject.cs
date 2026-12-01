using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200042D RID: 1069
[MenuItem(Path = "Actions/Destroy GameObject")]
public class SequenceAction_DestroyGameObject : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A65 RID: 6757 RVA: 0x00071644 File Offset: 0x0006F844
	[Entry]
	public void Destroy()
	{
		GameObject gameObject = (GameObject)this.Target.Value;
		if (gameObject == null)
		{
			EB.Debug.LogWarning("No Target to destroy. Sequence: " + base.Parent.name, new object[0]);
			this.Out.Invoke();
			return;
		}
		UnityEngine.Object.Destroy(gameObject);
		this.Out.Invoke();
	}

	// Token: 0x040011B5 RID: 4533
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040011B6 RID: 4534
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
