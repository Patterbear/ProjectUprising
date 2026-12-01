using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000757 RID: 1879
public class HeroStatsUIController : MonoBehaviour
{
	// Token: 0x140000A9 RID: 169
	// (add) Token: 0x060036E7 RID: 14055 RVA: 0x001350E8 File Offset: 0x001332E8
	// (remove) Token: 0x060036E8 RID: 14056 RVA: 0x00135104 File Offset: 0x00133304
	public event Action onExpanded;

	// Token: 0x060036E9 RID: 14057 RVA: 0x00135120 File Offset: 0x00133320
	private void Start()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			ItemInventoryComponent component = gameObject.GetComponent<ItemInventoryComponent>();
			component.ItemPowerUpEvent += this.OnItemPowerUpOrEvo;
			component.ItemEvolveEvent += this.OnItemPowerUpOrEvo;
		}
		this.UpdateGeneralStats();
		this.GenerateDetailedStats();
	}

	// Token: 0x060036EA RID: 14058 RVA: 0x00135178 File Offset: 0x00133378
	public void OnEnable()
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.ItemEquippedEvent += this.OnItemEquipped;
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.ItemSetChangedEvent += this.OnItemSetChanged;
		}
	}

	// Token: 0x060036EB RID: 14059 RVA: 0x001351D4 File Offset: 0x001333D4
	public void OnDisable()
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.ItemEquippedEvent -= this.OnItemEquipped;
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.ItemSetChangedEvent -= this.OnItemSetChanged;
		}
	}

	// Token: 0x060036EC RID: 14060 RVA: 0x00135230 File Offset: 0x00133430
	private void OnDestroy()
	{
		if (!GameEngine.IsShuttingDown)
		{
			GameObject gameObject = PlayerManager.LocalPlayerGameObject();
			if (gameObject != null)
			{
				ItemInventoryComponent component = gameObject.GetComponent<ItemInventoryComponent>();
				component.ItemPowerUpEvent -= this.OnItemPowerUpOrEvo;
				component.ItemEvolveEvent -= this.OnItemPowerUpOrEvo;
			}
		}
	}

	// Token: 0x060036ED RID: 14061 RVA: 0x00135284 File Offset: 0x00133484
	public void SetStatSource(SecureCharacterRecordEntryGeneral record, IBasicPlayerStats stats)
	{
		this._record = record;
		this._stats = stats;
		this.UpdateStats();
	}

	// Token: 0x060036EE RID: 14062 RVA: 0x0013529C File Offset: 0x0013349C
	public void UpdateStats()
	{
		this.UpdateGeneralStats();
		this.UpdateDetailedStats();
	}

	// Token: 0x060036EF RID: 14063 RVA: 0x001352AC File Offset: 0x001334AC
	private void UpdateGeneralStats()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject == null)
		{
			return;
		}
		this._stats = (this._stats ?? gameObject.GetComponent<StatsComponent>());
		if (this._stats == null)
		{
			return;
		}
		this._record = (this._record ?? CharacterManager.Instance.CurrentCharacter.GeneralRecord);
		int offense = MetaPowerCalculator.GetOffense(this._stats, null, null, null);
		int defense = MetaPowerCalculator.GetDefense(this._stats, eDamageType.None, false);
		int metaPower = MetaPowerCalculator.GetMetaPower(this._stats);
		this.nameLabel.text = "ID_TOKEN_CHAR_NAME";
		this.SetLabelText(this.levelLabel, this._record.level.ToString());
		this.SetLabelText(this.offenseLabel, offense.ToString());
		this.SetLabelText(this.defenseLabel, defense.ToString());
		this.SetLabelText(this.metaPowerLabel, metaPower.ToString());
		this.metaPowerLabelName.text = "ID_UI_YOUR_POWER";
		MiscInventoryComponent.SetupLevelSliderAndLabel(this._record.xp, this.xpSlider, this.xpLabel);
	}

	// Token: 0x060036F0 RID: 14064 RVA: 0x001353E0 File Offset: 0x001335E0
	private void GenerateDetailedStats()
	{
		if (!this.showDetailedStats)
		{
			return;
		}
		this.UpdateRatingButtonLabel();
		if (this._stats == null)
		{
			GameObject gameObject = PlayerManager.LocalPlayerGameObject();
			if (gameObject == null)
			{
				return;
			}
			this._stats = (this._stats ?? gameObject.GetComponent<StatsComponent>());
			if (this._stats == null)
			{
				return;
			}
		}
		GameObject prefab = (GameObject)this.statsContainerPrefab.Value;
		this._statLabels = new List<HeroStatLabel>();
		int num = 0;
		int num2 = 1;
		for (int i = 0; i < this.characterStats.Length; i++)
		{
			eStatType eStatType = this.characterStats[i];
			eElement element = eElement.None;
			if (eStatType == eStatType.ElementDamageRating || eStatType == eStatType.ElementProtectionRating || eStatType == eStatType.ElementDamage || eStatType == eStatType.ElementProtection)
			{
				element = this.elementsUsed[num];
				num++;
			}
			this.AddStat(prefab, eStatType, this._stats, num2, this.characterLabel.color, element);
			num2++;
		}
		num2++;
		num = 0;
		for (int j = 0; j < this.offensiveStats.Length; j++)
		{
			eStatType eStatType2 = this.offensiveStats[j];
			eElement element2 = eElement.None;
			if (eStatType2 == eStatType.ElementDamageRating || eStatType2 == eStatType.ElementProtectionRating || eStatType2 == eStatType.ElementDamage || eStatType2 == eStatType.ElementProtection)
			{
				element2 = this.elementsUsed[num];
				num++;
			}
			this.AddStat(prefab, eStatType2, this._stats, num2, this.offenseLabel.color, element2);
			num2++;
		}
		num2++;
		num = 0;
		for (int k = 0; k < this.defensiveStats.Length; k++)
		{
			eStatType eStatType3 = this.defensiveStats[k];
			eElement element3 = eElement.None;
			if (eStatType3 == eStatType.ElementDamageRating || eStatType3 == eStatType.ElementProtectionRating || eStatType3 == eStatType.ElementDamage || eStatType3 == eStatType.ElementProtection)
			{
				element3 = this.elementsUsed[num];
				num++;
			}
			this.AddStat(prefab, eStatType3, this._stats, num2, this.defenseLabel.color, element3);
			num2++;
		}
		num2++;
		for (int l = 0; l < this.secondaryStats.Length; l++)
		{
			eStatType stat = this.secondaryStats[l];
			this.AddStat(prefab, stat, this._stats, num2, this.secondaryLabel.color, eElement.None);
			num2++;
		}
		this.statTable.Reposition();
	}

	// Token: 0x060036F1 RID: 14065 RVA: 0x00135640 File Offset: 0x00133840
	private void UpdateDetailedStats()
	{
		if (this._stats == null)
		{
			GameObject gameObject = PlayerManager.LocalPlayerGameObject();
			if (gameObject == null)
			{
				return;
			}
			this._stats = (this._stats ?? gameObject.GetComponent<StatsComponent>());
			if (this._stats == null)
			{
				return;
			}
		}
		if (this._statLabels != null)
		{
			foreach (HeroStatLabel heroStatLabel in this._statLabels)
			{
				if (this._isRating)
				{
					heroStatLabel.ShowPercentage();
				}
				else
				{
					heroStatLabel.ShowFlatValue();
				}
			}
		}
	}

	// Token: 0x060036F2 RID: 14066 RVA: 0x0013570C File Offset: 0x0013390C
	private void SetLabelText(UILabel label, string value)
	{
		if (label != null)
		{
			label.LiteralText = value;
		}
	}

	// Token: 0x060036F3 RID: 14067 RVA: 0x00135724 File Offset: 0x00133924
	private void AddStat(GameObject prefab, eStatType stat, IBasicPlayerStats statsComponent, int scrollOrder, Color statColor, eElement element = eElement.None)
	{
		MetaStat metaStat = statsComponent.GetMetaStat(stat);
		if (metaStat != null)
		{
			this.AddStat(prefab, metaStat.GetOrAddStat(element), statsComponent, scrollOrder, statColor);
			return;
		}
		this.AddStat(prefab, statsComponent.GetStat(stat), statsComponent, scrollOrder, statColor);
	}

	// Token: 0x060036F4 RID: 14068 RVA: 0x0013576C File Offset: 0x0013396C
	private void AddStat(GameObject prefab, Stat stat, IBasicPlayerStats statsComponent, int scrollOrder, Color statColor)
	{
		GameObject gameObject = NGUITools.AddChild(this.statTable.gameObject, prefab);
		gameObject.GetComponent<HeroStatLabel>().SetStat(this._stats, stat, statColor);
		gameObject.transform.SetSiblingIndex(scrollOrder);
		UIWidget component = gameObject.GetComponent<UIWidget>();
		component.leftAnchor.target = this.scrollView.transform;
		component.leftAnchor.absolute = 0;
		component.rightAnchor.target = this.scrollView.transform;
		component.rightAnchor.absolute = 0;
		this._statLabels.Add(gameObject.GetComponent<HeroStatLabel>());
	}

	// Token: 0x060036F5 RID: 14069 RVA: 0x00135808 File Offset: 0x00133A08
	private string GetStatNum(Stat stat)
	{
		return (!this._isRating && stat.IsRating) ? UIUtils.FormatPercentageString((stat.GetRatingValue(CharacterManager.Instance.CurrentCharacter.GeneralRecord.level) * 100f).ToString("#0.00", UIUtils.CultureInfo)) : stat.Value.ToString();
	}

	// Token: 0x060036F6 RID: 14070 RVA: 0x00135878 File Offset: 0x00133A78
	public void OnSwitchBtnClick()
	{
		this._isRating = !this._isRating;
		this.UpdateRatingButtonLabel();
		foreach (HeroStatLabel heroStatLabel in this._statLabels)
		{
			if (this._isRating)
			{
				heroStatLabel.ShowPercentage();
			}
			else
			{
				heroStatLabel.ShowFlatValue();
			}
		}
	}

	// Token: 0x060036F7 RID: 14071 RVA: 0x00135908 File Offset: 0x00133B08
	private void UpdateRatingButtonLabel()
	{
		if (this.switchBtnLabel != null)
		{
			this.switchBtnLabel.text = ((!this._isRating) ? "ID_UI_RATINGS" : "ID_UI_PERCENTAGE");
		}
	}

	// Token: 0x060036F8 RID: 14072 RVA: 0x0013594C File Offset: 0x00133B4C
	public void OnExpanded()
	{
		if (this.onExpanded != null)
		{
			this.onExpanded();
		}
	}

	// Token: 0x060036F9 RID: 14073 RVA: 0x00135964 File Offset: 0x00133B64
	private void OnItemEquipped(eItemSlot slot, ItemInstance item)
	{
		this.OnItemChange();
	}

	// Token: 0x060036FA RID: 14074 RVA: 0x0013596C File Offset: 0x00133B6C
	private void OnItemSetChanged()
	{
		this.OnItemChange();
	}

	// Token: 0x060036FB RID: 14075 RVA: 0x00135974 File Offset: 0x00133B74
	private void OnItemChange()
	{
		this.UpdateStats();
		if (this.attractTween != null)
		{
			this.attractTween.ResetToBeginning();
			this.attractTween.PlayForward();
		}
	}

	// Token: 0x060036FC RID: 14076 RVA: 0x001359A4 File Offset: 0x00133BA4
	private void OnItemPowerUpOrEvo(ItemInstance newItem)
	{
		this.UpdateStats();
	}

	// Token: 0x04003F9C RID: 16284
	public bool showDetailedStats = true;

	// Token: 0x04003F9D RID: 16285
	public UILabel nameLabel;

	// Token: 0x04003F9E RID: 16286
	public UILabel levelLabel;

	// Token: 0x04003F9F RID: 16287
	public UILabel metaPowerLabel;

	// Token: 0x04003FA0 RID: 16288
	public UILabel metaPowerLabelName;

	// Token: 0x04003FA1 RID: 16289
	public UILabel characterLabel;

	// Token: 0x04003FA2 RID: 16290
	public UILabel offenseLabel;

	// Token: 0x04003FA3 RID: 16291
	public UILabel defenseLabel;

	// Token: 0x04003FA4 RID: 16292
	public UILabel secondaryLabel;

	// Token: 0x04003FA5 RID: 16293
	public UILabel xpLabel;

	// Token: 0x04003FA6 RID: 16294
	public UISlider xpSlider;

	// Token: 0x04003FA7 RID: 16295
	public UIScrollView scrollView;

	// Token: 0x04003FA8 RID: 16296
	public UITable statTable;

	// Token: 0x04003FA9 RID: 16297
	public UILabel switchBtnLabel;

	// Token: 0x04003FAA RID: 16298
	public UITweener attractTween;

	// Token: 0x04003FAB RID: 16299
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference statsContainerPrefab;

	// Token: 0x04003FAC RID: 16300
	public eStatType[] characterStats;

	// Token: 0x04003FAD RID: 16301
	public eStatType[] offensiveStats;

	// Token: 0x04003FAE RID: 16302
	public eStatType[] defensiveStats;

	// Token: 0x04003FAF RID: 16303
	public eStatType[] secondaryStats;

	// Token: 0x04003FB0 RID: 16304
	public eElement[] elementsUsed;

	// Token: 0x04003FB1 RID: 16305
	private bool _isRating;

	// Token: 0x04003FB2 RID: 16306
	private SecureCharacterRecordEntryGeneral _record;

	// Token: 0x04003FB3 RID: 16307
	private IBasicPlayerStats _stats;

	// Token: 0x04003FB4 RID: 16308
	private List<HeroStatLabel> _statLabels;
}
