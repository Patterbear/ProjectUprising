using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000450 RID: 1104
[MenuItem(Path = "Variables/Sequence", VariableType = typeof(GameObject))]
public class SequenceVariable_Sequence : Variable
{
	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x000734B0 File Offset: 0x000716B0
	// (set) Token: 0x06001AD1 RID: 6865 RVA: 0x00073514 File Offset: 0x00071714
	public override object Value
	{
		get
		{
			if (this.sequenceObject == null)
			{
				this.sequenceObject = GameObject.Find(this.SequenceId);
				if (this.sequenceObject == null)
				{
					EB.Debug.Log("SEQUENCEVARIABLE_SEQUENCE ERROR - CANNOT FIND SEQUENCE " + this.SequenceId, new object[0]);
					return null;
				}
			}
			return this.sequenceObject;
		}
		set
		{
			this.sequenceObject = (GameObject)value;
			this.SequenceId = this.sequenceObject.name;
		}
	}

	// Token: 0x04001241 RID: 4673
	[EB.Sequence.Property(Hint = "Sequence", NonEditable = true)]
	public string SequenceId = string.Empty;

	// Token: 0x04001242 RID: 4674
	private GameObject sequenceObject;
}
