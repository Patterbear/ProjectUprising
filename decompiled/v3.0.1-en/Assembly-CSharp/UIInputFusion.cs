using System;

// Token: 0x02000948 RID: 2376
public class UIInputFusion : UIInput
{
	// Token: 0x060047C2 RID: 18370 RVA: 0x0017213C File Offset: 0x0017033C
	public void FusionSubmit()
	{
		if (this._hasStartedEditing)
		{
			base.Submit();
		}
	}

	// Token: 0x060047C3 RID: 18371 RVA: 0x00172150 File Offset: 0x00170350
	public void ClearInput()
	{
		this._hasStartedEditing = false;
		this.mValue = this.mDefaultText;
		this.label.LiteralText = this.mDefaultText;
	}

	// Token: 0x060047C4 RID: 18372 RVA: 0x00172184 File Offset: 0x00170384
	protected override void OnSelect(bool isSelected)
	{
		if (isSelected)
		{
			if (!this._hasStartedEditing)
			{
				this._hasStartedEditing = true;
				this.mValue = string.Empty;
			}
			base.OnSelectEvent();
		}
		else
		{
			if (this.mValue == string.Empty)
			{
				this.ClearInput();
			}
			base.OnDeselectEvent();
		}
	}

	// Token: 0x060047C5 RID: 18373 RVA: 0x001721E0 File Offset: 0x001703E0
	private void Awake()
	{
		base.value = GlobalStringData.GetLocalizedString(base.value, true);
	}

	// Token: 0x04004D11 RID: 19729
	private bool _hasStartedEditing;
}
