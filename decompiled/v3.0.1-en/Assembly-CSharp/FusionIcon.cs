using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009CB RID: 2507
public class FusionIcon : MonoBehaviour, ITooltippable<AbilityModel>, ITooltippable<string>, ITooltippable<SpiritInstance>, ITooltippable<ItemInstance>, ITooltippable
{
	// Token: 0x140000D0 RID: 208
	// (add) Token: 0x06004C3F RID: 19519 RVA: 0x00188D50 File Offset: 0x00186F50
	// (remove) Token: 0x06004C40 RID: 19520 RVA: 0x00188D6C File Offset: 0x00186F6C
	public event System.Action<bool> OnPressEvent;

	// Token: 0x17000C75 RID: 3189
	// (get) Token: 0x06004C41 RID: 19521 RVA: 0x00188D88 File Offset: 0x00186F88
	AbilityModel ITooltippable<AbilityModel>.TooltipData
	{
		get
		{
			return this.Model as AbilityModel;
		}
	}

	// Token: 0x17000C76 RID: 3190
	// (get) Token: 0x06004C42 RID: 19522 RVA: 0x00188D98 File Offset: 0x00186F98
	SpiritInstance ITooltippable<SpiritInstance>.TooltipData
	{
		get
		{
			if (this.Instance != null)
			{
				return this.Instance as SpiritInstance;
			}
			return (!(this.Model is SpiritModel)) ? null : new SpiritInstance(this.Model as SpiritModel);
		}
	}

	// Token: 0x17000C77 RID: 3191
	// (get) Token: 0x06004C43 RID: 19523 RVA: 0x00188DE4 File Offset: 0x00186FE4
	ItemInstance ITooltippable<ItemInstance>.TooltipData
	{
		get
		{
			if (this.Instance != null)
			{
				return this.Instance as ItemInstance;
			}
			return (!(this.Model is ItemModel)) ? null : new ItemInstance(this.Model as ItemModel, 1);
		}
	}

	// Token: 0x17000C78 RID: 3192
	// (get) Token: 0x06004C44 RID: 19524 RVA: 0x00188E30 File Offset: 0x00187030
	string ITooltippable<string>.TooltipData
	{
		get
		{
			return this.tooltipString;
		}
	}

	// Token: 0x17000C79 RID: 3193
	// (get) Token: 0x06004C45 RID: 19525 RVA: 0x00188E38 File Offset: 0x00187038
	// (set) Token: 0x06004C46 RID: 19526 RVA: 0x00188E40 File Offset: 0x00187040
	public GearInstance Instance { get; private set; }

	// Token: 0x17000C7A RID: 3194
	// (get) Token: 0x06004C47 RID: 19527 RVA: 0x00188E4C File Offset: 0x0018704C
	// (set) Token: 0x06004C48 RID: 19528 RVA: 0x00188E88 File Offset: 0x00187088
	public GearModel Model
	{
		get
		{
			if (this._model == null && this.Instance != null)
			{
				return this.Instance.GearModel;
			}
			return this._model;
		}
		private set
		{
			this._model = value;
		}
	}

	// Token: 0x06004C49 RID: 19529 RVA: 0x00188E94 File Offset: 0x00187094
	public static FusionIcon Create(GameObject parent)
	{
		GameObject asset = FusionIcon.LoadPrefab();
		FusionIcon component = NGUITools.AddChild(parent, FusionIcon.LoadPrefab()).GetComponent<FusionIcon>();
		Assets.Unload(asset);
		return component;
	}

	// Token: 0x06004C4A RID: 19530 RVA: 0x00188EC0 File Offset: 0x001870C0
	public void Reset()
	{
		if (null != this.gearTexture)
		{
			if (this._savedGearTextureWidth > 0 && this._savedGearTextureHeight > 0)
			{
				this.gearTexture.width = this._savedGearTextureWidth;
				this.gearTexture.height = this._savedGearTextureHeight;
			}
			else
			{
				this._savedGearTextureWidth = this.gearTexture.width;
				this._savedGearTextureHeight = this.gearTexture.height;
			}
		}
	}

	// Token: 0x06004C4B RID: 19531 RVA: 0x00188F40 File Offset: 0x00187140
	public void SetTint(Color tint)
	{
		if (this.defaultGearSprite != null)
		{
			this.defaultGearSprite.color = tint;
		}
		if (this.gearTexture != null)
		{
			this.gearTexture.color = tint;
		}
	}

	// Token: 0x06004C4C RID: 19532 RVA: 0x00188F88 File Offset: 0x00187188
	public void SetAlpha(float alpha)
	{
		if (this.defaultGearSprite != null)
		{
			UIWidget uiwidget = this.defaultGearSprite;
			float alpha2 = Mathf.Clamp01(alpha);
			this.gearTexture.alpha = alpha2;
			uiwidget.alpha = alpha2;
		}
	}

	// Token: 0x06004C4D RID: 19533 RVA: 0x00188FC8 File Offset: 0x001871C8
	public void SetDepth(int depth)
	{
		if (this.defaultGearSprite != null)
		{
			UIWidget uiwidget = this.defaultGearSprite;
			this.gearTexture.depth = depth;
			uiwidget.depth = depth;
		}
	}

