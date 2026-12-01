using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000975 RID: 2421
public class DungeonLootUI : MonoBehaviour
{
	// Token: 0x0600490B RID: 18699 RVA: 0x00178BCC File Offset: 0x00176DCC
	private void Awake()
	{
		GameStateManager instance = GameStateManager.Instance;
		DungeonModel currentDungeon = instance.GetCurrentDungeon();
		string text = string.Empty;
		if (currentDungeon != null && !currentDungeon.isTutorial)
		{
			TaskBase taskBase = null;
			GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
			if (gameState != null)
			{
				taskBase = gameState.GetCurrentTask();
			}
			if (taskBase != null)
			{
				text = taskBase.Briefing;
			}
			else
			{
				SocketDataSet currentSocketData = instance.GetCurrentSocketData();
				if (currentSocketData != null)
				{
					text = currentSocketData.ZoneSet.ToString();
				}
			}
		}
		if (text != string.Empty)
		{
			this.missionInfoLabel.SetLiteralText(text);
		}
		else
		{
			GameObject gameObject = this.missionInfoLabel.parent.gameObject;
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		this.creditsCollectedLabel.LiteralText = global::PlayerManager.LocalPlayerGameObject().GetComponent<MiscInventoryComponent>().TemporaryGold.ToString();
		this.xpCollectedLabel.LiteralText = global::PlayerManager.LocalPlayerGameObject().GetComponent<MiscInventoryComponent>().TemporaryXP.ToString();
		ItemInventoryComponent component = global::PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		List<ItemInstance> tempInventory = component.TempInventory;
		int[] array = new int[10];
		int[] array2 = new int[10];
		int[] array3 = new int[10];
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (tempInventory != null)
		{
			for (int i = 0; i < tempInventory.Count; i++)
			{
				ItemInstance itemInstance = tempInventory[i];
				int rarity = (int)itemInstance.Model.rarity;
				if (itemInstance.isWeapon())
				{
					if (array2[rarity] == 0)
					{
						num2++;
					}
					array2[rarity]++;
				}
				else if (itemInstance.isComponent())
				{
					if (array3[rarity] == 0)
					{
						num3++;
					}
					array3[rarity]++;
				}
				else
				{
					if (array[rarity] == 0)
					{
						num++;
					}
					array[rarity]++;
				}
			}
		}
		this.populateByRarity(ref array, ref this.gearContainers, num, LootItemController.eLootType.Gear);
		this.populateByRarity(ref array3, ref this.componentsContainers, num3, LootItemController.eLootType.Component);
		this.populateByRarity(ref array2, ref this.weaponsContainers, num2, LootItemController.eLootType.Weapons);
		this.gearGrid.Reposition();
		this.weaponsGrid.Reposition();
		this.componentsGrid.Reposition();
	}

	// Token: 0x0600490C RID: 18700 RVA: 0x00178E28 File Offset: 0x00177028
	private void populateByRarity(ref int[] itemsPerRarity, ref LootItemController[] itemContainers, int numRarities, LootItemController.eLootType lootType)
	{
		int i = 0;
		int num = 0;
		while (num < 10 && i < itemContainers.Length)
		{
			if (itemsPerRarity[num] != 0)
			{
				if (numRarities > itemContainers.Length)
				{
					numRarities--;
				}
				else
				{
					itemContainers[i].SetupController((eItemRarity)num, lootType, itemsPerRarity[num]);
					itemContainers[i].gameObject.SetActive(true);
					i++;
				}
			}
			num++;
		}
		while (i < itemContainers.Length)
		{
			itemContainers[i].gameObject.SetActive(false);
			i++;
		}
	}

	// Token: 0x04004E3E RID: 20030
	public UILabel creditsCollectedLabel;

	// Token: 0x04004E3F RID: 20031
	public UILabel xpCollectedLabel;

	// Token: 0x04004E40 RID: 20032
	public LootItemController[] gearContainers;

	// Token: 0x04004E41 RID: 20033
	public UIGrid gearGrid;

	// Token: 0x04004E42 RID: 20034
	public LootItemController[] weaponsContainers;

	// Token: 0x04004E43 RID: 20035
	public UIGrid weaponsGrid;

	// Token: 0x04004E44 RID: 20036
	public LootItemController[] componentsContainers;

	// Token: 0x04004E45 RID: 20037
	public UIGrid componentsGrid;

	// Token: 0x04004E46 RID: 20038
	public UILabel missionInfoLabel;
}
