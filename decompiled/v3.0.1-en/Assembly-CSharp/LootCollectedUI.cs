using System;
using UnityEngine;

// Token: 0x02000A0B RID: 2571
public class LootCollectedUI : MonoBehaviour
{
	// Token: 0x06004E5B RID: 20059 RVA: 0x00192C80 File Offset: 0x00190E80
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06004E5C RID: 20060 RVA: 0x00192C9C File Offset: 0x00190E9C
	private void OnDisable()
	{
		if (this._miscInventoryComponent != null)
		{
			this._miscInventoryComponent.onGoldChange -= this.OnGoldGained;
		}
		if (this._itemInventoryComponent != null)
		{
			this._itemInventoryComponent.LootedItemEvent -= this.OnItemLooted;
		}
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06004E5D RID: 20061 RVA: 0x00192D10 File Offset: 0x00190F10
	private void OnLevelStart(LevelStartEvent e)
	{
		if (this.weaponsCollected != null)
		{
			this.weaponsCollected.SetLiteralText("0");
		}
		if (this.gearCollected != null)
		{
			this.gearCollected.SetLiteralText("0");
		}
		if (this.componentsCollected != null)
		{
			this.componentsCollected.SetLiteralText("0");
		}
		if (this.goldCollected != null)
		{
			this.goldCollected.SetLiteralText("0");
		}
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			this._itemInventoryComponent = gameObject.GetComponent<ItemInventoryComponent>();
			this._itemInventoryComponent.LootedItemEvent += this.OnItemLooted;
			this._miscInventoryComponent = gameObject.GetComponent<MiscInventoryComponent>();
			this._initialGold = this._miscInventoryComponent.Gold;
			this._miscInventoryComponent.onGoldChange += this.OnGoldGained;
		}
	}

	// Token: 0x06004E5E RID: 20062 RVA: 0x00192E0C File Offset: 0x0019100C
	private void OnGoldGained(long newGold)
	{
		PlayerController y = PlayerManager.LocalPlayerController();
		if (null != y)
		{
			this.UpdateAndPlayAnims(this.goldCollected, ((int)(newGold - this._initialGold)).ToString(), this.goldIconTweener, this.goldLabelTweener);
		}
	}

	// Token: 0x06004E5F RID: 20063 RVA: 0x00192E54 File Offset: 0x00191054
	private void OnItemLooted(ItemInstance item)
	{
		if (item.isWeapon())
		{
			this.UpdateAndPlayAnims(this.weaponsCollected, this._itemInventoryComponent.numWeapons.ToString(), this.weaponsIconTweener, this.weaponsLabelTweener);
		}
		else if (item.isComponent())
		{
			this.UpdateAndPlayAnims(this.componentsCollected, this._itemInventoryComponent.numComponents.ToString(), this.componentsIconTweener, this.componentsLabelTweener);
		}
		else
		{
			this.UpdateAndPlayAnims(this.gearCollected, this._itemInventoryComponent.numGear.ToString(), this.gearIconTweener, this.gearLabelTweener);
		}
	}

	// Token: 0x06004E60 RID: 20064 RVA: 0x00192EFC File Offset: 0x001910FC
	private void UpdateAndPlayAnims(UILabel amountLabel, string literalText, UITweener iconTweener, UITweener labelTweener)
	{
		if (amountLabel != null)
		{
			amountLabel.SetLiteralText(literalText);
		}
		if (iconTweener != null)
		{
			iconTweener.tweenFactor = 0f;
			iconTweener.PlayForward();
		}
		if (labelTweener != null)
		{
			labelTweener.tweenFactor = 0f;
			labelTweener.PlayForward();
		}
	}

	// Token: 0x06004E61 RID: 20065 RVA: 0x00192F5C File Offset: 0x0019115C
	private void OnPress()
	{
		if (this.dungeonLootInstance == null)
		{
			this.dungeonLootInstance = UIHierarchyHelper.Instance.LoadAndPlace(this.dungeonLootPrefab.PathWithoutExtension, UIHierarchyHelper.eUIType.HUD_Static, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		}
	}

	// Token: 0x06004E62 RID: 20066 RVA: 0x00192FA0 File Offset: 0x001911A0
	private void OnRelease()
	{
		if (this.dungeonLootInstance != null)
		{
			UnityEngine.Object.Destroy(this.dungeonLootInstance);
			this.dungeonLootInstance = null;
		}
	}

	// Token: 0x06004E63 RID: 20067 RVA: 0x00192FC8 File Offset: 0x001911C8
	public void OnDragOut()
	{
		this.OnRelease();
	}

	// Token: 0x040052A1 RID: 21153
	public UILabel goldCollected;

	// Token: 0x040052A2 RID: 21154
	public UILabel weaponsCollected;

	// Token: 0x040052A3 RID: 21155
	public UILabel gearCollected;

	// Token: 0x040052A4 RID: 21156
	public UILabel componentsCollected;

	// Token: 0x040052A5 RID: 21157
	public TweenScale goldIconTweener;

	// Token: 0x040052A6 RID: 21158
	public TweenScale weaponsIconTweener;

	// Token: 0x040052A7 RID: 21159
	public TweenScale gearIconTweener;

	// Token: 0x040052A8 RID: 21160
	public TweenScale componentsIconTweener;

	// Token: 0x040052A9 RID: 21161
	public TweenScale goldLabelTweener;

	// Token: 0x040052AA RID: 21162
	public TweenScale weaponsLabelTweener;

	// Token: 0x040052AB RID: 21163
	public TweenScale gearLabelTweener;

	// Token: 0x040052AC RID: 21164
	public TweenScale componentsLabelTweener;

	// Token: 0x040052AD RID: 21165
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference dungeonLootPrefab;

	// Token: 0x040052AE RID: 21166
	private long _initialGold;

	// Token: 0x040052AF RID: 21167
	private ItemInventoryComponent _itemInventoryComponent;

	// Token: 0x040052B0 RID: 21168
	private MiscInventoryComponent _miscInventoryComponent;

	// Token: 0x040052B1 RID: 21169
	private GameObject dungeonLootInstance;
}
