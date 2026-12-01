using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000958 RID: 2392
public class FactionCurrencyPanelUI : MonoBehaviour
{
	// Token: 0x06004832 RID: 18482 RVA: 0x00173D6C File Offset: 0x00171F6C
	public void SetFaction(eFaction faction)
	{
		FusionGlobalSettingsFactionReputationData.eRankType rank = faction.GetRank(eFactionDataTime.Current);
		bool flag = faction != eFaction.CodeEnd && faction != eFaction.Neutral && rank != FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered;
		this.titleLabel.text = faction.GetName();
		if (faction.GetTexturePath() != null)
		{
			this.texture.LoadMainTexture(faction.GetTexturePath());
		}
		this.texture.GetComponent<FactionInfoController>().SetFactionTooltipData(faction);
		for (int i = 0; i < this.currencies.Count; i++)
		{
			UICurrency uicurrency = this.currencies[i];
			RedeemerItem redeemer = new RedeemerItem("charactershards", faction.GetShardString(i + 1), 0, null);
			uicurrency.SetCurrentAmount(redeemer, false);
		}
		this.factionObj.SetActive(flag);
		this.factionUndiscoveredObj.SetActive(!flag);
	}

	// Token: 0x04004D7A RID: 19834
	public GameObject factionObj;

	// Token: 0x04004D7B RID: 19835
	public GameObject factionUndiscoveredObj;

	// Token: 0x04004D7C RID: 19836
	public UILabel titleLabel;

	// Token: 0x04004D7D RID: 19837
	public UITextureAsync texture;

	// Token: 0x04004D7E RID: 19838
	public List<UICurrency> currencies;
}
