using System;
using EB;
using UnityEngine;

// Token: 0x02000B08 RID: 2824
public class BaseItemIcon : MonoBehaviour, ITooltippable<AbilityModel>, ITooltippable<string>, ITooltippable<SpiritInstance>, ITooltippable<ItemInstance>, ITooltippable
{
	// Token: 0x140000F7 RID: 247
	// (add) Token: 0x06005688 RID: 22152 RVA: 0x001BDFB8 File Offset: 0x001BC1B8
	// (remove) Token: 0x06005689 RID: 22153 RVA: 0x001BDFD4 File Offset: 0x001BC1D4
	public event System.Action<BaseItemIcon> onClick;

	// Token: 0x17000DBC RID: 3516
	// (get) Token: 0x0600568A RID: 22154 RVA: 0x001BDFF0 File Offset: 0x001BC1F0
	ItemInstance ITooltippable<ItemInstance>.TooltipData
	{
		get
		{
			return this._item;
		}
	}

	// Token: 0x17000DBD RID: 3517
	// (get) Token: 0x0600568B RID: 22155 RVA: 0x001BDFF8 File Offset: 0x001BC1F8
	SpiritInstance ITooltippable<SpiritInstance>.TooltipData
	{
		get
		{
			return this._spirit;
		}
	}

	// Token: 0x17000DBE RID: 3518
	// (get) Token: 0x0600568C RID: 22156 RVA: 0x001BE000 File Offset: 0x001BC200
	AbilityModel ITooltippable<AbilityModel>.TooltipData
	{
		get
		{
			return this._ability.Model;
		}
	}

	// Token: 0x17000DBF RID: 3519
	// (get) Token: 0x0600568D RID: 22157 RVA: 0x001BE010 File Offset: 0x001BC210
	string ITooltippable<string>.TooltipData
	{
		get
		{
			return this._tooltip;
		}
	}

	// Token: 0x17000DC0 RID: 3520
	// (get) Token: 0x0600568E RID: 22158 RVA: 0x001BE018 File Offset: 0x001BC218
	// (set) Token: 0x0600568F RID: 22159 RVA: 0x001BE048 File Offset: 0x001BC248
	public GearInstance Instance
	{
		get
		{
			ItemInstance result;
			if ((result = this._item) == null)
			{
				result = (this._spirit ?? this._ability);
			}
			return result;
		}
		private set
		{
			this._item = (value as ItemInstance);
			this._spirit = (value as SpiritInstance);
			this._ability = (value as AbilityInstance);
		}
	}

	// Token: 0x06005690 RID: 22160 RVA: 0x001BE07C File Offset: 0x001BC27C
	public static BaseItemIcon Create(GameObject parent)
	{
		return BaseItemIcon.Create(parent, 1)[0];
	}

	// Token: 0x06005691 RID: 22161 RVA: 0x001BE088 File Offset: 0x001BC288
	public static BaseItemIcon[] Create(GameObject parent, int amount)
	{
		BaseItemIcon[] array = new BaseItemIcon[amount];
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_BaseInventoryItem");
		for (int i = 0; i < amount; i++)
		{
			array[i] = NGUITools.AddChild(parent, gameObject).GetComponent<BaseItemIcon>();
		}
		Assets.Unload(gameObject);
		return array;
	}

	// Token: 0x06005692 RID: 22162 RVA: 0x001BE0D0 File Offset: 0x001BC2D0
	private void Awake()
	{
		this._originalTextureDepth = this.itemIcon.gearTexture.depth;
	}

	// Token: 0x06005693 RID: 22163 RVA: 0x001BE0E8 File Offset: 0x001BC2E8
	private void OnPress(bool press)
	{
		if (press)
		{
			this._isTooltip = false;
		}
		else if (!this._isTooltip && this.onClick != null)
		{
			this.onClick(this);
		}
	}

	// Token: 0x06005694 RID: 22164 RVA: 0x001BE12C File Offset: 0x001BC32C
	public void ChangeMaxLabelToCheckmark(bool owned)
	{
		if (this.checkmarkContainer == null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_Checkmark_Container");
			this.checkmarkContainer = NGUITools.AddChild(base.gameObject, gameObject);
			this.checkmarkIcon = this.checkmarkContainer.transform.FindChild("BG/Sprite").gameObject;
			GearInstance gearInstance = this._item ?? this._spirit;
			NGUITools.SetActive(this.maxLabel, false);
			NGUITools.SetActive(this.levelLabel.gameObject, gearInstance != null && !GearUtils.IsMaxLevel(gearInstance));
			NGUITools.SetActive(this.checkmarkContainer, gearInstance != null && owned);
			NGUITools.SetActive(this.checkmarkIcon, gearInstance != null && GearUtils.IsMaxLevel(gearInstance));
			Assets.Unload(gameObject);
		}
	}

