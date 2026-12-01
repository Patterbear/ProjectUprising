using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A7F RID: 2687
public class SpiritSelectorUI : FusionScreenUI
{
	// Token: 0x140000E2 RID: 226
	// (add) Token: 0x060052A9 RID: 21161 RVA: 0x001A9BD8 File Offset: 0x001A7DD8
	// (remove) Token: 0x060052AA RID: 21162 RVA: 0x001A9BF0 File Offset: 0x001A7DF0
	public static event Action<SpiritInstance> onSpiritChosen;

	// Token: 0x17000D2F RID: 3375
	// (get) Token: 0x060052AB RID: 21163 RVA: 0x001A9C08 File Offset: 0x001A7E08
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060052AC RID: 21164 RVA: 0x001A9C0C File Offset: 0x001A7E0C
	public override IEnumerator OnOpened()
	{
		List<LootListFilter.LootDistribution> starterSpirits = GlobalItemData.Instance.startingSpiritLootList.GetFirstQualifyingLootDistribution();
		int middleSpiritIndex = starterSpirits.Count / 2;
		int currentIndex = 0;
		GameObject middlePanel = null;
		foreach (LootListFilter.LootDistribution distrib in starterSpirits)
		{
			GameObject added = this.carousel.AddPanel(new SpiritCarouselPanelModel
			{
				model = distrib.spirit
			}).gameObject;
			if (currentIndex == middleSpiritIndex)
			{
				middlePanel = added;
			}
			currentIndex++;
		}
		yield return null;
		this.carousel.centerOnChild.CenterOn(middlePanel.transform);
		yield break;
	}

	// Token: 0x060052AD RID: 21165 RVA: 0x001A9C28 File Offset: 0x001A7E28
	public void ChooseSpirit(SpiritModel model)
	{
		SpiritInstance spiritInstance = PlayerManager.LocalPlayerController().SpiritInventory.SetTemporaryStarterSpirit(model);
		if (spiritInstance != null && SpiritSelectorUI.onSpiritChosen != null)
		{
			SpiritSelectorUI.onSpiritChosen(spiritInstance);
		}
	}

	// Token: 0x060052AE RID: 21166 RVA: 0x001A9C64 File Offset: 0x001A7E64
	public static SpiritInstance ChooseSpirit()
	{
		List<LootListFilter.LootDistribution> firstQualifyingLootDistribution = GlobalItemData.Instance.startingSpiritLootList.GetFirstQualifyingLootDistribution();
		int i = 0;
		while (i < firstQualifyingLootDistribution.Count)
		{
			if (firstQualifyingLootDistribution[i].spirit.element == eElement.Chemical)
			{
				SpiritInstance spiritInstance = PlayerManager.LocalPlayerController().SpiritInventory.FixStarterSpirit(firstQualifyingLootDistribution[i].spirit);
				if (spiritInstance != null)
				{
					return spiritInstance;
				}
				spiritInstance = PlayerManager.LocalPlayerController().SpiritInventory.SetTemporaryStarterSpirit(firstQualifyingLootDistribution[i].spirit);
				if (!GameStateManager.Instance.IsInHostileDungeon)
				{
					PlayerManager.LocalPlayerController().SpiritInventory.CommitStarterSpirit(null);
				}
				return spiritInstance;
			}
			else
			{
				Debug.LogWarning("wrong element. (Probably bad on SWAT)");
				i++;
			}
		}
		return null;
	}

	// Token: 0x04005709 RID: 22281
	public UICarousel carousel;
}
