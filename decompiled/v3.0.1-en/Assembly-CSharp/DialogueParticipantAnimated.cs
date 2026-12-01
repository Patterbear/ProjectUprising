using System;

// Token: 0x020002EC RID: 748
public class DialogueParticipantAnimated
{
	// Token: 0x060018A9 RID: 6313 RVA: 0x000AA358 File Offset: 0x000A8558
	public DialogueParticipantAnimated(CharacterComponent charComp)
	{
		this._charComp = charComp;
		this._equipment = new DialogueParticipantEquipment(this._charComp.AnimController);
		this._isSpeakingOverCommLink = false;
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x060018AA RID: 6314 RVA: 0x000AA390 File Offset: 0x000A8590
	public bool StillExists
	{
		get
		{
			return null != this._charComp;
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x060018AB RID: 6315 RVA: 0x000AA3A0 File Offset: 0x000A85A0
	public CharacterComponent TheCharComp
	{
		get
		{
			return this._charComp;
		}
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x000AA3A8 File Offset: 0x000A85A8
	public void ShowComm()
	{
		this._equipment.Equip();
		if (null != this._charComp)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.DLG_Comm_Activate, true);
			this._isSpeakingOverCommLink = true;
		}
	}

	// Token: 0x060018AD RID: 6317 RVA: 0x000AA3DC File Offset: 0x000A85DC
	public void HideComm()
	{
		this._equipment.UnEquip();
		if (null != this._charComp && this._isSpeakingOverCommLink)
		{
			FusionAudio.PostEvent(FusionAudio.eEvent.DLG_Comm_Deactivate, true);
			this._isSpeakingOverCommLink = false;
		}
	}

	// Token: 0x040013EC RID: 5100
	private CharacterComponent _charComp;

	// Token: 0x040013ED RID: 5101
	private DialogueParticipantEquipment _equipment;

	// Token: 0x040013EE RID: 5102
	private bool _isSpeakingOverCommLink;
}
