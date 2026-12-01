using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200074D RID: 1869
[Tutorial("Crew Stats", null, null, false, -1, null)]
public class CrewStatsPanel : MonoBehaviour
{
	// Token: 0x17000766 RID: 1894
	// (get) Token: 0x060036AA RID: 13994 RVA: 0x00133A7C File Offset: 0x00131C7C
	// (set) Token: 0x060036AB RID: 13995 RVA: 0x00133A84 File Offset: 0x00131C84
	public SpiritInstance Spirit
	{
		get
		{
			return this._spirit;
		}
		set
		{
			if (this._spirit != value)
			{
				this._spirit = value;
				this.UpdateState();
			}
		}
	}

	// Token: 0x060036AC RID: 13996 RVA: 0x00133AA0 File Offset: 0x00131CA0
	private void Awake()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			currentRecord.ArmoryRecord.onItemCompleted += this.UpdateState;
		}
	}

	// Token: 0x060036AD RID: 13997 RVA: 0x00133AD0 File Offset: 0x00131CD0
	private void OnDestroy()
	{
		this.skills = null;
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			currentRecord.ArmoryRecord.onItemCompleted -= this.UpdateState;
		}
	}

	// Token: 0x060036AE RID: 13998 RVA: 0x00133B08 File Offset: 0x00131D08
	private void UpdateState()
	{
		if (this._spirit != null)
		{
			this.uniqueContainer.SetActive(this._spirit.Model.unique);
			this.typeIcon.spriteName = this._spirit.Model.GetTypeIcon();
			this.typeIcon.color = this._spirit.Model.GetAlternativeTypeColor();
			this.typeLabel.text = "ID_UI_" + this._spirit.Model.spiritType.ToString();
			this.typeLabel.color = this._spirit.Model.GetAlternativeTypeColor();
			this.backgroundIcon.spriteName = this._spirit.Model.GetBackgroundIcon();
			this.nameLabel.text = this._spirit.Model.displayName;
			this.nameLabel.color = this._spirit.Model.RarityColor;
			this.descriptionLabel.text = this._spirit.Model.description;
			this.backgroundLabel.text = "ID_UI_" + this._spirit.Model.background.ToString();
			this.levelLabel.LiteralText = this._spirit.Level.ToString();
			if (this.maxLevelLabel != null)
			{
				this.maxLevelLabel.LiteralText = "/" + this._spirit.Model.maxLevel.ToString();
			}
			this.rarityStars.SetSpirit(this._spirit);
			if (this.tier != null)
			{
				if (this._spirit.Model.tier > 1)
				{
					this.tier.gameObject.SetActive(true);
					this.tier.SetTier(this._spirit.Model.tier);
				}
				else
				{
					this.tier.gameObject.SetActive(false);
				}
			}
			this.RenderSkills();
			if (this.armoryCheckbox != null)
			{
				bool flag = GlobalUIData.Instance.allowArmoryCondition.EvaluateCondition();
				NGUITools.SetActive(this.armoryCheckbox.gameObject, flag);
				if (flag)
				{
					this.armoryCheckbox.Check(this._spirit.Model.Completed);
				}
			}
		}
	}

	// Token: 0x060036AF RID: 13999 RVA: 0x00133D84 File Offset: 0x00131F84
	private void RenderSkills()
	{
		if (this.skills != null)
		{
			foreach (GameObject obj in this.skills)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		this.skills = new List<GameObject>();
		if (this._spirit != null)
		{
			List<StatModifier> modifiers = this._spirit.GetModifiers();
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Crew/UI_SkillDisplay_Container");
			if (modifiers.Count == 0)
			{
				GameObject item = NGUITools.AddChild(this.skillGrid.gameObject, gameObject);
				this.skills.Add(item);
			}
			else
			{
				bool flag = true;
				foreach (StatModifier stat in modifiers)
				{
					GameObject gameObject2 = NGUITools.AddChild(this.skillGrid.gameObject, gameObject);
					StatDisplayController component = gameObject2.GetComponent<StatDisplayController>();
					component.Stat = stat;
					component.ShowBackground = flag;
					this.skills.Add(gameObject2);
					flag = !flag;
				}
			}
			Assets.Unload(gameObject);
		}
		this.skillGrid.repositionNow = true;
	}

	// Token: 0x04003F47 RID: 16199
	private const string SKILL_PREFAB = "UIPrefabs/Crew/UI_SkillDisplay_Container";

	// Token: 0x04003F48 RID: 16200
	private const string HOLDER_PREFAB = "UIPrefabs/Crew/UI_DisplayHolder";

	// Token: 0x04003F49 RID: 16201
	public GameObject uniqueContainer;

	// Token: 0x04003F4A RID: 16202
	[Tutorial("Crew Background", null, null, true, -1, null)]
	public GameObject backgroundContainer;

	// Token: 0x04003F4B RID: 16203
	[Tutorial("Crew Preference", null, null, true, -1, null)]
	public GameObject preferenceContainer;

	// Token: 0x04003F4C RID: 16204
	public UISprite typeIcon;

	// Token: 0x04003F4D RID: 16205
	public UISprite backgroundIcon;

	// Token: 0x04003F4E RID: 16206
	public UILabel nameLabel;

	// Token: 0x04003F4F RID: 16207
	public UILabel descriptionLabel;

	// Token: 0x04003F50 RID: 16208
	public UILabel levelLabel;

	// Token: 0x04003F51 RID: 16209
	public UILabel maxLevelLabel;

	// Token: 0x04003F52 RID: 16210
	public UILabel typeLabel;

	// Token: 0x04003F53 RID: 16211
	public UILabel backgroundLabel;

	// Token: 0x04003F54 RID: 16212
	public UIGrid skillGrid;

	// Token: 0x04003F55 RID: 16213
	public GameObject backdrop;

	// Token: 0x04003F56 RID: 16214
	public UICheckbox armoryCheckbox;

	// Token: 0x04003F57 RID: 16215
	public UIRarityStars rarityStars;

	// Token: 0x04003F58 RID: 16216
	public UITierDisplay tier;

	// Token: 0x04003F59 RID: 16217
	private List<GameObject> skills;

	// Token: 0x04003F5A RID: 16218
	private SpiritInstance _spirit;
}
