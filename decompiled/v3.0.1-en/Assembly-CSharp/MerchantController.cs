using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004D6 RID: 1238
public class MerchantController
{
	// Token: 0x06002875 RID: 10357 RVA: 0x000EFD58 File Offset: 0x000EDF58
	public void Initialize(MerchantManager pManager)
	{
		EventManager.instance.AddListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent), 5);
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x000EFD74 File Offset: 0x000EDF74
	public void Destroy()
	{
		EventManager.instance.RemoveListener<OnInteractEvent>(new EventManager.EventDelegate<OnInteractEvent>(this.OnInteractEvent));
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x000EFD8C File Offset: 0x000EDF8C
	public void ShowMerchantModal(CharacterModel character)
	{
		if (!character.isMerchant)
		{
			return;
		}
		if (!GlobalUIData.Instance.canAccessTrainersCondition.EvaluateCondition())
		{
			return;
		}
		GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Merchant/UI_Merchant_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		gameObject.GetComponent<UIMerchantController>().Setup(character);
	}

	// Token: 0x06002878 RID: 10360 RVA: 0x000EFDE0 File Offset: 0x000EDFE0
	public Dictionary<CharacterModel, GameObject> CurrentActiveMerchants()
	{
		Dictionary<CharacterModel, GameObject> dictionary = new Dictionary<CharacterModel, GameObject>();
		if (!GlobalUIData.Instance.canAccessTrainersCondition.EvaluateCondition())
		{
			return dictionary;
		}
		foreach (KeyValuePair<string, List<CharacterComponent>> keyValuePair in CharacterComponentManager.sCharacterComponents)
		{
			List<CharacterComponent> value = keyValuePair.Value;
			if (value != null && value.Count > 0 && null != value[0].Model && value[0].Model.isMerchant)
			{
				dictionary.Add(value[0].Model, value[0].gameObject);
			}
		}
		return dictionary;
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x000EFEC0 File Offset: 0x000EE0C0
	private void OnInteractEvent(OnInteractEvent evt)
	{
		if (!global::PlayerManager.IsLocalPlayer(evt.player) || evt.interactable == null)
		{
			return;
		}
		CharacterComponent component = evt.interactable.GetComponent<CharacterComponent>();
		if (component != null && component.Model != null)
		{
			this.ShowMerchantModal(component.Model);
		}
	}

	// Token: 0x04003279 RID: 12921
	private List<CharacterModel> allMerchants;
}
