using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020005E8 RID: 1512
public class CharacterManager
{
	// Token: 0x06002FA7 RID: 12199 RVA: 0x001126AC File Offset: 0x001108AC
	public CharacterManager()
	{
		this._characterRecordPreviewMap = new Dictionary<int, CharacterRecord>();
		this.IsLoaded = false;
		GameStateLogin.LoginCompletedEvent += this.OnLogin;
		GameEngine.Instance.LoginListener.LogoffEvent += this.OnLogOff;
	}

	// Token: 0x14000078 RID: 120
	// (add) Token: 0x06002FA8 RID: 12200 RVA: 0x0011271C File Offset: 0x0011091C
	// (remove) Token: 0x06002FA9 RID: 12201 RVA: 0x00112738 File Offset: 0x00110938
	public event System.Action OnStaminaRefilled;

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x06002FAA RID: 12202 RVA: 0x00112754 File Offset: 0x00110954
	public static CharacterManager Instance
	{
		get
		{
			if (CharacterManager._instance == null)
			{
				CharacterManager._instance = new CharacterManager();
			}
			return CharacterManager._instance;
		}
	}

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x06002FAB RID: 12203 RVA: 0x00112770 File Offset: 0x00110970
	public static bool HasBeenCreated
	{
		get
		{
			return CharacterManager._instance != null;
		}
	}

	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x06002FAC RID: 12204 RVA: 0x00112780 File Offset: 0x00110980
	// (set) Token: 0x06002FAD RID: 12205 RVA: 0x00112788 File Offset: 0x00110988
	public int LatestCharacterId
	{
		get
		{
			return this._latestCharacterId;
		}
		set
		{
			this._latestCharacterId = value;
		}
	}

	// Token: 0x170006DC RID: 1756
	// (get) Token: 0x06002FAE RID: 12206 RVA: 0x00112794 File Offset: 0x00110994
	// (set) Token: 0x06002FAF RID: 12207 RVA: 0x0011279C File Offset: 0x0011099C
	public CharacterRecord CurrentCharacter { get; private set; }

	// Token: 0x170006DD RID: 1757
	// (get) Token: 0x06002FB0 RID: 12208 RVA: 0x001127A8 File Offset: 0x001109A8
	// (set) Token: 0x06002FB1 RID: 12209 RVA: 0x001127B0 File Offset: 0x001109B0
	public bool IsLoaded { get; private set; }

	// Token: 0x170006DE RID: 1758
	// (get) Token: 0x06002FB2 RID: 12210 RVA: 0x001127BC File Offset: 0x001109BC
	// (set) Token: 0x06002FB3 RID: 12211 RVA: 0x001127C4 File Offset: 0x001109C4
	public Hashtable CharacterLoginData { get; private set; }

