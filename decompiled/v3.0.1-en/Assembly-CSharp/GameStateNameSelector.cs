using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000564 RID: 1380
[GameState(eGameState.NameSelector)]
public class GameStateNameSelector : GameState
{
	// Token: 0x06002C4E RID: 11342 RVA: 0x0010170C File Offset: 0x000FF90C
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		Hashtable eventData = new Hashtable();
		eventData["start_event"] = FusionTelemetry.eStartEvent.NameSelectStarted;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, eventData, false);
		if (AudioHierarchyHelper.Instance != null && AudioHierarchyHelper.Instance.enabled)
		{
			AudioHierarchyHelper.Instance.Reload(true, false, false);
		}
		onReady();
		if (Hub.Instance.LoginManager != null && Hub.Instance.LoginManager.LocalUser != null && Hub.Instance.LoginManager.LocalUser.HasName)
		{
			bool loadingScreenLoaded = false;
			Coroutines.Run(GameStateLogin.ResolutionCheckShowLoadingScreen(delegate
			{
				loadingScreenLoaded = true;
			}));
			while (!loadingScreenLoaded)
			{
				yield return null;
			}
			if (CharacterManager.Instance.LatestCharacterId == -1)
			{
				GameState.Mgr.SetGameState<GameStateLoadCharacterPreviews>(null);
			}
		}
		else
		{
			if (Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.SkipNameSelectionAndroid)
			{
				string nameAttempt = NewUserName.GenerateDefaultName();
				bool nameSelected = false;
				int tries = 0;
				while (!nameSelected && tries < 5)
				{
					bool receivedResponse = false;
					tries++;
					DebugSystem.Log("Trying name: " + nameAttempt, LogType.Log);
					Hub.Instance.LoginManager.SetName(nameAttempt, true, delegate(string localizedError, string error)
					{
						if (error == null)
						{
							UserData.PlayerName = Hub.Instance.LoginManager.LocalUser.Name;
							UserData.SerializePrefs();
							nameSelected = true;
						}
						else
						{
							nameAttempt = NewUserName.GenerateNameSuggestion(nameAttempt);
						}
						receivedResponse = true;
					});
					while (!receivedResponse)
					{
						yield return null;
					}
				}
				if (nameSelected)
				{
					this.SendTelemetry();
					this.OnNameSelected(UserData.PlayerName);
					yield break;
				}
			}
			NewUserName.NameSelectedEvent += this.OnNameSelected;
			this.LoadLevel("NameSelector");
			while (Assets.IsLoadingScene)
			{
				yield return null;
			}
			if (UIHierarchyHelper.Instance != null && UIHierarchyHelper.Instance.enabled)
			{
				UIHierarchyHelper.Instance.Reload(true, false, false);
			}
			UIUtils.HideLoadingScreen(null);
		}
		this.SendTelemetry();
		yield break;
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x00101738 File Offset: 0x000FF938
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		NewUserName.NameSelectedEvent -= this.OnNameSelected;
		onComplete();
	}

	// Token: 0x06002C50 RID: 11344 RVA: 0x0010175C File Offset: 0x000FF95C
	private void SendTelemetry()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["start_event"] = FusionTelemetry.eStartEvent.NameSelectLoaded;
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.START_FLOW, 1, hashtable, false);
	}

	// Token: 0x06002C51 RID: 11345 RVA: 0x0010178C File Offset: 0x000FF98C
	private void OnNameSelected(string name)
	{
		Coroutines.Run(GameStateLogin.ResolutionCheckShowLoadingScreen(delegate
		{
			GameStateCharacterSelector.isGoToNewCharacter = true;
			GameState.Mgr.SetGameState<GameStateCharacterSelector>(null);
		}));
	}
}
