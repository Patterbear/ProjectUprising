using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200070C RID: 1804
public class GachaEquipmentUtility
{
	// Token: 0x06003572 RID: 13682 RVA: 0x0012CE2C File Offset: 0x0012B02C
	public static GameObject GetDummy(EquipmentModel equipment, eGender gender)
	{
		return GachaEquipmentUtility.GetDummy(new List<EquipmentModel>
		{
			equipment
		}, gender);
	}

	// Token: 0x06003573 RID: 13683 RVA: 0x0012CE50 File Offset: 0x0012B050
	public static GameObject GetDummy(List<EquipmentModel> equipments, eGender gender)
	{
		GameObject gameObject;
		if (gender == eGender.Male)
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>("Bundles/Player/Player_M_Dummy"));
		}
		else
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>("Bundles/Player/Player_F_Dummy"));
		}
		if (gameObject == null)
		{
			UnityEngine.Debug.LogWarning("Attempting to instantiate a dummy, but the dummy bundle doesn't exist! (Did the prefabs get moved?)");
			return null;
		}
		EquipmentSwapSystem component = gameObject.GetComponent<EquipmentSwapSystem>();
		component.shouldShowHiddenEquipment = (equipments.Count == 1);
		List<string> list = new List<string>
		{
			"Hair",
			"Chest",
			"Torso",
			"Pauldrons",
			"Gloves",
			"Backpack",
			"Lowerbody",
			"Helm",
			"Head"
		};
		for (int i = 0; i < equipments.Count; i++)
		{
			EquipmentModel equipmentModel = equipments[i];
			Equipment.eSlot slot = equipmentModel.slot;
			string text = (gender != eGender.Female) ? equipmentModel.MalePrefab.name : equipmentModel.FemalePrefab.name;
			component.SwapEquipment(Equipment.CreateEquipment(gameObject.transform, equipmentModel, gender), slot);
			GameObject gameObject2 = null;
			Transform transform = gameObject.transform;
			Transform transform2 = (equipments.Count <= 1) ? null : transform;
			if (slot == Equipment.eSlot.Helm)
			{
				transform2 = (transform2 ?? transform.FindChild("HeadLocator"));
				list.RemoveRange(new string[]
				{
					"Helm",
					"Head"
				});
				list.Add(component.GetBaseEqupiment(Equipment.eSlot.Helm)[0].name);
				gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text);
			}
			else if (slot == Equipment.eSlot.Leg)
			{
				transform2 = (transform2 ?? transform.FindChild("LegsLocator"));
				list.Remove("Lowerbody");
				list.Add(component.GetBaseEqupiment(Equipment.eSlot.Leg)[0].name);
				gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text);
			}
			else if (slot == Equipment.eSlot.Glove)
			{
				transform2 = (transform2 ?? transform.FindChild("GlovesLocator"));
				list.RemoveRange(new string[]
				{
					"Chest",
					"Torso",
					"Pauldrons",
					"Gloves",
					"Head"
				});
				list.Add(component.GetBaseEqupiment(Equipment.eSlot.Glove)[0].name);
				gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text);
				if (equipments.Count == 1)
				{
					gameObject.GetComponent<Animator>().enabled = true;
				}
			}
			else if (slot == Equipment.eSlot.Chest)
			{
				transform2 = (transform2 ?? transform.FindChild("TorsoLocator"));
				list.RemoveRange(new string[]
				{
					"Chest",
					"Torso",
					"Pauldrons",
					"Gloves",
					"Head"
				});
				list.Add(component.GetBaseEqupiment(Equipment.eSlot.Chest)[0].name);
				gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text);
				if (gameObject2 == null)
				{
					gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text.Replace("Torso", "Chest"));
				}
			}
			else if (slot == Equipment.eSlot.Backpack)
			{
				transform2 = (transform2 ?? transform.FindChild("TorsoLocator"));
				list.RemoveRange(new string[]
				{
					"Chest",
					"Torso",
					"Pauldrons",
					"Gloves",
					"Head"
				});
				list.Add(component.GetBaseEqupiment(Equipment.eSlot.Backpack)[0].name);
				gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text);
			}
			GachaEquipmentUtility.HidePartsBySubString(gameObject, list);
			gameObject.transform.localScale = transform2.localScale;
			gameObject.transform.localPosition = transform2.localPosition;
			if (gameObject2 == null)
			{
				gameObject2 = GachaEquipmentUtility.GetPartByName(gameObject, text + "_Mesh");
			}
			Material material;
			if (Application.isPlaying)
			{
				material = gameObject2.GetComponent<SkinnedMeshRenderer>().material;
			}
			else
			{
				material = gameObject2.GetComponent<Renderer>().sharedMaterial;
			}
			bool flag = material.shader.name.Contains("Hologram");
			if (flag)
			{
				material.shader = Shader.Find("Hidden/Gacha/2 Dye Hologram");
			}
			else
			{
				material.shader = Shader.Find("Hidden/Gacha/2 Dye");
			}
		}
		GachaEquipmentUtility.ApplySpectrumHighlightToParts(gameObject);
		return gameObject;
	}

	// Token: 0x06003574 RID: 13684 RVA: 0x0012D2C4 File Offset: 0x0012B4C4
	private static void ApplySpectrumHighlightToParts(GameObject dummy)
	{
		for (int i = 0; i < dummy.transform.childCount; i++)
		{
			GameObject gameObject = dummy.transform.GetChild(i).gameObject;
			Renderer r = gameObject.GetComponent<Renderer>();
			if (r)
			{
				r.enabled = false;
				Coroutines.NextFrame(delegate
				{
					if (r != null)
					{
						r.enabled = true;
					}
				});
			}
		}
	}

	// Token: 0x06003575 RID: 13685 RVA: 0x0012D340 File Offset: 0x0012B540
	public static void SetUpCameraForDummy(Camera dummyCamera)
	{
	}

	// Token: 0x06003576 RID: 13686 RVA: 0x0012D344 File Offset: 0x0012B544
	private static GameObject GetPartByName(GameObject dummy, string name)
	{
		for (int i = 0; i < dummy.transform.childCount; i++)
		{
			GameObject gameObject = dummy.transform.GetChild(i).gameObject;
			if (gameObject.name.Contains(name))
			{
				return gameObject;
			}
		}
		return null;
	}

	// Token: 0x06003577 RID: 13687 RVA: 0x0012D394 File Offset: 0x0012B594
	private static void HidePartsBySubString(GameObject dummy, List<string> hideAnyThatContainsThese)
	{
		int childCount = dummy.transform.childCount;
		for (int i = 0; i < childCount - 1; i++)
		{
			GameObject gameObject = dummy.transform.GetChild(i).gameObject;
			for (int j = 0; j < hideAnyThatContainsThese.Count; j++)
			{
				if (gameObject.name.Contains(hideAnyThatContainsThese[j]))
				{
					if (!Application.isPlaying)
					{
						UnityEngine.Object.DestroyImmediate(gameObject);
						childCount = dummy.transform.childCount;
						i--;
					}
					else
					{
						gameObject.SetActive(false);
					}
					break;
				}
			}
		}
	}
}
