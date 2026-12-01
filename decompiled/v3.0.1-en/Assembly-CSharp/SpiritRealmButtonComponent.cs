using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A73 RID: 2675
public class SpiritRealmButtonComponent : MonoBehaviour
{
	// Token: 0x06005231 RID: 21041 RVA: 0x001A787C File Offset: 0x001A5A7C
	public void Start()
	{
		this._manager = Hub.Instance.GetManager<SpiritRealmManager>();
		this.UpdateButton();
		this._manager.OnSpiritRealmEventUpdate += this.UpdateButton;
	}

	// Token: 0x06005232 RID: 21042 RVA: 0x001A78B8 File Offset: 0x001A5AB8
	public void OnDestroy()
	{
		this._manager.OnSpiritRealmEventUpdate -= this.UpdateButton;
	}

	// Token: 0x06005233 RID: 21043 RVA: 0x001A78D4 File Offset: 0x001A5AD4
	public void OnButtonClick()
	{
		SpiritRealmUIController.ShowTrackList(false);
	}

	// Token: 0x06005234 RID: 21044 RVA: 0x001A78DC File Offset: 0x001A5ADC
	private void UpdateButton()
	{
		SpiritRealmTrack firstEligibleTrack = this._manager.GetFirstEligibleTrack();
		if (firstEligibleTrack != null)
		{
			FusionStarSystem fusionStarSystem = null;
			SectorMapHelper.GetSectorRoot().StarSystemsById.TryGetValue(firstEligibleTrack.EventStarSystem, out fusionStarSystem);
			if (fusionStarSystem != null)
			{
				this.systemLabel.SetFormattedText("ID_UI_SYSTEMNAME", new object[]
				{
					fusionStarSystem.DisplayName
				});
			}
			else
			{
				this.systemLabel.LiteralText = firstEligibleTrack.EventDisplayName;
			}
			this.countdown.SetExpiration("ID_UI_SPIRITREALM_ENDS", firstEligibleTrack.GetEndTime(), "ID_UI_EXPIRED");
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x0400569D RID: 22173
	public UICountdown countdown;

	// Token: 0x0400569E RID: 22174
	public UILabel systemLabel;

	// Token: 0x0400569F RID: 22175
	private SpiritRealmManager _manager;
}
