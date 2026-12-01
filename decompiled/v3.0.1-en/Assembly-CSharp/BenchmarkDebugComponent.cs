using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000394 RID: 916
public class BenchmarkDebugComponent : BaseComponent
{
	// Token: 0x06002045 RID: 8261 RVA: 0x000CECB4 File Offset: 0x000CCEB4
	public static IEnumerator StartBenchmarkMode()
	{
		BenchmarkDebugComponent.CreateNewAccount();
		while (!BenchmarkDebugComponent.accountCreated)
		{
			yield return null;
		}
		while (GameStateManager.Instance.State != eGameState.CharacterSelector)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		BenchmarkDebugComponent.CreateNewCharacter();
		while (!BenchmarkDebugComponent.createdCharacter)
		{
			yield return null;
		}
		while (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		BenchmarkDebugComponent.JumpToDS1();
		yield break;
	}

	// Token: 0x06002046 RID: 8262 RVA: 0x000CECC8 File Offset: 0x000CCEC8
	private static void OnAccountCreated()
	{
		BenchmarkDebugComponent.accountCreated = true;
	}

	// Token: 0x06002047 RID: 8263 RVA: 0x000CECD0 File Offset: 0x000CCED0
	private static void CreateNewAccount()
	{
		Hub.Instance.LoginManager.SetName(Guid.NewGuid().ToString().Substring(0, 20), true, delegate(string localizedError, string error)
		{
			if (error == null)
			{
				UserData.PlayerName = Hub.Instance.LoginManager.LocalUser.Name;
				UserData.SerializePrefs();
				Coroutines.Run(GameStateLogin.ResolutionCheckShowLoadingScreen(delegate
				{
					BenchmarkDebugComponent.accountCreated = true;
					GameStateCharacterSelector.isGoToNewCharacter = true;
					GameStateManager.Instance.SetGameState<GameStateCharacterSelector>(null);
				}));
				return;
			}
		});
	}

	// Token: 0x06002048 RID: 8264 RVA: 0x000CED20 File Offset: 0x000CCF20
	private static void CreateNewCharacter()
	{
		CharacterRecord characterRecord = new CharacterRecord(null);
		RaceModel model = RaceCatalog.Instance.GetModel("Human");
		characterRecord.GeneralRecord.Class = eClass.Player;
		characterRecord.GeneralRecord.gender = eGender.Male;
		characterRecord.GeneralRecord.race = model;
		Hashtable hashtable = new Hashtable();
		characterRecord.Dump(hashtable);
		Hashtable hashtable2 = new Hashtable();
		hashtable2.Add("properties", hashtable);
		hashtable2.Add("stats", new Hashtable());
		CharacterData characterData = new CharacterData(null);
		characterData.InitWithNoID(hashtable2);
		characterRecord = new CharacterRecord(characterData);
		characterRecord.Load(characterData, true, true);
		characterRecord.GeneralRecord.firstname = NameGenerator.GenerateCharacterFirstName(true);
		characterRecord.GeneralRecord.lastname = NameGenerator.GenerateCharacterLastName();
		characterRecord.GeneralRecord.act = 1;
		characterRecord.CustomizationRecord.tattooID = TattooCatalog.Instance.LoadAndGetAllModels()[0].id;
		characterRecord.CustomizationRecord.hairID = model.defaultHair.id;
		characterRecord.CustomizationRecord.tattooID = model.defaultMaleTattoo.id;
		List<FacialExpressionModel> list = FacialExpressionCatalog.Instance.LoadAndGetAllModels();
		List<FacialExpressionModel> list2 = new List<FacialExpressionModel>();
		for (int i = 0; i < list.Count; i++)
		{
			FacialExpressionModel facialExpressionModel = list[i];
			if (facialExpressionModel.facialExpressionCatalogName.EndsWith("/00") && facialExpressionModel.facialExpressionCatalogName.StartsWith("Player_Base_M"))
			{
				list2.Add(facialExpressionModel);
			}
		}
		list2.Sort((FacialExpressionModel m1, FacialExpressionModel m2) => m1.facialExpressionCatalogName.CompareTo(m2.facialExpressionCatalogName));
		characterRecord.CustomizationRecord.faceID = list2[0].id;
		characterRecord.CustomizationRecord.skinDyeID = model.defaultSkinDye.id;
		characterRecord.CustomizationRecord.headID = model.defaultHead.id;
		characterRecord.CustomizationRecord.hairID = model.defaultHair.id;
		characterRecord.CustomizationRecord.hairDyeID = model.defaultHairDye.id;
		characterRecord.ProgressFlagsRecord.IsFirstCreated = true;
		Hashtable properties = new Hashtable();
		characterRecord.Dump(properties);
		CharacterManager.Instance.CreateCharacter(properties, CharacterRecord.GetRecordHashtable(characterRecord.GeneralRecord), delegate(eResponseCode obj, CharacterRecord obj1, Hashtable obj2)
		{
			if (obj == eResponseCode.Success)
			{
				EventManager.instance.Raise(new CharacterSelectionCompleteEvent(obj1.Id));
				BenchmarkDebugComponent.createdCharacter = true;
			}
		});
	}

	// Token: 0x06002049 RID: 8265 RVA: 0x000CEF84 File Offset: 0x000CD184
	private static void JumpToDS1()
	{
	}

	// Token: 0x04001893 RID: 6291
	public static bool accountCreated;

	// Token: 0x04001894 RID: 6292
	public static bool createdCharacter;
}