	// Token: 0x06005695 RID: 22165 RVA: 0x001BE200 File Offset: 0x001BC400
	public void SetGearInstance(GearInstance gear, bool showRarityStar = true, bool owned = true, bool showMaxLabel = true)
	{
		if (gear is ItemInstance)
		{
			this.SetItemInstance(gear as ItemInstance, showRarityStar, owned, showMaxLabel);
		}
		else if (gear is SpiritInstance)
		{
			this.SetSpiritInstance(gear as SpiritInstance, owned, showMaxLabel);
		}
		else if (gear is AbilityInstance)
		{
			this.SetAbilityInstance(gear as AbilityInstance);
		}
	}

	// Token: 0x06005696 RID: 22166 RVA: 0x001BE264 File Offset: 0x001BC464
	public void SetSlot(GearModel model, bool useRarity, bool useElement = true)
	{
		if (model is ItemModel)
		{
			this.SetItemSlot((model as ItemModel).slot, (!useRarity) ? eItemRarity.Invalid : (model as ItemModel).rarity, (model as ItemModel).elementType);
		}
		else if (model is SpiritModel)
		{
			this.SetSpiritSlot((eItemRarity)((model as SpiritModel).rarity - 1));
		}
		else if (model is AbilityModel)
		{
			this.SetAbilitySlot((model as AbilityModel).slotNumber);
		}
	}

	// Token: 0x06005697 RID: 22167 RVA: 0x001BE2F4 File Offset: 0x001BC4F4
	public void SetItemInstance(ItemInstance item, bool showRarityStar = true, bool owned = true, bool showMaxLabel = true)
	{
		this.SetItem(item, item.Model.slot, item.Rarity, item.Model.elementType, owned, showMaxLabel, showRarityStar);
	}

	// Token: 0x06005698 RID: 22168 RVA: 0x001BE328 File Offset: 0x001BC528
	public void SetItemSlot(eItemSlot slot, eItemRarity rarity = eItemRarity.Invalid, eElement element = eElement.None)
	{
		this.SetItem(null, slot, rarity, element, true, false, false);
	}

	// Token: 0x06005699 RID: 22169 RVA: 0x001BE344 File Offset: 0x001BC544
	public void SetSpiritInstance(SpiritInstance spirit, bool owned = true, bool showMaxLabel = true)
	{
		this.SetSpirit(spirit, spirit.Model.Rarity, owned, showMaxLabel);
	}

	// Token: 0x0600569A RID: 22170 RVA: 0x001BE368 File Offset: 0x001BC568
	public void SetSpiritSlot(eItemRarity rarity)
	{
		this.SetSpirit(null, rarity, true, false);
	}

	// Token: 0x0600569B RID: 22171 RVA: 0x001BE374 File Offset: 0x001BC574
	public void SetAbilityInstance(AbilityInstance instance)
	{
		this.SetAbility(instance, instance.Model.slotNumber);
	}

	// Token: 0x0600569C RID: 22172 RVA: 0x001BE388 File Offset: 0x001BC588
	public void SetAbilitySlot(eSlotNumber slotNumber)
	{
		this.SetAbility(null, slotNumber);
	}

	// Token: 0x0600569D RID: 22173 RVA: 0x001BE394 File Offset: 0x001BC594
	public void SetTooltipString(string tooltip)
	{
		this._tooltip = tooltip;
		base.GetComponent<TooltipHandler>()._tooltipType = TooltipHandler.eTooltipType.String;
	}

	// Token: 0x0600569E RID: 22174 RVA: 0x001BE3AC File Offset: 0x001BC5AC
	public void OnTooltipped(ITooltipController tooltip)
	{
		this._isTooltip = true;
	}

	// Token: 0x0600569F RID: 22175 RVA: 0x001BE3B8 File Offset: 0x001BC5B8
	private void SetSpirit(SpiritInstance spirit, eItemRarity rarity, bool owned, bool showMaxLabel)
	{
		this.Instance = spirit;
		this.GenericSetup((spirit != null) ? spirit.Level : 0, (spirit != null) ? spirit.Model.tier : 1, owned, rarity, BaseItemIcon.eFrameType.Default, showMaxLabel, true, false);
		if (this._spirit == null)
		{
			this.itemIcon.SetSprite("SWK_Icon_Crew", null);
		}
		else
		{
			this.itemIcon.defaultGearSprite.spriteName = string.Empty;
		}
		InventoryItemController.SetElementUI(this.elementTypeContainer, eElement.None, this.elementTypeImage);
		this.itemIcon.gearTexture.depth = this._originalTextureDepth;
	}