	// Token: 0x06004C4E RID: 19534 RVA: 0x00189000 File Offset: 0x00187200
	public void SetSize(int width, int height)
	{
		Vector3 one = Vector3.one;
		this.gearTexture.width = width;
		one.x = (float)width;
		this.gearTexture.height = height;
		one.y = (float)height;
		if (this.defaultGearSprite != null)
		{
			this.defaultGearSprite.width = width;
			this.defaultGearSprite.height = height;
		}
		(base.GetComponent<Collider>() as BoxCollider).size = one;
	}

	// Token: 0x06004C4F RID: 19535 RVA: 0x0018907C File Offset: 0x0018727C
	public void SetInstance(GearInstance inst, int quantity = 1)
	{
		this.Instance = inst;
		if (inst != null)
		{
			this.SetModel(inst.GearModel, quantity);
		}
	}

	// Token: 0x06004C50 RID: 19536 RVA: 0x00189098 File Offset: 0x00187298
	public void SetInstance(GearInstance inst, eGender gender, int quantity = 1)
	{
		this._useGender = true;
		this._gender = gender;
		this.SetInstance(inst, quantity);
	}

	// Token: 0x06004C51 RID: 19537 RVA: 0x001890B0 File Offset: 0x001872B0
	public void SetModel(GearModel model, int quantity = 1)
	{
		this.Model = model;
		if (model != null)
		{
			if (model is ShardModel)
			{
				this.SetTexture(((ShardModel)model).RewardTexturePath, model.DefaultSpriteName);
				this._showBothIcons = true;
				if (this.defaultGearSprite != null)
				{
					this.defaultGearSprite.spriteName = "Frame_ItemWhite";
					this.defaultGearSprite.enabled = true;
				}
				this.tooltipString = string.Format("{0} {1}", quantity, GlobalStringData.GetLocalizedQuantity(model.DisplayName, quantity));
				this.SetTooltipType(TooltipHandler.eTooltipType.String);
			}
			else if (model is ItemModel)
			{
				string texturePath = (!this._useGender) ? model.TexturePath : (model as ItemModel).GetTexturePathForGender(this._gender);
				this.SetTexture(texturePath, model.DefaultSpriteName);
				this._showBothIcons = true;
				if (this.defaultGearSprite != null)
				{
					this.defaultGearSprite.spriteName = (model as ItemModel).rarity.GetFrameName();
					this.defaultGearSprite.enabled = true;
				}
				this.tooltipString = GlobalStringData.GetLocalizedString(model.DisplayName, true);
				if ((model as ItemModel).itemType == eItemType.Equipment)
				{
					this.SetTooltipType(TooltipHandler.eTooltipType.Equipment);
				}
				else
				{
					this.SetTooltipType(TooltipHandler.eTooltipType.Component);
				}
			}
			else if (model is SpiritModel)
			{
				this.SetTexture(model.TexturePath, model.DefaultSpriteName);
				this.SetTooltipType(TooltipHandler.eTooltipType.Spirit);
			}
			else if (model is AbilityModel)
			{
				this.SetTexture(model.TexturePath, model.DefaultSpriteName);
				this.SetTooltipType(TooltipHandler.eTooltipType.Ability);
			}
			else
			{
				this.SetTexture(model.TexturePath, model.DefaultSpriteName);
			}
		}
		else
		{
			this.SetTexture(string.Empty, string.Empty);
		}
	}

	// Token: 0x06004C52 RID: 19538 RVA: 0x00189288 File Offset: 0x00187488
	public void SetTooltipType(TooltipHandler.eTooltipType type)
	{
		TooltipHandler component = base.gameObject.GetComponent<TooltipHandler>();
		if (component != null)
		{
			component._tooltipType = type;
		}
	}

	// Token: 0x06004C53 RID: 19539 RVA: 0x001892B4 File Offset: 0x001874B4
	public void SetLootList(LootListServerData.DisplayInformation lootList)
	{
		if (lootList != null)
		{
			this.SetTexture(lootList.icon, string.Empty);
			if (lootList.lootListType == LootListModel.eLootListType.Equipment)
			{
				this._showBothIcons = true;
				this.defaultGearSprite.spriteName = lootList.itemRarity.GetFrameName();
				this.defaultGearSprite.enabled = true;
			}
			this.SetTooltipType(TooltipHandler.eTooltipType.String);
			this.tooltipString = GlobalStringData.GetLocalizedString(lootList.displayName, true);
		}
		else
		{
			this.SetTexture(string.Empty, string.Empty);
		}
	}

	// Token: 0x06004C54 RID: 19540 RVA: 0x0018933C File Offset: 0x0018753C
	public void SetRedeemer(RedeemerItem redeemer)
	{
		UIAtlas prizeIconAtlas = redeemer.GetPrizeIconAtlas();
		if (prizeIconAtlas == null)
		{
			this.SetTexture(redeemer.GetPrizeIcon(), string.Empty);
		}
		else
		{
			this.SetSprite(redeemer.GetPrizeIcon(), prizeIconAtlas);
		}
		this.SetTooltipType(TooltipHandler.eTooltipType.String);
		this.tooltipString = redeemer.GetLocalizedPrizeName();
	}

