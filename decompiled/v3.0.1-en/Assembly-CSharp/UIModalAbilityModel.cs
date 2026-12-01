using System;

// Token: 0x02000A19 RID: 2585
public class UIModalAbilityModel : UIModalModel
{
	// Token: 0x06004EE3 RID: 20195 RVA: 0x001961AC File Offset: 0x001943AC
	public UIModalAbilityModel()
	{
		this.visualStyle = eModalVisualStyle.Ability;
	}

	// Token: 0x17000CD1 RID: 3281
	// (get) Token: 0x06004EE4 RID: 20196 RVA: 0x001961BC File Offset: 0x001943BC
	// (set) Token: 0x06004EE5 RID: 20197 RVA: 0x001961C4 File Offset: 0x001943C4
	public eSlotNumber Slot
	{
		get
		{
			return this._slot;
		}
		set
		{
			this._slot = value;
			GestureUIData gestureData = GlobalUIData.Instance.GetGestureData(value);
			if (gestureData != null)
			{
				this._gestureData = gestureData.classPrefabs.Find((GestureUIData.ClassPrefabData data) => data.characterModel.GetId() == CharacterManager.Instance.CurrentCharacter.GeneralRecord.CharacterModel.GetId());
			}
		}
	}

	// Token: 0x17000CD2 RID: 3282
	// (get) Token: 0x06004EE6 RID: 20198 RVA: 0x00196218 File Offset: 0x00194418
	public string AbilityText
	{
		get
		{
			return (this._gestureData != null) ? this._gestureData.modalGestureText : string.Empty;
		}
	}

	// Token: 0x17000CD3 RID: 3283
	// (get) Token: 0x06004EE7 RID: 20199 RVA: 0x00196248 File Offset: 0x00194448
	public string ButtonText
	{
		get
		{
			return (this._gestureData != null) ? this._gestureData.modalButtonText : string.Empty;
		}
	}

	// Token: 0x17000CD4 RID: 3284
	// (get) Token: 0x06004EE8 RID: 20200 RVA: 0x00196278 File Offset: 0x00194478
	public string GestureSpriteName
	{
		get
		{
			return this._slot.GetAssociatedUISprite();
		}
	}

	// Token: 0x17000CD5 RID: 3285
	// (get) Token: 0x06004EE9 RID: 20201 RVA: 0x00196288 File Offset: 0x00194488
	public string GesturePrefabPath
	{
		get
		{
			return (this._gestureData != null) ? this._gestureData.PrefabPath : null;
		}
	}

	// Token: 0x04005339 RID: 21305
	public string iconPath;

	// Token: 0x0400533A RID: 21306
	private GestureUIData.ClassPrefabData _gestureData;

	// Token: 0x0400533B RID: 21307
	private eSlotNumber _slot;
}
