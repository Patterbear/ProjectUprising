using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A7C RID: 2684
public abstract class SpiritRealmUIController : FusionScreenUI
{
	// Token: 0x0600527D RID: 21117 RVA: 0x001A8F6C File Offset: 0x001A716C
	protected virtual void Awake()
	{
		this._manager = Hub.Instance.GetManager<SpiritRealmManager>();
		this._manager.OnSpiritRealmEventUpdate += this.OnSpiritRealmEventUpdate;
		SecureCharacterRecordEntryCurrency currencyRecord = CharacterManager.Instance.CurrentCharacter.CurrencyRecord;
		currencyRecord.OnShardsUpdated = (SecureCharacterRecordEntryCurrency.ShardsUpdated)Delegate.Combine(currencyRecord.OnShardsUpdated, new SecureCharacterRecordEntryCurrency.ShardsUpdated(this.OnShardsUpdated));
	}

	// Token: 0x0600527E RID: 21118 RVA: 0x001A8FD4 File Offset: 0x001A71D4
	protected void Start()
	{
		base.StartCoroutine(this.Refresh());
	}

	// Token: 0x0600527F RID: 21119 RVA: 0x001A8FE4 File Offset: 0x001A71E4
	protected virtual IEnumerator Refresh()
	{
		SpiritRealmTrack firstTrack = Hub.Instance.GetManager<SpiritRealmManager>().GetFirstEligibleTrack();
		if (firstTrack != null)
		{
			this.background.LoadMainTexture(firstTrack.EventBackground);
		}
		yield break;
	}

	// Token: 0x06005280 RID: 21120 RVA: 0x001A9000 File Offset: 0x001A7200
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			SecureCharacterRecordEntryCurrency currencyRecord = CharacterManager.Instance.CurrentCharacter.CurrencyRecord;
			currencyRecord.OnShardsUpdated = (SecureCharacterRecordEntryCurrency.ShardsUpdated)Delegate.Remove(currencyRecord.OnShardsUpdated, new SecureCharacterRecordEntryCurrency.ShardsUpdated(this.OnShardsUpdated));
		}
		this._manager.OnSpiritRealmEventUpdate -= this.OnSpiritRealmEventUpdate;
		if (GameStateManager.Instance.State == eGameState.Overworld)
		{
			SpiritRealmStateData.CurrentData = null;
		}
	}

	// Token: 0x06005281 RID: 21121 RVA: 0x001A9080 File Offset: 0x001A7280
	protected virtual void OnShardsUpdated()
	{
	}

	// Token: 0x06005282 RID: 21122 RVA: 0x001A9084 File Offset: 0x001A7284
	protected void OnSpiritRealmEventUpdate()
	{
		base.StartCoroutine(this.Refresh());
	}

	// Token: 0x06005283 RID: 21123
	protected abstract string GetInfoModalTitle();

	// Token: 0x06005284 RID: 21124
	protected abstract string GetInfoModalBody();

	// Token: 0x06005285 RID: 21125 RVA: 0x001A9094 File Offset: 0x001A7294
	public void ShowInfoModal()
	{
		new UIDescriptionModalModel(GlobalStringData.GetLocalizedString(this.GetInfoModalBody(), true))
		{
			textTitle = this.GetInfoModalTitle()
		}.CreateAndShow();
	}

	// Token: 0x06005286 RID: 21126 RVA: 0x001A90C8 File Offset: 0x001A72C8
	public static void ShowTrackList(bool forced = false)
	{
		UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SpiritRealm/UI_SpiritRealmTrackMenu_Container", UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), forced).GetComponent<SpiritRealmTrackListUIController>();
	}

	// Token: 0x06005287 RID: 21127 RVA: 0x001A90E8 File Offset: 0x001A72E8
	public static void ShowTrack(SpiritRealmTrack track, bool forced = false)
	{
		SpiritRealmTrackMapUIController component = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/SpiritRealm/UI_SpiritRealmTrackMap_Container", UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), forced).GetComponent<SpiritRealmTrackMapUIController>();
		component.SetTrack(track);
	}

	// Token: 0x040056EC RID: 22252
	public UILabel titleLabel;

	// Token: 0x040056ED RID: 22253
	public List<UISprite> bannerSprites;

	// Token: 0x040056EE RID: 22254
	public UITextureAsync background;

	// Token: 0x040056EF RID: 22255
	protected SpiritRealmManager _manager;
}
