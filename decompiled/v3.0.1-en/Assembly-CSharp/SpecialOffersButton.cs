using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A32 RID: 2610
public class SpecialOffersButton : MonoBehaviour
{
	// Token: 0x06004F7A RID: 20346 RVA: 0x00198AA8 File Offset: 0x00196CA8
	public void OpenOfferTool()
	{
		Offer mainOffer = this.GetMainOffer();
		if (mainOffer != null && mainOffer.Locations != null && mainOffer.Locations.Count > 0 && !string.IsNullOrEmpty(mainOffer.Locations[0]))
		{
			SpecialOffersUI.CheckAndShowOffers(SpecialOffersUI.CategoryNameToOfferType(mainOffer.Locations[0]), null, true);
		}
	}

	// Token: 0x06004F7B RID: 20347 RVA: 0x00198B0C File Offset: 0x00196D0C
	private IEnumerator Start()
	{
		WaitForSeconds wait = new WaitForSeconds(1f);
		for (;;)
		{
			Offer mainOffer = this.GetMainOffer();
			if (mainOffer == null || !GlobalUIData.Instance.canShowOffers.EvaluateCondition())
			{
				this.mainWidget.alpha = 0f;
			}
			else
			{
				this.mainWidget.alpha = 1f;
				if (string.IsNullOrEmpty(this._unformattedTimeString))
				{
					this._unformattedTimeString = GlobalStringData.GetLocalizedString("ID_UI_SPIRITMISSIONS_TIME", true);
				}
				TimeSpan span = TimeSpan.FromSeconds((double)(mainOffer.OfferExpireTime - EB.Time.Now));
				this.timeLeft.LiteralText = string.Format(this._unformattedTimeString, ((int)span.TotalHours).ToString("00"), span.Minutes.ToString("00"), span.Seconds.ToString("00"));
			}
			yield return wait;
		}
		yield break;
	}

	// Token: 0x06004F7C RID: 20348 RVA: 0x00198B28 File Offset: 0x00196D28
	private Offer GetMainOffer()
	{
		List<Offer> list = Hub.Instance.OffersManager.GetOffers(null);
		list = SpecialOffersUI.FilterOffersWithValidPricing(list);
		int num = int.MaxValue;
		Offer result = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].IsValid && list[i].OfferExpireTime < num)
			{
				num = list[i].OfferExpireTime;
				result = list[i];
			}
		}
		return result;
	}

	// Token: 0x04005420 RID: 21536
	public UIWidget mainWidget;

	// Token: 0x04005421 RID: 21537
	public UILabel timeLeft;

	// Token: 0x04005422 RID: 21538
	private string _unformattedTimeString = string.Empty;
}
