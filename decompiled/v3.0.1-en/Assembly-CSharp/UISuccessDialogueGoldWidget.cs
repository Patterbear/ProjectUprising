using System;

// Token: 0x02000AAC RID: 2732
public class UISuccessDialogueGoldWidget : UISuccessDialogueCountdownWidget
{
	// Token: 0x060053DF RID: 21471 RVA: 0x001B0B84 File Offset: 0x001AED84
	public override bool ShouldDisplay()
	{
		return PlayerManager.LocalPlayerGameObject() != null && PlayerManager.LocalPlayerGameObject().GetComponent<MiscInventoryComponent>() != null && PlayerManager.LocalPlayerGameObject().GetComponent<MiscInventoryComponent>().TemporaryGold > 0;
	}

	// Token: 0x060053E0 RID: 21472 RVA: 0x001B0BCC File Offset: 0x001AEDCC
	protected override void InitializeValues()
	{
		this._initialGainedValue = PlayerManager.LocalPlayerGameObject().GetComponent<MiscInventoryComponent>().TemporaryGold;
		this._initialTotalValue = 0;
		this.soundFX = FusionAudio.eEvent.SFX_UI_Countdown_Gold;
	}
}
