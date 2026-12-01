using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000758 RID: 1880
public class ComponentStatsUIController : MonoBehaviour
{
	// Token: 0x140000AA RID: 170
	// (add) Token: 0x060036FE RID: 14078 RVA: 0x001359B4 File Offset: 0x00133BB4
	// (remove) Token: 0x060036FF RID: 14079 RVA: 0x001359D0 File Offset: 0x00133BD0
	public event Action onExpanded;

	// Token: 0x1700076E RID: 1902
	// (get) Token: 0x06003700 RID: 14080 RVA: 0x001359EC File Offset: 0x00133BEC
	private StatsComponent StatsComponent
	{
		get
		{
			if (this._statsComponent == null)
			{
				GameObject gameObject = PlayerManager.LocalPlayerGameObject();
				if (gameObject != null && gameObject.GetComponent<StatsComponent>() != null)
				{
					this._statsComponent = PlayerManager.LocalPlayerGameObject().GetComponent<StatsComponent>();
				}
			}
			return this._statsComponent;
		}
	}

	// Token: 0x06003701 RID: 14081 RVA: 0x00135A44 File Offset: 0x00133C44
	public void SetItem(ItemInstance item)
	{
		this._item = item;
		if (this.nameLabel != null)
		{
			this.nameLabel.text = ((!string.IsNullOrEmpty(item.Model.displayName)) ? item.Model.displayName : "MISSING");
			this.nameLabel.color = item.Rarity.GetColor();
		}
		if (this.rarityStars != null)
		{
			this.rarityStars.SetStars(item.RarityValue, item.Model.MaxEvoRarity);
			UIFusionWidgetContainer componentInChildren = this.rarityStars.GetComponentInChildren<UIFusionWidgetContainer>();
			if (componentInChildren != null)
			{
				componentInChildren.Center();
			}
		}
		if (this.tier != null)
		{
			if (item.Model.tier > 1)
			{
				this.tier.gameObject.SetActive(true);
				this.tier.SetTier(item.Model.tier);
			}
			else
			{
				this.tier.gameObject.SetActive(false);
			}
		}
		this.feedLabel.gameObject.SetActive(item.Model.IsMaterial);
		this.feedValue.gameObject.SetActive(item.Model.IsMaterial);
		this.feedLabel.SetTextToLocalizedText();
		this.feedLabel.LiteralText = string.Format("{0} ", this.feedLabel.text);
		if (item.Model.IsGem)
		{
			this.elementContainer.SetActive(false);
			this.typeTags.gameObject.SetActive(true);
			this.typeTags.SetItem(item);
		}
		else
		{
			this.feedValue.LiteralText = item.GetSacrificeXPValue(null).ToString();
			if (item.Model.elementType != eElement.None)
			{
				this.elementContainer.SetActive(true);
				this.elementIcon.spriteName = item.Model.elementType.GetSpriteName();
				this.elementIcon.color = item.Model.elementType.GetColor();
				this.elementLabel.color = this.elementIcon.color;
				ElementInfoController component = this.elementIcon.GetComponent<ElementInfoController>();
				component.TooltipData = new ElementTooltipData
				{
					ElementType = item.Model.elementType
				};
			}
			else
			{
				this.elementContainer.SetActive(false);
			}
			this.typeTags.gameObject.SetActive(false);
		}
		this.descriptionLabel.text = item.Model.description;
		if (item.Model.IsMaterial)
		{
			UIPanel component2 = this.scrollView.GetComponent<UIPanel>();
			this.descriptionFrame.topAnchor.Set(component2.topAnchor.target, component2.topAnchor.relative, (float)component2.topAnchor.absolute);
			this.scrollView.gameObject.SetActive(false);
		}
		else
		{
			this.scrollView.gameObject.SetActive(true);
			this.descriptionFrame.topAnchor.Set(this.scrollView.transform, 0f, -10f);
		}
		this.GenerateDetailedStats();
	}