	// Token: 0x06002FB4 RID: 12212 RVA: 0x001127D0 File Offset: 0x001109D0
	public void Start()
	{
		this._notifManager = Hub.Instance.GetManager<CharacterNotificationManager>();
		CharacterNotificationManager notifManager = this._notifManager;
		notifManager.OnSpiritsChanged = (EB.Action<SpiritsChangedData>)Delegate.Combine(notifManager.OnSpiritsChanged, new EB.Action<SpiritsChangedData>(this.OnSpiritsChanged));
		CharacterNotificationManager notifManager2 = this._notifManager;
		notifManager2.OnInventoryChanged = (EB.Action<InventoryChangedData>)Delegate.Combine(notifManager2.OnInventoryChanged, new EB.Action<InventoryChangedData>(this.OnInventoryChanged));
		CharacterNotificationManager notifManager3 = this._notifManager;
		notifManager3.OnGoldChanged = (EB.Action<GoldChangedData>)Delegate.Combine(notifManager3.OnGoldChanged, new EB.Action<GoldChangedData>(this.OnGoldChanged));
		CharacterNotificationManager notifManager4 = this._notifManager;
		notifManager4.OnStaminaChanged = (EB.Action<StaminaChangedData>)Delegate.Combine(notifManager4.OnStaminaChanged, new EB.Action<StaminaChangedData>(this.OnStaminaChanged));
		CharacterNotificationManager notifManager5 = this._notifManager;
		notifManager5.OnTreasureSpotTokenChanged = (EB.Action<TreasureSpotTokenChangedData>)Delegate.Combine(notifManager5.OnTreasureSpotTokenChanged, new EB.Action<TreasureSpotTokenChangedData>(this.OnTreasureSpotTokenChanged));
		CharacterNotificationManager notifManager6 = this._notifManager;
		notifManager6.OnShardsChanged = (EB.Action<ShardsChangedData>)Delegate.Combine(notifManager6.OnShardsChanged, new EB.Action<ShardsChangedData>(this.OnShardsChanged));
		CharacterNotificationManager notifManager7 = this._notifManager;
		notifManager7.OnAbilitiesChanged = (EB.Action<AbilitiesChangedData>)Delegate.Combine(notifManager7.OnAbilitiesChanged, new EB.Action<AbilitiesChangedData>(this.OnAbilitiesChanged));
		CharacterNotificationManager notifManager8 = this._notifManager;
		notifManager8.OnFactionRepChanged = (EB.Action<FusionFactionRepRecordData>)Delegate.Combine(notifManager8.OnFactionRepChanged, new EB.Action<FusionFactionRepRecordData>(this.OnFactionRepChanged));
		CharacterNotificationManager notifManager9 = this._notifManager;
		notifManager9.OnArmoryChanged = (EB.Action<FusionArmoryDataChanged>)Delegate.Combine(notifManager9.OnArmoryChanged, new EB.Action<FusionArmoryDataChanged>(this.OnArmoryChanged));
		CharacterNotificationManager notifManager10 = this._notifManager;
		notifManager10.OnXPChanged = (EB.Action<FusionCharacterXPChangedData>)Delegate.Combine(notifManager10.OnXPChanged, new EB.Action<FusionCharacterXPChangedData>(this.OnXPChanged));
		CharacterNotificationManager notifManager11 = this._notifManager;
		notifManager11.OnTitleChanged = (EB.Action<TitlesChangedData>)Delegate.Combine(notifManager11.OnTitleChanged, new EB.Action<TitlesChangedData>(this.OnTitleChanged));
		CharacterNotificationManager notifManager12 = this._notifManager;
		notifManager12.OnQuestChanged = (EB.Action<QuestChangedData>)Delegate.Combine(notifManager12.OnQuestChanged, new EB.Action<QuestChangedData>(this.OnQuestChanged));
	}

	// Token: 0x06002FB5 RID: 12213 RVA: 0x001129C4 File Offset: 0x00110BC4
	public void CreateCharacter(Hashtable properties, Hashtable generalRecord, EB.Action<eResponseCode, CharacterRecord, Hashtable> callback)
	{
		this._api.Create(properties, generalRecord, delegate(eResponseCode response, Hashtable result)
		{
			CharacterRecord characterRecord = null;
			if (response == eResponseCode.Success)
			{
				CharacterData data = new CharacterData(Dot.Object("character", result, null));
				characterRecord = new CharacterRecord(data);
				this._characterRecordPreviewMap[characterRecord.Id] = characterRecord;
			}
			if (callback != null)
			{
				callback(response, characterRecord, result);
			}
		});
	}

	// Token: 0x06002FB6 RID: 12214 RVA: 0x00112A00 File Offset: 0x00110C00
	public void DeleteCharacter(int characterId, EB.Action<eResponseCode> callback)
	{
		this._api.Delete(characterId, delegate(eResponseCode response)
		{
			if (response == eResponseCode.Success)
			{
				CharacterRecord characterRecord = this._characterRecordPreviewMap[characterId];
				characterRecord.Destroy();
				this._characterRecordPreviewMap.Remove(characterId);
			}
			if (callback != null)
			{
				callback(response);
			}
		});
	}