	// Token: 0x060056A0 RID: 22176 RVA: 0x001BE460 File Offset: 0x001BC660
	private void SetItem(ItemInstance item, eItemSlot slot, eItemRarity rarity, eElement element, bool owned, bool showMaxLabel, bool showRarityStar)
	{
		this.Instance = item;
		this.GenericSetup((item != null) ? item.PowerUpLevel : 0, (item != null) ? item.Model.tier : 1, owned, rarity, (item == null || !item.isComponent()) ? BaseItemIcon.eFrameType.Default : BaseItemIcon.eFrameType.Component, showMaxLabel, showRarityStar, item != null && item.Model.isSpecialTier);
		if (this._item == null)
		{
			this.itemIcon.SetTexture(slot.GetTexturePath(), string.Empty);
			this.itemIcon.gearTexture.depth = (int)(this._originalTextureDepth + slot + 1);
		}
		else
		{
			this.itemIcon.gearTexture.depth = this._originalTextureDepth;
		}
		InventoryItemController.SetElementUI(this.elementTypeContainer, element, this.elementTypeImage);
		this.itemIcon.defaultGearSprite.spriteName = string.Empty;
		base.GetComponent<TooltipHandler>()._tooltipType = TooltipHandler.eTooltipType.Equipment;
	}

	// Token: 0x060056A1 RID: 22177 RVA: 0x001BE564 File Offset: 0x001BC764
	private void SetAbility(AbilityInstance ability, eSlotNumber slot)
	{
		this.Instance = ability;
		this.GenericSetup(0, 1, ability != null, eItemRarity.Invalid, (slot != eSlotNumber.Passive && slot != eSlotNumber.Passive2) ? BaseItemIcon.eFrameType.Ability : BaseItemIcon.eFrameType.Passive, false, false, false);
		if (this._ability == null)
		{
			this.itemIcon.SetSprite("SWK_Icon_Abilities", null);
		}
		else
		{
			this.itemIcon.defaultGearSprite.spriteName = string.Empty;
		}
		InventoryItemController.SetElementUI(this.elementTypeContainer, eElement.None, this.elementTypeImage);
		base.GetComponent<TooltipHandler>()._tooltipType = TooltipHandler.eTooltipType.Ability;
	}

	// Token: 0x060056A2 RID: 22178 RVA: 0x001BE5F4 File Offset: 0x001BC7F4
	private void GenericSetup(int level, int tier, bool owned, eItemRarity rarity, BaseItemIcon.eFrameType frameType, bool showMaxLabel, bool showRarityStar, bool isSpecialTier = false)
	{
		GearInstance instance = this.Instance;
		bool flag = frameType == BaseItemIcon.eFrameType.Component;
		if (instance == null)
		{
			this.itemIcon.SetTint(GlobalUIData.Instance.genericDarkBlue);
			this.rarityLabel.LiteralText = string.Empty;
			this.levelLabel.LiteralText = string.Empty;
		}
		else
		{
			this.itemIcon.SetModel(instance.GearModel, 1);
			this.itemIcon.SetTint(Color.white);
			BaseItemIcon.SetupRarityFrame(this.rarityFrame, rarity, frameType);
			this.levelLabel.LiteralText = ((!owned || level <= 0) ? string.Empty : level.ToString());
		}
		BaseItemIcon.SetupStarSprite(this.rarityStar, (!showRarityStar) ? eItemRarity.Invalid : rarity);
		BaseItemIcon.SetupBackgroundFrames(this.backgroundFrame, this.backgroundSlot, tier, frameType, isSpecialTier);
		this.rarityLabel.LiteralText = ((!showRarityStar) ? string.Empty : ((int)(rarity + 1)).ToString());
		this.rarityStar.UpdateAnchors();
		bool state = showMaxLabel && this.checkmarkContainer == null && instance != null && instance.IsMaxLevel;
		if (flag)
		{
			state = false;
		}
		NGUITools.SetActive(this.maxLabel, state);
		UISprite component = this.maxLabel.GetComponent<UISprite>();
		if (this.maxLabel.activeInHierarchy && component != null)
		{
			component.color = GlobalUIData.Instance.GetMaxLabelColor(instance);
		}
		NGUITools.SetActive(this.rarityFrame.gameObject, instance != null);
		NGUITools.SetActive(this.levelLabel.gameObject, level > 0 && instance != null && !flag && !instance.IsMaxLevel);
		if (this.checkmarkContainer != null)
		{
			NGUITools.SetActive(this.checkmarkContainer, instance != null && owned && !frameType.IsAbility());
			NGUITools.SetActive(this.checkmarkIcon, instance != null && GearUtils.IsMaxLevel(instance) && !frameType.IsAbility());
		}
		if (this.opaqueOverlay != null)
		{
			NGUITools.SetActive(this.opaqueOverlay, instance != null && !owned && !frameType.IsAbility());
		}
		if (!owned && frameType.IsAbility() && instance != null)
		{
			this.itemIcon.SetTint(Color.grey);
		}
	}