	// Token: 0x06004C55 RID: 19541 RVA: 0x00189394 File Offset: 0x00187594
	public void SetGreyOut(bool isGreyedOut)
	{
		if (this.defaultGearSprite != null)
		{
			this.defaultGearSprite.color = ((!isGreyedOut) ? Color.white : new Color(0.5f, 0.5f, 0.5f));
		}
		this.gearTexture.color = ((!isGreyedOut) ? Color.white : new Color(0.5f, 0.5f, 0.5f));
	}

	// Token: 0x06004C56 RID: 19542 RVA: 0x00189410 File Offset: 0x00187610
	public void SetSprite(string spriteName, UIAtlas atlas = null)
	{
		this.Model = null;
		this.gearTexture.enabled = false;
		this.gearTexture.CleanupTexture();
		if (this.defaultGearSprite != null)
		{
			this.defaultGearSprite.enabled = !string.IsNullOrEmpty(spriteName);
			if (atlas != null)
			{
				this.defaultGearSprite.atlas = atlas;
			}
			this.defaultGearSprite.spriteName = spriteName;
		}
	}

	// Token: 0x06004C57 RID: 19543 RVA: 0x00189484 File Offset: 0x00187684
	public void SetTexture(string texturePath, string fallbackSpriteName)
	{
		if (this.defaultGearSprite != null)
		{
			this.defaultGearSprite.enabled = true;
			this.defaultGearSprite.spriteName = fallbackSpriteName;
		}
		if (this._currentTexturePath != texturePath)
		{
			if (string.IsNullOrEmpty(texturePath))
			{
				this.gearTexture.mainTexture = null;
			}
			else
			{
				EventDelegate.Add(this.gearTexture.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
				EventDelegate.Add(this.gearTexture.onTextureFailedToLoad, new EventDelegate.Callback(this.OnTextureFailedToLoad));
				this.gearTexture.LoadMainTexture(texturePath);
			}
			this._currentTexturePath = texturePath;
		}
		else
		{
			this.gearTexture.enabled = true;
		}
	}

	// Token: 0x06004C58 RID: 19544 RVA: 0x00189548 File Offset: 0x00187748
	public void OnTooltipped(ITooltipController tooltip)
	{
		if (this.Instance is ItemInstance)
		{
			CharacterManager.Instance.CurrentCharacter.EquipmentRecord.MarkItemAsNotNew(this.Instance as ItemInstance);
		}
		else if (this.Instance is SpiritInstance)
		{
			CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsNotNew(this.Instance as SpiritInstance);
		}
	}

	// Token: 0x06004C59 RID: 19545 RVA: 0x001895B8 File Offset: 0x001877B8
	public void OnPress(bool isPress)
	{
		if (this.OnPressEvent != null)
		{
			this.OnPressEvent(isPress);
		}
	}

	// Token: 0x06004C5A RID: 19546 RVA: 0x001895D4 File Offset: 0x001877D4
	private void OnTextureLoaded()
	{
		this.gearTexture.enabled = true;
		EventDelegate.Remove(this.gearTexture.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
		EventDelegate.Remove(this.gearTexture.onTextureFailedToLoad, new EventDelegate.Callback(this.OnTextureFailedToLoad));
		if (this.defaultGearSprite != null && !this._showBothIcons)
		{
			this.defaultGearSprite.enabled = false;
		}
	}

	// Token: 0x06004C5B RID: 19547 RVA: 0x00189650 File Offset: 0x00187850
	private void OnTextureFailedToLoad()
	{
		EventDelegate.Remove(this.gearTexture.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
		EventDelegate.Remove(this.gearTexture.onTextureFailedToLoad, new EventDelegate.Callback(this.OnTextureFailedToLoad));
		this.gearTexture.enabled = false;
	}

	// Token: 0x06004C5C RID: 19548 RVA: 0x001896A4 File Offset: 0x001878A4
	private static GameObject LoadPrefab()
	{
		return Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/FusionIcon_Container");
	}

	// Token: 0x04005103 RID: 20739
	public UISprite defaultGearSprite;

	// Token: 0x04005104 RID: 20740
	public UITextureAsync gearTexture;

	// Token: 0x04005105 RID: 20741
	public bool useAsEvolutionResult;

	// Token: 0x04005106 RID: 20742
	private GearModel _model;

	// Token: 0x04005107 RID: 20743
	private bool _showBothIcons;

	// Token: 0x04005108 RID: 20744
	public string tooltipString;

	// Token: 0x04005109 RID: 20745
	private int _savedGearTextureWidth = -1;

	// Token: 0x0400510A RID: 20746
	private int _savedGearTextureHeight = -1;

	// Token: 0x0400510B RID: 20747
	private string _currentTexturePath;

	// Token: 0x0400510C RID: 20748
	private eGender _gender;

	// Token: 0x0400510D RID: 20749
	private bool _useGender;
}
