using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200044D RID: 1101
[MenuItem(Path = "Variables/Number", VariableType = typeof(float))]
public class SequenceVariable_Number : Variable
{
	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x0007317C File Offset: 0x0007137C
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x0007318C File Offset: 0x0007138C
	// (set) Token: 0x06001AC4 RID: 6852 RVA: 0x000731EC File Offset: 0x000713EC
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return (float)VariableManager.Instance.GetNumber(this.Name, (double)this.IntialValue);
			}
			float? value = this._value;
			return (value == null) ? this.IntialValue : value.Value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (float)value);
			}
			else
			{
				this._value = new float?((float)value);
				base.ValueChanged();
			}
		}
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x0007323C File Offset: 0x0007143C
	public override void Init()
	{
		base.Init();
		if (this.IsGlobal)
		{
			Debug.LogWarning("SequenceVariable_Number Sequence: " + base.Parent.name + " Name:" + this.Name, new object[0]);
			if (VariableManager.Instance == null)
			{
				Debug.LogWarning("SEQUENCE VAR MANAGER IS NULL!", new object[0]);
			}
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x000732B8 File Offset: 0x000714B8
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x000732E8 File Offset: 0x000714E8
	[Entry]
	public void Inc()
	{
		this.Value = (float)this.Value + 1f;
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x00073308 File Offset: 0x00071508
	[Entry]
	public void Dec()
	{
		this.Value = (float)this.Value - 1f;
	}

	// Token: 0x0400123B RID: 4667
	[Property]
	public float IntialValue;

	// Token: 0x0400123C RID: 4668
	[Property]
	public string Name = string.Empty;

	// Token: 0x0400123D RID: 4669
	private float? _value;
}
