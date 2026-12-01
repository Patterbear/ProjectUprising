using System;

// Token: 0x020009E2 RID: 2530
public abstract class SlotController<T> : SlotController where T : GearInstance
{
	// Token: 0x17000C9A RID: 3226
	// (get) Token: 0x06004D13 RID: 19731 RVA: 0x0018C488 File Offset: 0x0018A688
	// (set) Token: 0x06004D14 RID: 19732 RVA: 0x0018C490 File Offset: 0x0018A690
	public T GearInstance { get; private set; }

	// Token: 0x06004D15 RID: 19733 RVA: 0x0018C49C File Offset: 0x0018A69C
	public void SetCharacter(CharacterRecord character)
	{
		this._characterRecord = character;
	}

	// Token: 0x06004D16 RID: 19734 RVA: 0x0018C4A8 File Offset: 0x0018A6A8
	public CharacterRecord GetCharacter()
	{
		return this._characterRecord;
	}

	// Token: 0x06004D17 RID: 19735 RVA: 0x0018C4B0 File Offset: 0x0018A6B0
	public void SetDisplayMode(eGearDisplayMode mode)
	{
		this._displayMode = mode;
	}

	// Token: 0x06004D18 RID: 19736 RVA: 0x0018C4BC File Offset: 0x0018A6BC
	public eGearDisplayMode GetDisplayMode()
	{
		return this._displayMode;
	}

	// Token: 0x06004D19 RID: 19737 RVA: 0x0018C4C4 File Offset: 0x0018A6C4
	public virtual bool IsRelevantForGear(T gearInstance)
	{
		return true;
	}

	// Token: 0x06004D1A RID: 19738 RVA: 0x0018C4C8 File Offset: 0x0018A6C8
	public void Refresh()
	{
		NGUITools.SetActive(this.gearController.gameObject, this.GearInstance != null || !this.hideGearWhenEmpty);
		if (this.GearInstance != null)
		{
			this.gearController.SetCharacter(this._characterRecord);
			this.gearController.SetGearInstance(this._displayMode, this.GearInstance);
		}
		this.OnSetGear();
	}

	// Token: 0x06004D1B RID: 19739 RVA: 0x0018C540 File Offset: 0x0018A740
	public void SetGear(T gearInstance)
	{
		if (this.GearInstance != gearInstance)
		{
			this.GearInstance = gearInstance;
			this.Refresh();
		}
	}

	// Token: 0x06004D1C RID: 19740 RVA: 0x0018C568 File Offset: 0x0018A768
	protected virtual void OnSetGear()
	{
	}

	// Token: 0x06004D1D RID: 19741 RVA: 0x0018C56C File Offset: 0x0018A76C
	protected override void Awake()
	{
		if (this.gearController == null)
		{
			this.gearController = base.GetComponent<GearController<T>>();
		}
		base.PrepareComponents();
	}

	// Token: 0x040051A8 RID: 20904
	public new GearController<T> gearController;

	// Token: 0x040051A9 RID: 20905
	private CharacterRecord _characterRecord;

	// Token: 0x040051AA RID: 20906
	private eGearDisplayMode _displayMode = eGearDisplayMode.EquipGearScreen;
}
