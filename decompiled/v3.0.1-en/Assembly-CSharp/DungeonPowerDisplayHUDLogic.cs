using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000977 RID: 2423
public class DungeonPowerDisplayHUDLogic : MonoBehaviour
{
	// Token: 0x06004912 RID: 18706 RVA: 0x00179088 File Offset: 0x00177288
	public void SetUp(DungeonModel dungeon, QuestDifficulty.QuestDifficultyType type)
	{
		this.SetUp(dungeon, (int)((type == QuestDifficulty.QuestDifficultyType.Unknown) ? dungeon.difficulty : ((eDungeonDifficulty)type)));
	}

	// Token: 0x06004913 RID: 18707 RVA: 0x001790A4 File Offset: 0x001772A4
	public void SetUp(DungeonModel dungeon, int difficulty)
	{
		this._currDifficulty = difficulty;
		this._dungeon = dungeon;
		this.gearSetSelector.DataChanged -= this.OnGearSetChanged;
		this.gearSetSelector.DataChanged += this.OnGearSetChanged;
		this.UpdateMetaPower();
	}

	// Token: 0x06004914 RID: 18708 RVA: 0x001790F4 File Offset: 0x001772F4
	private void OnDestroy()
	{
		this.Cleanup();
	}

	// Token: 0x06004915 RID: 18709 RVA: 0x001790FC File Offset: 0x001772FC
	public void Cleanup()
	{
		this.gearSetSelector.DataChanged -= this.OnGearSetChanged;
	}

	// Token: 0x06004916 RID: 18710 RVA: 0x00179118 File Offset: 0x00177318
	private void OnGearSetChanged(SlotGroupController sender)
	{
		this.UpdateMetaPower();
	}

	// Token: 0x06004917 RID: 18711 RVA: 0x00179124 File Offset: 0x00177324
	public bool UpdateMetaPower()
	{
		if (global::PlayerManager.LocalPlayerController() == null)
		{
			return false;
		}
		StatsComponent stats = global::PlayerManager.LocalPlayerController().Stats;
		if (null == stats)
		{
			return false;
		}
		if (this._dungeon == null)
		{
			this.successChanceLabel.text = "ID_?";
			DebugSystem.LogError("DungeonPowerDisplayHUDLogic _dungeon is null");
			return false;
		}
		if (this.dungeonMetaPower == null || this.successChanceContainer == null)
		{
			return false;
		}
		int dungeonLevelForPartyWithTask = this._dungeon.GetDungeonLevelForPartyWithTask(DungeonSetupManager.Instance.Task);
		int num = (int)this._dungeon.GetDungeonMetaPower(dungeonLevelForPartyWithTask, this._currDifficulty);
		this.dungeonMetaPower.LiteralText = num.ToString();
		int num2;
		int num3;
		int num4;
		int num5;
		int num6;
		stats.GetCurrentMetaPowerAll(this._dungeon.element, this._numPlayers, out num2, out num3, out num4, out num5, out num6);
		if (this.characterMetaPower.powerValue != null)
		{
			this.characterMetaPower.powerValue.LiteralText = num2.ToString();
			this.gearMetaPower.powerValue.LiteralText = num3.ToString();
			this.spiritsMetaPower.powerValue.LiteralText = num4.ToString();
			this.bonusMetaPower.powerValue.LiteralText = num5.ToString();
			eElement? eElement = this._dungeon.element.ToElement().WeakTo();
			if (eElement != null)
			{
				this.elementPowerBar.foregroundWidget.color = eElement.Value.GetColor();
			}
			if (this.bonusElement != null)
			{
				this.bonusElement.spriteName = ((eElement == null) ? "Icon_Element_Prism" : eElement.Value.GetSpriteName());
			}
			float num7 = 2f * (float)num;
			this.characterMetaPower.powerSlider.value = Mathf.Clamp01((float)num2 / num7);
			this.gearMetaPower.powerSlider.value = Mathf.Clamp01((float)(num2 + num3) / num7);
			this.spiritsMetaPower.powerSlider.value = Mathf.Clamp01((float)(num2 + num3 + num4) / num7);
			this.bonusMetaPower.powerSlider.value = Mathf.Clamp01((float)(num2 + num3 + num4 + num5) / num7);
		}
		this.totalMetaPower.LiteralText = (num2 + num3 + num4 + num5 + num6).ToString();
		eDungeonCompletionPossibility dungeonCompletionPossibility = this._dungeon.GetDungeonCompletionPossibility(dungeonLevelForPartyWithTask, stats, this._currDifficulty, this._numPlayers);
		string text = string.Empty;
		Color color = this.successChanceLabel.color;
		Color color2 = this.dungeonMPBackground.color;
		switch (dungeonCompletionPossibility)
		{
		case eDungeonCompletionPossibility.Impossible:
			text = "ID_SUCCESSCHANCE_LOCKED";
			color = this.textRed;
			color2 = this.bgRed;
			this.successChanceContainer.SetActive(false);
			this.lockIcon.gameObject.SetActive(true);
			break;
		case eDungeonCompletionPossibility.AveragePossibility:
			text = "ID_SUCCESSCHANCE_AVERAGE";
			color = this.textYellow;
			color2 = this.bgYellow;
			this.successChanceContainer.SetActive(true);
			this.lockIcon.gameObject.SetActive(false);
			break;
		case eDungeonCompletionPossibility.GoodPossibility:
			text = "ID_SUCCESSCHANCE_GOOD";
			color = this.textGreen;
			color2 = this.bgGreen;
			this.successChanceContainer.SetActive(true);
			this.lockIcon.gameObject.SetActive(false);
			break;
		default:
			DebugSystem.LogError("DungeonPowerDisplayHUDLogic.UpdateMetaPower() : unhandled eDungeonCompletionPossibility");
			break;
		}
		this.successChanceLabel.text = text;
		this.successChanceLabel.color = color;
		this.dungeonMPBackground.color = color2;
		foreach (UILabel uilabel in this.successChanceColorLabels)
		{
			uilabel.color = color;
		}
		return eDungeonCompletionPossibility.Impossible != dungeonCompletionPossibility;
	}

