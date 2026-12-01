using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000797 RID: 1943
public class CartelInfluenceBuffsUIComponent : MonoBehaviour
{
	// Token: 0x060038B2 RID: 14514 RVA: 0x0014020C File Offset: 0x0013E40C
	public void SetBuffs(FusionSectorBattleCartelRankReward buffs)
	{
		GameObject gameObject = this.rowToCopy;
		if (gameObject == null)
		{
			gameObject = (this.rowPrefab.Value as GameObject);
		}
		List<CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo> list = new List<CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo>();
		if (buffs.GoldBoost > 0f)
		{
			list.Add(new CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo("ID_UI_CARTELBUFF_GOLD", buffs.GoldBoost));
		}
		if (buffs.MagicFindBoost > 0f)
		{
			list.Add(new CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo("ID_UI_CARTELBUFF_MAGICFIND", buffs.MagicFindBoost));
		}
		if (buffs.CartelXpBoost > 0f)
		{
			list.Add(new CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo("ID_UI_CARTELBUFF_CARTELXP", buffs.CartelXpBoost));
		}
		if (buffs.CharacterXpBoost > 0f)
		{
			list.Add(new CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo("ID_UI_CARTELBUFF_CHARACTERXP", buffs.CharacterXpBoost));
		}
		if (buffs.UltimateEnergyBoost > 0f)
		{
			list.Add(new CartelInfluenceBuffsUIComponent.CartelInfluenceBuffInfo("ID_UI_CARTELBUFF_ULTIMATEENERGY", buffs.UltimateEnergyBoost));
		}
		for (int i = 0; i < list.Count; i++)
		{
			CartelInfluenceBuffUIComponent component = NGUITools.AddChild(this.grid.gameObject, gameObject).GetComponent<CartelInfluenceBuffUIComponent>();
			component.SetBuff(list[i].type, list[i].amount);
			if (i % 2 != 0 && component.background != null)
			{
				component.background.SetActive(false);
			}
		}
		if (this.systemControlLabel != null)
		{
			NGUITools.SetActive(this.systemControlLabel.gameObject, buffs.IsControl);
		}
		if (this.influenceIcon != null)
		{
			this.influenceIcon.LoadMainTexture(buffs.InfluenceLevel.GetIcon());
		}
		this.influenceLevelLabel.text = buffs.InfluenceRatingName;
		this.grid.Reposition();
		if (this.rowToCopy != null)
		{
			this.rowToCopy.SetActive(false);
		}
	}

	// Token: 0x040041BD RID: 16829
	public UIGrid grid;

	// Token: 0x040041BE RID: 16830
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference rowPrefab;

	// Token: 0x040041BF RID: 16831
	public GameObject rowToCopy;

	// Token: 0x040041C0 RID: 16832
	public UILabel systemControlLabel;

	// Token: 0x040041C1 RID: 16833
	public UILabel influenceLevelLabel;

	// Token: 0x040041C2 RID: 16834
	public UITextureAsync influenceIcon;

	// Token: 0x02000798 RID: 1944
	public struct CartelInfluenceBuffInfo
	{
		// Token: 0x060038B3 RID: 14515 RVA: 0x00140404 File Offset: 0x0013E604
		public CartelInfluenceBuffInfo(string type, float amount)
		{
			this.type = type;
			this.amount = amount;
		}

		// Token: 0x040041C3 RID: 16835
		public string type;

		// Token: 0x040041C4 RID: 16836
		public float amount;
	}
}