	// Token: 0x06003702 RID: 14082 RVA: 0x00135D84 File Offset: 0x00133F84
	private void GenerateDetailedStats()
	{
		if (null == this.StatsComponent)
		{
			return;
		}
		GameObject prefab = (GameObject)this.statsContainerPrefab.Value;
		this._statLabels = new List<UIListedItemStat>();
		List<StatModifier> combinedModifiers = this._item.GetCombinedModifiers(null);
		int i = 0;
		while (i < combinedModifiers.Count)
		{
			StatModifier statModifier = combinedModifiers[i];
			int scrollOrder;
			if (this.offensiveStats.Contains(statModifier.AffectedStat))
			{
				scrollOrder = 53 + i;
				goto IL_B8;
			}
			if (this.defensiveStats.Contains(statModifier.AffectedStat))
			{
				scrollOrder = 253 + i;
				goto IL_B8;
			}
			if (this.secondaryStats.Contains(statModifier.AffectedStat))
			{
				scrollOrder = 453 + i;
				goto IL_B8;
			}
			IL_C2:
			i++;
			continue;
			IL_B8:
			this.AddStat(prefab, statModifier, scrollOrder);
			goto IL_C2;
		}
		this.statTable.Reposition();
	}

	// Token: 0x06003703 RID: 14083 RVA: 0x00135E70 File Offset: 0x00134070
	private void AddStat(GameObject prefab, StatModifier modifier, int scrollOrder)
	{
		GameObject gameObject = NGUITools.AddChild(this.statTable.gameObject, prefab);
		gameObject.GetComponent<UIListedItemStat>().SetStat(modifier);
		gameObject.transform.localPosition = new Vector3(0f, (float)(-(float)scrollOrder), 0f);
		UIWidget component = gameObject.GetComponent<UIWidget>();
		component.leftAnchor.target = this.scrollView.transform;
		component.leftAnchor.absolute = 0;
		component.rightAnchor.target = this.scrollView.transform;
		component.rightAnchor.absolute = 0;
		this._statLabels.Add(gameObject.GetComponent<UIListedItemStat>());
	}

	// Token: 0x06003704 RID: 14084 RVA: 0x00135F14 File Offset: 0x00134114
	public void OnExpanded()
	{
		if (this.onExpanded != null)
		{
			this.onExpanded();
		}
	}

	// Token: 0x04003FB6 RID: 16310
	private const int kOffensiveOffset = 53;

	// Token: 0x04003FB7 RID: 16311
	private const int kDefensiveOffset = 253;

	// Token: 0x04003FB8 RID: 16312
	private const int kSecondaryOffset = 453;

	// Token: 0x04003FB9 RID: 16313
	public UILabel nameLabel;

	// Token: 0x04003FBA RID: 16314
	public UILabel descriptionLabel;

	// Token: 0x04003FBB RID: 16315
	public GameObject elementContainer;

	// Token: 0x04003FBC RID: 16316
	public UISprite elementIcon;

	// Token: 0x04003FBD RID: 16317
	public UILabel elementLabel;

	// Token: 0x04003FBE RID: 16318
	public UIItemTags typeTags;

	// Token: 0x04003FBF RID: 16319
	public UILabel feedValue;

	// Token: 0x04003FC0 RID: 16320
	public UILabel feedLabel;

	// Token: 0x04003FC1 RID: 16321
	public UIRarityStars rarityStars;

	// Token: 0x04003FC2 RID: 16322
	public UITierDisplay tier;

	// Token: 0x04003FC3 RID: 16323
	public UIScrollView scrollView;

	// Token: 0x04003FC4 RID: 16324
	public UITable statTable;

	// Token: 0x04003FC5 RID: 16325
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference statsContainerPrefab;

	// Token: 0x04003FC6 RID: 16326
	public List<eStatType> offensiveStats;

	// Token: 0x04003FC7 RID: 16327
	public List<eStatType> defensiveStats;

	// Token: 0x04003FC8 RID: 16328
	public List<eStatType> secondaryStats;

	// Token: 0x04003FC9 RID: 16329
	public UIWidget descriptionFrame;

	// Token: 0x04003FCA RID: 16330
	private List<UIListedItemStat> _statLabels;

	// Token: 0x04003FCB RID: 16331
	private ItemInstance _item;

	// Token: 0x04003FCC RID: 16332
	private StatsComponent _statsComponent;
}