	// Token: 0x060056A3 RID: 22179 RVA: 0x001BE884 File Offset: 0x001BCA84
	public static void SetupStarSprite(UISprite star, eItemRarity rarity)
	{
		if (rarity >= eItemRarity.Common)
		{
			star.color = rarity.GetColor();
			star.spriteName = rarity.GetFullStarSpriteName();
		}
		NGUITools.SetActive(star.gameObject, rarity >= eItemRarity.Common);
	}

	// Token: 0x060056A4 RID: 22180 RVA: 0x001BE8C4 File Offset: 0x001BCAC4
	public static void SetupRarityFrame(UISprite rarityFrame, eItemRarity rarity, BaseItemIcon.eFrameType frameType = BaseItemIcon.eFrameType.Default)
	{
		if (rarity != eItemRarity.Invalid)
		{
			rarityFrame.color = rarity.GetColor();
			rarityFrame.spriteName = frameType.GetRarityFrameSpriteName(rarity);
		}
		else
		{
			rarityFrame.color = new Color(0f, 0f, 0f, 0f);
		}
	}

	// Token: 0x060056A5 RID: 22181 RVA: 0x001BE918 File Offset: 0x001BCB18
	public static void SetupBackgroundFrames(UISprite backgroundFrame, UISprite backgroundSlot, int tier, BaseItemIcon.eFrameType frameType = BaseItemIcon.eFrameType.Default, bool isSpecialTier = false)
	{
		backgroundSlot.spriteName = frameType.GetBackgroundSlotSpriteName();
		backgroundFrame.spriteName = frameType.GetBackgroundFrameSpriteName();
		backgroundFrame.color = ((!frameType.IsAbility()) ? ((!isSpecialTier) ? GlobalUIData.Instance.GetTierColor(tier) : GlobalUIData.Instance.specialTierColor) : Color.white);
	}

	// Token: 0x04005B3E RID: 23358
	public FusionIcon itemIcon;

	// Token: 0x04005B3F RID: 23359
	public UISprite rarityFrame;

	// Token: 0x04005B40 RID: 23360
	public UILabel levelLabel;

	// Token: 0x04005B41 RID: 23361
	public UILabel rarityLabel;

	// Token: 0x04005B42 RID: 23362
	public UISprite rarityStar;

	// Token: 0x04005B43 RID: 23363
	public UISprite backgroundFrame;

	// Token: 0x04005B44 RID: 23364
	public UISprite backgroundSlot;

	// Token: 0x04005B45 RID: 23365
	public GameObject maxLabel;

	// Token: 0x04005B46 RID: 23366
	public GameObject opaqueOverlay;

	// Token: 0x04005B47 RID: 23367
	[Tooltip("The root game object for the element container")]
	public GameObject elementTypeContainer;

	// Token: 0x04005B48 RID: 23368
	[Tooltip("The element icon image uiSprite")]
	public UISprite elementTypeImage;

	// Token: 0x04005B49 RID: 23369
	[Tooltip("The element hiLight game object")]
	public UIInsert elementHiLight;

	// Token: 0x04005B4A RID: 23370
	private ItemInstance _item;

	// Token: 0x04005B4B RID: 23371
	private SpiritInstance _spirit;

	// Token: 0x04005B4C RID: 23372
	private AbilityInstance _ability;

	// Token: 0x04005B4D RID: 23373
	private string _tooltip = string.Empty;

	// Token: 0x04005B4E RID: 23374
	private bool _isTooltip;

	// Token: 0x04005B4F RID: 23375
	private GameObject checkmarkContainer;

	// Token: 0x04005B50 RID: 23376
	private GameObject checkmarkIcon;

	// Token: 0x04005B51 RID: 23377
	private int _originalTextureDepth;

	// Token: 0x02000B09 RID: 2825
	public enum eFrameType
	{
		// Token: 0x04005B54 RID: 23380
		Default,
		// Token: 0x04005B55 RID: 23381
		Component,
		// Token: 0x04005B56 RID: 23382
		Ability,
		// Token: 0x04005B57 RID: 23383
		Passive
	}
}