	// Token: 0x06002FB7 RID: 12215 RVA: 0x00112A48 File Offset: 0x00110C48
	public void GetAllCharacters(System.Action<eResponseCode> callback)
	{
		if (this._isLoading)
		{
			return;
		}
		this._isLoading = true;
		this._api.GetAll(delegate(eResponseCode response, Hashtable result)
		{
			this._isLoading = false;
			if (response == eResponseCode.Success)
			{
				this._characterRecordPreviewMap.Clear();
				ArrayList arrayList = Dot.Array("characters", result, new ArrayList());
				foreach (object obj in arrayList)
				{
					Hashtable data = (Hashtable)obj;
					CharacterData characterData = new CharacterData(data);
					if (characterData.Id >= 0)
					{
						CharacterRecord value = new CharacterRecord(characterData);
						this._characterRecordPreviewMap[characterData.Id] = value;
					}
				}
				this.IsLoaded = true;
				EventManager.instance.Raise(new OnCharacterLoadedEvent());
			}
			if (callback != null)
			{
				callback(response);
			}
		});
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x00112A94 File Offset: 0x00110C94
	public void OpenCharacter(int characterId, bool blockUI, System.Action<eResponseCode> callback)
	{
		this._api.Open(characterId, blockUI, delegate(eResponseCode response, Hashtable result)
		{
			if (response == eResponseCode.Success)
			{
				this.OnSuccesfulCharacterRefresh(characterId, result);
			}
			if (callback != null)
			{
				callback(response);
			}
		});
	}

	// Token: 0x06002FB9 RID: 12217 RVA: 0x00112ADC File Offset: 0x00110CDC
	public void ResetCurrentCharacter()
	{
		this.CurrentCharacter = null;
	}

	// Token: 0x06002FBA RID: 12218 RVA: 0x00112AE8 File Offset: 0x00110CE8
	public void SetStarterSpirit(CharacterRecord characterRecord, int starterSpiritId, System.Action<SpiritInstance> callback)
	{
		this._api.SetStarterSpirit(characterRecord.Id, starterSpiritId, delegate(eResponseCode response, Hashtable result)
		{
			SpiritInstance obj = null;
			if (response == eResponseCode.Success)
			{
				Hashtable record = Dot.Object("record", result, new Hashtable());
				characterRecord.SpiritsRecord.Load(record);
				obj = characterRecord.SpiritsRecord.spirits.Find((SpiritInstance match) => match.SpiritId == starterSpiritId);
			}
			callback(obj);
		});
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x00112B38 File Offset: 0x00110D38
	public void UpdateCharacter(CharacterRecord characterRecord, bool blockUI, System.Action<eResponseCode> callback, bool sendUpdateEvent = true, bool allowSavingInHostileDungeon = false)
	{
		if (!allowSavingInHostileDungeon && GameStateManager.Instance.IsInHostileDungeon)
		{
			if (callback != null)
			{
				callback(eResponseCode.Unknown);
			}
			return;
		}
		Coroutines.Run(this.UpdateCharacterCoroutine(characterRecord, blockUI, callback, sendUpdateEvent));
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x00112B7C File Offset: 0x00110D7C
	private IEnumerator UpdateCharacterCoroutine(CharacterRecord characterRecord, bool blockUI, System.Action<eResponseCode> callback, bool sendUpdateEvent)
	{
		if (blockUI)
		{
			SparxAPI.ShowLoadingSpinner();
		}
		bool equipUpdateDone = false;
		bool abilityUpdateDone = false;
		characterRecord.EquipmentRecord.Update(delegate(eResponseCode response)
		{
			equipUpdateDone = true;
		}, false);
		characterRecord.AbilitiesRecord.Update(delegate(eResponseCode response)
		{
			abilityUpdateDone = true;
		}, false);
		while (!abilityUpdateDone || !equipUpdateDone)
		{
			yield return null;
		}
		Hashtable properties = new Hashtable();
		characterRecord.Dump(properties);
		this._api.Update(characterRecord.Id, properties, false, delegate(eResponseCode response, Hashtable result)
		{
			if (blockUI)
			{
				SparxAPI.HideLoadingSpinner();
			}
			if (response == eResponseCode.Success)
			{
				this.OnSuccesfulCharacterRefresh(characterRecord.Id, result);
			}
			if (callback != null)
			{
				callback(response);
			}
		});
		yield break;
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x00112BC4 File Offset: 0x00110DC4
	public void UpdateCharacterRetry(CharacterRecord characterRecord, bool blockUI, System.Action<eResponseCode> callback)
	{
		CharacterManager.Instance.UpdateCharacter(characterRecord, blockUI, delegate(eResponseCode response)
		{
			if (response == eResponseCode.Success)
			{
				callback(response);
				return;
			}
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.textBody = "ID_UI_COULD_NOT_UPDATE_CHARACTERS";
			uimodalModel.ShowOverLoadingScreen();
			uimodalModel.action = delegate(eModalButtons button)
			{
				if (button == eModalButtons.Accept)
				{
					this.UpdateCharacterRetry(characterRecord, blockUI, callback);
				}
				else
				{
					callback(response);
				}
			};
			uimodalModel.CreateAndShow();
		}, true, false);
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x00112C18 File Offset: 0x00110E18
	public void RefillStamina(System.Action<eResponseCode> callback)
	{
		this._api.RefillStamina(this.CurrentCharacter.Id, delegate(eResponseCode response, Hashtable result)
		{
			if (response != eResponseCode.Success)
			{
				callback(response);
				return;
			}
			CharacterData characterData = new CharacterData(Dot.Object("character", result, new Hashtable()));
			if (characterData.Id == this.CurrentCharacter.Id)
			{
				this.CurrentCharacter.SparxCharacterData = characterData;
			}
			if (this.OnStaminaRefilled != null)
			{
				this.OnStaminaRefilled();
			}
			callback(response);
		});
	}

	// Token: 0x06002FBF RID: 12223 RVA: 0x00112C5C File Offset: 0x00110E5C
	public void Revive(System.Action<eResponseCode> callback)
	{
		this._api.Revive(this.CurrentCharacter.Id, delegate(eResponseCode response, Hashtable result)
		{
			if (response != eResponseCode.Success)
			{
				callback(response);
				return;
			}
			callback(response);
		});
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x00112C98 File Offset: 0x00110E98
	public CharacterRecord GetCharacterRecordPreview(int characterId)
	{
		if (this._characterRecordPreviewMap.ContainsKey(characterId))
		{
			return this._characterRecordPreviewMap[characterId];
		}
		return null;
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x00112CBC File Offset: 0x00110EBC
	public List<int> GetCharacterIdList()
	{
		return new List<int>(this._characterRecordPreviewMap.Keys);
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x00112CD0 File Offset: 0x00110ED0
	public void SaveProperties(CharacterRecord record, bool allowSavingInHostileDungeon = false)
	{
		if (record == null)
		{
			return;
		}
		CharacterManager.Instance.UpdateCharacter(record, false, null, true, allowSavingInHostileDungeon);
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x00112CE8 File Offset: 0x00110EE8
	public void OnShardsChanged(ShardsChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.CurrencyRecord.Load(changeData.NewShardsRecord);
		}
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x00112D2C File Offset: 0x00110F2C
	public void OnGoldChanged(GoldChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.SparxCharacterData.SetGold((long)changeData.NewGold);
		}
	}

	// Token: 0x06002FC5 RID: 12229 RVA: 0x00112D74 File Offset: 0x00110F74
	public void OnStaminaChanged(StaminaChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.SparxCharacterData.SetStamina(changeData.NewStamina);
		}
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x00112DBC File Offset: 0x00110FBC
	public void OnSpiritsChanged(SpiritsChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.SpiritsRecord.Load(changeData.NewSpiritsRecord);
			this.CurrentCharacter.SpiritsRecord.MarkSpiritAsNew(changeData.NewSpiritUID);
		}
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x00112E18 File Offset: 0x00111018
	public void OnTreasureSpotTokenChanged(TreasureSpotTokenChangedData changedData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changedData.CharacterId)
		{
			TreasureSpotData treasureSpotData;
			if (this.CurrentCharacter.SparxCharacterData.TreasureSpotTokens.TryGetValue(changedData.Type, out treasureSpotData))
			{
				treasureSpotData.Update(changedData.Data);
			}
			else
			{
				this.CurrentCharacter.SparxCharacterData.TreasureSpotTokens[changedData.Type] = new TreasureSpotData(changedData.Data);
			}
		}
	}

	// Token: 0x06002FC8 RID: 12232 RVA: 0x00112EA0 File Offset: 0x001110A0
	public void OnFactionRepChanged(FusionFactionRepRecordData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.ReputationRecord.Load(changeData.NewFactionRepRecord);
		}
	}

	// Token: 0x06002FC9 RID: 12233 RVA: 0x00112EE4 File Offset: 0x001110E4
	public void OnAbilitiesChanged(AbilitiesChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.AbilitiesRecord.Load(changeData.NewAbilitiesRecord);
		}
	}

	// Token: 0x06002FCA RID: 12234 RVA: 0x00112F28 File Offset: 0x00111128
	public void OnInventoryChanged(InventoryChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			int itemUID = Dot.Integer("uid", changeData.NewItem, 0);
			this.CurrentCharacter.EquipmentRecord.MarkItemAsNew(itemUID);
			this.CurrentCharacter.EquipmentRecord.Load(changeData.NewInventoryRecord);
		}
	}

	// Token: 0x06002FCB RID: 12235 RVA: 0x00112F90 File Offset: 0x00111190
	public void OnArmoryChanged(FusionArmoryDataChanged changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.ArmoryRecord.Load(changeData.NewArmoryRecord);
		}
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x00112FD4 File Offset: 0x001111D4
	public void OnXPChanged(FusionCharacterXPChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.GeneralRecord.xp = changeData.XP;
			this.CurrentCharacter.GeneralRecord.level = changeData.Level;
		}
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x00113030 File Offset: 0x00111230
	public void OnTitleChanged(TitlesChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			this.CurrentCharacter.GeneralRecord.availableTitleIds.Add(changeData.TitleId);
		}
	}

	// Token: 0x06002FCE RID: 12238 RVA: 0x0011307C File Offset: 0x0011127C
	public void OnQuestChanged(QuestChangedData changeData)
	{
		if (this.CurrentCharacter != null && this.CurrentCharacter.Id == changeData.CharacterId)
		{
			CharacterManager.Instance.CurrentCharacter.SparxCharacterData.FillQuests(changeData.QuestRecord);
			StoryLog.Instance.UpdateClientCopy();
		}
	}

	// Token: 0x06002FCF RID: 12239 RVA: 0x001130D0 File Offset: 0x001112D0
	public void ChangeTitle(string titleId, System.Action<eResponseCode> callback)
	{
		this._api.ChangeTitle(this.CurrentCharacter.Id, titleId, delegate(eResponseCode response, Hashtable result)
		{
			if (response != eResponseCode.Success)
			{
				callback(response);
				return;
			}
			callback(response);
		});
	}

	// Token: 0x06002FD0 RID: 12240 RVA: 0x00113110 File Offset: 0x00111310
	public void ClearTitle(System.Action<eResponseCode> callback)
	{
		this._api.ClearTitle(this.CurrentCharacter.Id, delegate(eResponseCode response, Hashtable result)
		{
			if (response != eResponseCode.Success)
			{
				callback(response);
				return;
			}
			callback(response);
		});
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x0011314C File Offset: 0x0011134C
	public void UpdateTitle(string titleId)
	{
		this.CurrentCharacter.GeneralRecord.currentTitleId = titleId;
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		if (playerController == null)
		{
			UnityEngine.Debug.LogError("Local player controller is null!");
			return;
		}
		if (playerController.nameUI != null)
		{
			TitleManager manager = Hub.Instance.GetManager<TitleManager>();
			TitleData titleData = manager.FindTitle(this.CurrentCharacter.GeneralRecord.currentTitleId);
			Color color = (!GameConstants.UseCustomDialogueColors) ? GameConstants.DefaultPlayerTextColor : new Color(0f, 0.78431f, 1f);
			string formattedTitle = UIUtils.GetFormattedTitle(titleData, this.CurrentCharacter.GeneralRecord.name, color, color, true);
			playerController.nameUI.GetComponent<UIObjectText>().SetLiteralText(formattedTitle);
		}
	}

	// Token: 0x06002FD2 RID: 12242 RVA: 0x00113210 File Offset: 0x00111410
	public OverworldRegionModel GetCurrentCharacterRegion()
	{
		if (this.CurrentCharacter != null)
		{
			return this.CurrentCharacter.ProgressFlagsRecord.OverworldRegion;
		}
		return null;
	}

	// Token: 0x06002FD3 RID: 12243 RVA: 0x0011323C File Offset: 0x0011143C
	private void OnLogin()
	{
		if (Hub.Instance != null && Hub.Instance.LoginManager != null && Hub.Instance.LoginManager.LoginData != null)
		{
			this.CurrentCharacter = null;
			this.CharacterLoginData = (Hub.Instance.LoginManager.LoginData["lastCharacter"] as Hashtable);
			if (this.CharacterLoginData != null)
			{
				this.LatestCharacterId = Convert.ToInt32(this.CharacterLoginData["characterId"]);
			}
		}
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x001132D0 File Offset: 0x001114D0
	private void OnLogOff(string error, Response response)
	{
		this._isLoading = false;
	}

	// Token: 0x06002FD5 RID: 12245 RVA: 0x001132DC File Offset: 0x001114DC
	private void OnSuccesfulCharacterRefresh(int characterId, Hashtable result)
	{
		CharacterData data = new CharacterData(Dot.Object("character", result, null));
		FusionMissionsManager manager = Hub.Instance.GetManager<FusionMissionsManager>();
		if (manager != null)
		{
			manager.ProcessQueue(result);
		}
		FusionOpportunityManager manager2 = Hub.Instance.GetManager<FusionOpportunityManager>();
		if (manager2 != null)
		{
			Hashtable data2 = Dot.Object("character", result, null);
			manager2.ProcessCharacterOpportunities(data2);
		}
		if (this.CurrentCharacter != null)
		{
			if (this.CurrentCharacter.Id == characterId)
			{
				this.CurrentCharacter.Load(data, true, false);
			}
			else
			{
				this.CurrentCharacter.Destroy();
				this.CurrentCharacter = new CharacterRecord(data);
				FusionSectorBattleManager manager3 = Hub.Instance.GetManager<FusionSectorBattleManager>();
				if (manager3 != null)
				{
					manager3.RefreshNow(false);
				}
				GachaManager manager4 = Hub.Instance.GetManager<GachaManager>();
				if (manager4 != null)
				{
					manager4.RefreshNow(false);
				}
			}
		}
		else
		{
			this.CurrentCharacter = new CharacterRecord(data);
		}
		if (this.CurrentCharacter.PortraitId != null)
		{
			Hub.Instance.GetManager<SocialManager>().SetPortrait(Hub.Instance.LoginManager.LocalUserId.Value, this.CurrentCharacter.PortraitId, SocialManager.PortraitPriority.High);
		}
		SpiritRealmManager manager5 = Hub.Instance.GetManager<SpiritRealmManager>();
		if (manager5 != null)
		{
			manager5.CheckEligibleTracks(characterId, this.CurrentCharacter.SparxCharacterData.SpiritRealmData);
		}
		EventManager.instance.Raise(new OnCharacterOpenedEvent());
		EventManager.instance.Raise(new OnCharacterLoadedEvent());
	}

	// Token: 0x040038AA RID: 14506
	public const int defaultCharacterId = -1;

	// Token: 0x040038AB RID: 14507
	private static CharacterManager _instance;

	// Token: 0x040038AC RID: 14508
	private int _latestCharacterId = -1;

	// Token: 0x040038AD RID: 14509
	protected Dictionary<int, CharacterRecord> _characterRecordPreviewMap;

	// Token: 0x040038AE RID: 14510
	protected CharacterAPI _api = new CharacterAPI(Hub.Instance.ApiEndPoint);

	// Token: 0x040038AF RID: 14511
	protected bool _isLoading;

	// Token: 0x040038B0 RID: 14512
	private CharacterNotificationManager _notifManager;
}