	// Token: 0x06004918 RID: 18712 RVA: 0x00179510 File Offset: 0x00177710
	public void SetNumPlayers(int someNumPlayers)
	{
		this._numPlayers = someNumPlayers;
		this.UpdateMetaPower();
	}

	// Token: 0x04004E49 RID: 20041
	public UILabel dungeonMetaPower;

	// Token: 0x04004E4A RID: 20042
	public UILabel totalMetaPower;

	// Token: 0x04004E4B RID: 20043
	public DungeonPowerDisplayHUDLogic.MetaPower characterMetaPower;

	// Token: 0x04004E4C RID: 20044
	public DungeonPowerDisplayHUDLogic.MetaPower gearMetaPower;

	// Token: 0x04004E4D RID: 20045
	public DungeonPowerDisplayHUDLogic.MetaPower spiritsMetaPower;

	// Token: 0x04004E4E RID: 20046
	public DungeonPowerDisplayHUDLogic.MetaPower bonusMetaPower;

	// Token: 0x04004E4F RID: 20047
	public UISprite bonusElement;

	// Token: 0x04004E50 RID: 20048
	public InventoryEquipSlotsController gearSetSelector;

	// Token: 0x04004E51 RID: 20049
	public UISlider elementPowerBar;

	// Token: 0x04004E52 RID: 20050
	public UISprite dungeonMPBackground;

	// Token: 0x04004E53 RID: 20051
	public UILabel successChanceLabel;

	// Token: 0x04004E54 RID: 20052
	public UILabel[] successChanceColorLabels;

	// Token: 0x04004E55 RID: 20053
	public GameObject successChanceContainer;

	// Token: 0x04004E56 RID: 20054
	public UISprite lockIcon;

	// Token: 0x04004E57 RID: 20055
	private DungeonModel _dungeon;

	// Token: 0x04004E58 RID: 20056
	private int _currDifficulty;

	// Token: 0x04004E59 RID: 20057
	private int _numPlayers = 1;

	// Token: 0x04004E5A RID: 20058
	public Color bgRed;

	// Token: 0x04004E5B RID: 20059
	public Color textRed;

	// Token: 0x04004E5C RID: 20060
	public Color bgYellow;

	// Token: 0x04004E5D RID: 20061
	public Color textYellow;

	// Token: 0x04004E5E RID: 20062
	public Color bgGreen;

	// Token: 0x04004E5F RID: 20063
	public Color textGreen;

	// Token: 0x02000978 RID: 2424
	[Serializable]
	public class MetaPower
	{
		// Token: 0x04004E60 RID: 20064
		public UILabel powerValue;

		// Token: 0x04004E61 RID: 20065
		public UISlider powerSlider;
	}
}
