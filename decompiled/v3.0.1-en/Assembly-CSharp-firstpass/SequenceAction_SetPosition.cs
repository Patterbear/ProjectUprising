using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200043B RID: 1083
[MenuItem(Path = "Actions/Set Position")]
public class SequenceAction_SetPosition : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A90 RID: 6800 RVA: 0x000723B0 File Offset: 0x000705B0
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			GameObject gameObject = (GameObject)this.Target.Value;
			if (this._local)
			{
				gameObject.transform.localPosition = this._newPosition;
			}
			else
			{
				gameObject.transform.position = this._newPosition;
			}
			if (this._setRotation)
			{
				gameObject.transform.localEulerAngles = this._newRotation;
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x040011F2 RID: 4594
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040011F3 RID: 4595
	[EB.Sequence.Property]
	public Vector3 _newPosition = Vector3.zero;

	// Token: 0x040011F4 RID: 4596
	[EB.Sequence.Property]
	public Vector3 _newRotation = Vector3.zero;

	// Token: 0x040011F5 RID: 4597
	[EB.Sequence.Property]
	public bool _local;

	// Token: 0x040011F6 RID: 4598
	[EB.Sequence.Property]
	public bool _setRotation;

	// Token: 0x040011F7 RID: 4599
	[Trigger]
	public Trigger Finished = new Trigger();
}
