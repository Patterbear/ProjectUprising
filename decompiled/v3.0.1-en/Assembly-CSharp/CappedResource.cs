using System;
using UnityEngine;

// Token: 0x020008EC RID: 2284
public abstract class CappedResource
{
	// Token: 0x0600449B RID: 17563 RVA: 0x001653DC File Offset: 0x001635DC
	public CappedResource(eResourceType type, float maxValue)
	{
		this._type = type;
		this._maxValue = new Stat(maxValue, string.Empty);
		this._value = maxValue;
		this._previousValue = this._value;
	}

	// Token: 0x0600449C RID: 17564 RVA: 0x00165410 File Offset: 0x00163610
	public CappedResource(eResourceType type, float maxValue, float currentValue)
	{
		this._type = type;
		this._maxValue = new Stat(maxValue, string.Empty);
		this._value = currentValue;
		this._previousValue = this._value;
	}

	// Token: 0x0600449D RID: 17565 RVA: 0x00165444 File Offset: 0x00163644
	public CappedResource(eResourceType type, Stat maxValue)
	{
		this._type = type;
		this._maxValue = maxValue;
		this._value = maxValue.Value;
		this._previousValue = this._value;
	}

	// Token: 0x0600449E RID: 17566 RVA: 0x00165480 File Offset: 0x00163680
	public CappedResource(eResourceType type, Stat maxValue, float currentValue)
	{
		this._type = type;
		this._maxValue = maxValue;
		this._value = currentValue;
		this._previousValue = this._value;
	}

	// Token: 0x140000B8 RID: 184
	// (add) Token: 0x0600449F RID: 17567 RVA: 0x001654AC File Offset: 0x001636AC
	// (remove) Token: 0x060044A0 RID: 17568 RVA: 0x001654C8 File Offset: 0x001636C8
	public event CappedResource.OnValueChanged onValueChanged;

	// Token: 0x17000B2C RID: 2860
	// (get) Token: 0x060044A1 RID: 17569 RVA: 0x001654E4 File Offset: 0x001636E4
	public float Value
	{
		get
		{
			this._value = Mathf.Min(this._value, this.MaxValue.Value);
			return this._value;
		}
	}

	// Token: 0x17000B2D RID: 2861
	// (get) Token: 0x060044A2 RID: 17570 RVA: 0x00165514 File Offset: 0x00163714
	public float PreviousValue
	{
		get
		{
			return this._previousValue;
		}
	}

	// Token: 0x17000B2E RID: 2862
	// (get) Token: 0x060044A3 RID: 17571 RVA: 0x0016551C File Offset: 0x0016371C
	public Stat MaxValue
	{
		get
		{
			return this._maxValue;
		}
	}

	// Token: 0x17000B2F RID: 2863
	// (get) Token: 0x060044A4 RID: 17572 RVA: 0x00165524 File Offset: 0x00163724
	public bool IsFull
	{
		get
		{
			return this.Value == this.MaxValue.Value;
		}
	}

	// Token: 0x17000B30 RID: 2864
	// (get) Token: 0x060044A5 RID: 17573 RVA: 0x00165544 File Offset: 0x00163744
	public float Normalized
	{
		get
		{
			return this.Value / this.MaxValue.Value;
		}
	}

	// Token: 0x17000B31 RID: 2865
	// (get) Token: 0x060044A6 RID: 17574 RVA: 0x00165564 File Offset: 0x00163764
	public eResourceType Type
	{
		get
		{
			return this._type;
		}
	}

	// Token: 0x060044A7 RID: 17575 RVA: 0x0016556C File Offset: 0x0016376C
	public virtual void ChangeValue(ResourceChange change)
	{
		this._previousValue = this._value;
		if (this.onValueChanged != null)
		{
			this.onValueChanged(Mathf.Max(Mathf.Min(this._value + change.Amount, this._maxValue.Value), 0f), change);
		}
	}

	// Token: 0x060044A8 RID: 17576 RVA: 0x001655C4 File Offset: 0x001637C4
	public bool ForceSetValue(float value)
	{
		bool result = value > this._value;
		this._previousValue = this._value;
		this._value = value;
		return result;
	}

	// Token: 0x060044A9 RID: 17577 RVA: 0x001655F0 File Offset: 0x001637F0
	public override string ToString()
	{
		return (int)Mathf.Floor(this.Value) + "/" + (int)Mathf.Floor(this.MaxValue.Value);
	}

	// Token: 0x060044AA RID: 17578 RVA: 0x00165630 File Offset: 0x00163830
	public void SetLabelText(UILabel label)
	{
		if (this.UnformattedResourceAmountText == null)
		{
			this.UnformattedResourceAmountText = GlobalStringData.GetLocalizedString("ID_UI_AMT_OF_AMT", true);
		}
		label.SetLiteralText(string.Format(this.UnformattedResourceAmountText, (int)Mathf.Floor(this.Value), (int)Mathf.Floor(this.MaxValue.Value)));
	}

	// Token: 0x04004A49 RID: 19017
	protected float _value;

	// Token: 0x04004A4A RID: 19018
	protected Stat _maxValue;

	// Token: 0x04004A4B RID: 19019
	protected float _previousValue;

	// Token: 0x04004A4C RID: 19020
	protected eResourceType _type;

	// Token: 0x04004A4D RID: 19021
	private string UnformattedResourceAmountText;

	// Token: 0x02000BA4 RID: 2980
	// (Invoke) Token: 0x060059CC RID: 22988
	public delegate void OnValueChanged(float newValue, ResourceChange change);
}
