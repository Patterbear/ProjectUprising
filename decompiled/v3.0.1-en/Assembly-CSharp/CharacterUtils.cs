using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000277 RID: 631
public class CharacterUtils
{
	// Token: 0x06001468 RID: 5224 RVA: 0x00095F50 File Offset: 0x00094150
	public static void SetupEquipment(EquipmentSwapSystem swapSystem, ItemSet itemSet, ArmorySetModel vanitySet, System.Action<Equipment, Equipment.eSlot> successCallback = null)
	{
		ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
		{
			EquipmentModel equipmentModel = null;
			if (vanitySet != null)
			{
				ItemModel itemModel = vanitySet.GetMainItemForSlot(slot) as ItemModel;
				if (itemModel != null)
				{
					equipmentModel = itemModel.itemArt;
				}
			}
			if (equipmentModel == null && itemSet != null)
			{
				ItemInstance item = itemSet.GetItem((int)slot);
				if (item != null && item.Model != null)
				{
					equipmentModel = item.Model.itemArt;
				}
			}
			EquipmentSwapSystem.eSwapResult eSwapResult;
			if (equipmentModel == null)
			{
				eSwapResult = swapSystem.SwapEquipment(null, (Equipment.eSlot)slot);
			}
			else
			{
				eSwapResult = swapSystem.SwapEquipment(equipmentModel.GetId(), (Equipment.eSlot)slot);
			}
			if (eSwapResult == EquipmentSwapSystem.eSwapResult.Success && successCallback != null)
			{
				successCallback(swapSystem.GetEquipment((Equipment.eSlot)slot), (Equipment.eSlot)slot);
			}
		});
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x00095F90 File Offset: 0x00094190
	public static bool SetupEquipment(EquipmentSwapSystem swapSystem, FacialExpressionChanger facialExpressionChanger, Hashtable data, CharacterUtils.eHashtableUseCase useCase)
	{
		bool wereUpdatesMade = false;
		if (swapSystem == null)
		{
			return wereUpdatesMade;
		}
		if (data.ContainsKey("skinDyeID"))
		{
			swapSystem.SetSkin(Dot.Integer("skinDyeID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("hairDyeID"))
		{
			swapSystem.SetHairDye(Dot.Integer("hairDyeID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("armorDyeID"))
		{
			swapSystem.SetArmorDye(Dot.Integer("armorDyeID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("hairID"))
		{
			swapSystem.SwapHair(Dot.Integer("hairID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("headID"))
		{
			swapSystem.SwapEquipment(Dot.Integer("headID", data, 0), Equipment.eSlot.Head);
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("tattooID"))
		{
			swapSystem.SetTattoo(Dot.Integer("tattooID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("faceID"))
		{
			swapSystem.SetFace(Dot.Integer("faceID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("tattooColor"))
		{
			swapSystem.SetTattooDye(Dot.Colour("tattooColor", data, Color.clear));
			wereUpdatesMade = true;
		}
		if (!CharacterConstants.CharactersHaveArmorDye && data.ContainsKey("armorDyeID"))
		{
			swapSystem.SetTattooDye(Dot.Integer("armorDyeID", data, 0));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("hideHelm"))
		{
			swapSystem.SetHideHelm(Dot.Bool("hideHelm", data, false));
			wereUpdatesMade = true;
		}
		if (data.ContainsKey("hideBackpack"))
		{
			swapSystem.SetHideBackpack(Dot.Bool("hideBackpack", data, false));
			wereUpdatesMade = true;
		}
		int num = (!Dot.Bool("showVanity", data, false)) ? 0 : Dot.Integer("vanity", data, 0);
		ArmorySetModel vanitySet = (num == 0) ? null : ArmorySetCatalog.Instance.GetModel(num);
		ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
		{
			int num2 = 0;
			if (useCase == CharacterUtils.eHashtableUseCase.Overworld)
			{
				if (!data.ContainsKey(slot.ToString()))
				{
					return;
				}
				num2 = Dot.Integer(slot.ToString(), data, 0);
			}
			else if (useCase == CharacterUtils.eHashtableUseCase.Multiplayer)
			{
				if (vanitySet != null)
				{
					ItemModel itemModel = vanitySet.GetMainItemForSlot(slot) as ItemModel;
					if (itemModel != null)
					{
						num2 = itemModel.itemArt.GetId();
					}
				}
				if (num2 == 0)
				{
					Hashtable hashtable = Dot.Object(slot.ToString(), data, null);
					ItemInstance itemInstance = (hashtable == null) ? null : ItemInstance.FromHashtable(hashtable);
					if (itemInstance != null)
					{
						num2 = itemInstance.Model.itemArt.GetId();
					}
				}
			}
			if (num2 == 0)
			{
				swapSystem.SwapEquipment(null, (Equipment.eSlot)slot);
				wereUpdatesMade = true;
			}
			else
			{
				swapSystem.SwapEquipment(num2, (Equipment.eSlot)slot);
				wereUpdatesMade = true;
			}
		});
		return wereUpdatesMade;
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x000962B4 File Offset: 0x000944B4
	public static void SetupEquipment(EquipmentSwapSystem swapSystem, CharacterRecord record)
	{
		if (swapSystem == null)
		{
			return;
		}
		swapSystem.SetSkin(record.CustomizationRecord.skinDyeID);
		swapSystem.SetHairDye(record.CustomizationRecord.hairDyeID);
		swapSystem.SetArmorDye(record.CustomizationRecord.armorDyeID);
		swapSystem.SwapHair(record.CustomizationRecord.hairID);
		swapSystem.SwapEquipment(record.CustomizationRecord.headID, Equipment.eSlot.Head);
		swapSystem.SetFace(record.CustomizationRecord.faceID);
		swapSystem.SetTattoo(record.CustomizationRecord.tattooID);
		swapSystem.SetTattooDye(record.CustomizationRecord.tattooDye);
		if (!CharacterConstants.CharactersHaveArmorDye)
		{
			swapSystem.SetTattooDye(record.CustomizationRecord.armorDyeID);
		}
		swapSystem.SetHideHelm(record.CustomizationRecord.GetHelmHidden());
		swapSystem.SetHideBackpack(record.CustomizationRecord.GetHideBackpack());
		if (record.ProgressFlagsRecord.IsFirstCreated)
		{
			ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
			{
				EquipmentModel model = EquipmentCatalog.Instance.GetModel(record.GeneralRecord.Class.GetDefaultEquipmentName(slot));
				if (model == null)
				{
					swapSystem.SwapEquipment(null, (Equipment.eSlot)slot);
				}
				else
				{
					swapSystem.SwapEquipment(model.GetId(), (Equipment.eSlot)slot);
				}
			});
		}
		else
		{
			CharacterUtils.SetupEquipment(swapSystem, record.EquipmentRecord.GetCurrentItemSet(), (!record.CustomizationRecord.GetShowVanity()) ? null : record.CustomizationRecord.vanitySet, null);
		}
		if (record.ProgressFlagsRecord.IsFirstCreated)
		{
			RaceModel race = record.GeneralRecord.race;
			for (int i = 0; i < race.defaultEquipment.Count; i++)
			{
				swapSystem.SwapEquipment(race.defaultEquipment[i].GetId(), race.defaultEquipment[i].slot);
			}
		}
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x00096500 File Offset: 0x00094700
	public static void SetupDefaultEquipment(EquipmentSwapSystem swapSystem, eGender gender, eClass characterClass, RaceModel model)
	{
		if (swapSystem == null)
		{
			return;
		}
		swapSystem.SwapEquipment(model.defaultHead.GetId(), Equipment.eSlot.Head);
		swapSystem.SwapHair(model.defaultHair.GetId());
		swapSystem.SetHairDye(model.defaultHairDye);
		swapSystem.SetSkin(model.defaultSkinDye);
		swapSystem.SetTattooDye(model.defaultTattooColor);
		swapSystem.SetTattoo((gender != eGender.Female) ? model.defaultMaleTattoo : model.defaultFemaleTattoo);
		ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
		{
			EquipmentModel model2 = EquipmentCatalog.Instance.GetModel(characterClass.GetDefaultEquipmentName(slot));
			if (model2 != null)
			{
				swapSystem.SwapEquipment(model2.GetId(), (Equipment.eSlot)slot);
			}
		});
		for (int i = 0; i < model.defaultEquipment.Count; i++)
		{
			swapSystem.SwapEquipment(model.defaultEquipment[i].GetId(), model.defaultEquipment[i].slot);
		}
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x00096614 File Offset: 0x00094814
	public static EquipmentModel GetDisplayEquipment(CharacterRecord record, eItemSlot slot)
	{
		EquipmentModel equipmentModel = null;
		ArmorySetModel armorySetModel = (!record.CustomizationRecord.GetShowVanity()) ? null : record.CustomizationRecord.vanitySet;
		if (armorySetModel != null && slot >= eItemSlot.Chest && slot < eItemSlot.CodeEnd && slot != eItemSlot.Weapon)
		{
			ItemModel itemModel = armorySetModel.GetMainItemForSlot(slot) as ItemModel;
			equipmentModel = ((!(itemModel == null)) ? itemModel.itemArt : null);
		}
		if (equipmentModel == null)
		{
			ItemInstance equippedItemBySlot = record.EquipmentRecord.GetEquippedItemBySlot(slot);
			equipmentModel = ((equippedItemBySlot != null) ? equippedItemBySlot.Model.itemArt : null);
		}
		return equipmentModel;
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x000966C0 File Offset: 0x000948C0
	public static Hashtable GetLocalPlayerAttributes(CharacterUtils.eHashtableUseCase useCase)
	{
		Hashtable attributes = new Hashtable();
		CharacterRecord record = CharacterManager.Instance.CurrentCharacter;
		if (record == null || Hub.Instance.LoginManager == null || Hub.Instance.LoginManager.LocalUser == null)
		{
			return attributes;
		}
		attributes["playerName"] = Hub.Instance.LoginManager.LocalUser.Name;
		attributes["name"] = record.GeneralRecord.name;
		attributes["class"] = record.GeneralRecord.Class;
		attributes["gender"] = record.GeneralRecord.gender;
		attributes["race"] = record.GeneralRecord.race.GetName();
		attributes["currentTitleId"] = record.GeneralRecord.currentTitleId;
		attributes["skinDyeID"] = (double)record.CustomizationRecord.skinDyeID;
		attributes["hairDyeID"] = (double)record.CustomizationRecord.hairDyeID;
		attributes["armorDyeID"] = (double)record.CustomizationRecord.armorDyeID;
		attributes["faceID"] = (double)record.CustomizationRecord.faceID;
		attributes["tattooID"] = (double)record.CustomizationRecord.tattooID;
		Serialization.Serialize("tattooColor", record.CustomizationRecord.tattooDye, attributes, true);
		attributes["hairID"] = (double)record.CustomizationRecord.hairID;
		attributes["headID"] = (double)record.CustomizationRecord.headID;
		attributes["hideHelm"] = record.CustomizationRecord.GetHelmHidden();
		attributes["hideBackpack"] = record.CustomizationRecord.GetHideBackpack();
		attributes["level"] = record.GeneralRecord.level;
		if (useCase == CharacterUtils.eHashtableUseCase.Multiplayer)
		{
			attributes["characterId"] = record.Id;
			attributes["seed"] = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			if (record.CustomizationRecord.vanitySet != null)
			{
				attributes["vanity"] = record.CustomizationRecord.vanitySet.GetId();
			}
			attributes["showVanity"] = record.CustomizationRecord.GetShowVanity();
		}
		ItemInventoryComponent.EachItemSlot(delegate(eItemSlot slot)
		{
			if (useCase == CharacterUtils.eHashtableUseCase.Overworld)
			{
				EquipmentModel displayEquipment = CharacterUtils.GetDisplayEquipment(record, slot);
				if (displayEquipment != null)
				{
					attributes[slot.ToString()] = displayEquipment.id;
				}
			}
			else
			{
				ItemInstance equippedItemBySlot = record.EquipmentRecord.GetEquippedItemBySlot(slot);
				if (equippedItemBySlot != null)
				{
					attributes[slot.ToString()] = equippedItemBySlot.ToHashtable();
				}
			}
		});
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			if (useCase == CharacterUtils.eHashtableUseCase.Multiplayer)
			{
				StatsComponent stats = playerController.Stats;
				if (stats != null)
				{
					attributes["MetaPower"] = stats.GetCurrentMetaPower(eDamageType.None, 1);
				}
			}
			else
			{
				Vector3 position = playerController.transform.position;
				attributes["positionX"] = (double)position.x;
				attributes["positionY"] = (double)position.y;
				attributes["positionZ"] = (double)position.z;
				Vector3? vector = playerController.Targeting.MovementTarget;
				GameObject gameObject = (!(null != playerController.Targeting)) ? null : playerController.Targeting.AttackTarget;
				if (gameObject != null)
				{
					BaseStatsComponent component = gameObject.GetComponent<BaseStatsComponent>();
					if (component != null)
					{
						if (component.Team != eTeamId.Interactable)
						{
							vector = new Vector3?(gameObject.transform.position);
						}
						else
						{
							IInteractable interactable = component as IInteractable;
							if (interactable != null && null != interactable.Interactable)
							{
								vector = new Vector3?(interactable.Interactable.GetClosestInteractionPoint(position));
							}
						}
					}
				}
				if (vector != null)
				{
					attributes["destinationX"] = (double)vector.Value.x;
					attributes["destinationY"] = (double)vector.Value.y;
					attributes["destinationZ"] = (double)vector.Value.z;
				}
				attributes["region"] = GameStateManager.Instance.GetGameState<GameStateOverworld>().Region.GetId().ToString();
			}
		}
		return attributes;
	}

	// Token: 0x04001122 RID: 4386
	public const string KeyGender = "gender";

	// Token: 0x04001123 RID: 4387
	public const string KeyRace = "race";

	// Token: 0x04001124 RID: 4388
	public const string KeySkinDyeID = "skinDyeID";

	// Token: 0x04001125 RID: 4389
	public const string KeyHairDyeID = "hairDyeID";

	// Token: 0x04001126 RID: 4390
	public const string KeyArmorDyeID = "armorDyeID";

	// Token: 0x04001127 RID: 4391
	public const string KeyHairID = "hairID";

	// Token: 0x04001128 RID: 4392
	public const string KeyHeadID = "headID";

	// Token: 0x04001129 RID: 4393
	public const string KeyFaceID = "faceID";

	// Token: 0x0400112A RID: 4394
	public const string KeyTattooID = "tattooID";

	// Token: 0x0400112B RID: 4395
	public const string KeyTattooColor = "tattooColor";

	// Token: 0x0400112C RID: 4396
	public const string KeyHideHelm = "hideHelm";

	// Token: 0x0400112D RID: 4397
	public const string KeyHideBackpack = "hideBackpack";

	// Token: 0x0400112E RID: 4398
	public const string KeyVanity = "vanity";

	// Token: 0x0400112F RID: 4399
	public const string KeyShowVanity = "showVanity";

	// Token: 0x04001130 RID: 4400
	public const string KeyMetaPower = "MetaPower";

	// Token: 0x04001131 RID: 4401
	public const string KeyName = "name";

	// Token: 0x04001132 RID: 4402
	public const string KeyPlayerName = "playerName";

	// Token: 0x04001133 RID: 4403
	public const string KeyLevel = "level";

	// Token: 0x04001134 RID: 4404
	public const string KeyCharacterID = "characterId";

	// Token: 0x04001135 RID: 4405
	public const string KeyClass = "class";

	// Token: 0x04001136 RID: 4406
	public const string KeyCurrentTitleID = "currentTitleId";

	// Token: 0x04001137 RID: 4407
	public const string KeySeed = "seed";

	// Token: 0x04001138 RID: 4408
	public const string KeyInitialData = "initialData";

	// Token: 0x04001139 RID: 4409
	public const string KeyPositionX = "positionX";

	// Token: 0x0400113A RID: 4410
	public const string KeyPositionY = "positionY";

	// Token: 0x0400113B RID: 4411
	public const string KeyPositionZ = "positionZ";

	// Token: 0x0400113C RID: 4412
	public const string KeySaveX = "saveX";

	// Token: 0x0400113D RID: 4413
	public const string KeySaveY = "saveY";

	// Token: 0x0400113E RID: 4414
	public const string KeySaveZ = "saveZ";

	// Token: 0x0400113F RID: 4415
	public const string KeySaveRegion = "region";

	// Token: 0x04001140 RID: 4416
	public const string KeyDestinationX = "destinationX";

	// Token: 0x04001141 RID: 4417
	public const string KeyDestinationY = "destinationY";

	// Token: 0x04001142 RID: 4418
	public const string KeyDestinationZ = "destinationZ";

	// Token: 0x04001143 RID: 4419
	public const string KeyContentVersion = "contentVersion";

	// Token: 0x02000278 RID: 632
	public enum eHashtableUseCase
	{
		// Token: 0x04001145 RID: 4421
		Overworld,
		// Token: 0x04001146 RID: 4422
		Multiplayer
	}
}
