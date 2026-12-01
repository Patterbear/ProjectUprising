using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000560 RID: 1376
[GameState(eGameState.GachaMachine)]
public class GameStateGachaMachine : GameState
{
	// Token: 0x06002BEF RID: 11247 RVA: 0x001002A0 File Offset: 0x000FE4A0
	public override IEnumerator Start(eGameState oldStateEnum, System.Action onReady)
	{
		this._gachaManager = Hub.Instance.GetManager<GachaManager>();
		this._localPlayer = global::PlayerManager.LocalPlayerGameObject();
		if (this._localPlayer != null)
		{
			this.DisableLocomotion();
		}
		yield return this.LoadLevel("Lvl_Gacha_01");
		while (Assets.IsLoadingScene)
		{
			yield return null;
		}
		if (this._gachaManager != null)
		{
			List<GachaSet> availableBoxes = this._gachaManager.GetGachaSetsSorted();
			if (availableBoxes == null || availableBoxes.Count == 0)
			{
				this._gachaManager.DataChanged += this.OnGachaDataChanged;
				this._gachaManager.RefreshNow(false);
				float timeWaiting = 0f;
				while (!this._hasGachaData && timeWaiting < 60f)
				{
					yield return null;
					timeWaiting += UnityEngine.Time.deltaTime;
				}
				this._gachaManager.DataChanged -= this.OnGachaDataChanged;
			}
		}
		UIUtils.HideLoadingScreen(null);
		AudioHierarchyHelper.Instance.Reload(true, false, false);
		UIHierarchyHelper.Instance.Reload(true, false, false);
		FusionAudio.PostGlobalMusicEvent(FusionAudio.eEvent.None);
		GameObject prefab = Assets.Load<GameObject>("UIPrefabs/GachaMachine/UI_RelicShop_Container");
		UIHierarchyHelper.Instance.LoadAndPlace(prefab, UIHierarchyHelper.eUIType.HUD_Dynamic, new UIAnchor.Side?(UIAnchor.Side.Center));
		Assets.Unload(prefab);
		GameStateManager.ToOverworldEvent += this.GoToOverworld;
		UIHierarchyHelper.Instance.EnableUIInteraction(true);
		onReady();
		if (this._localPlayer == null)
		{
			GameObject playerPrefab = Assets.Load<GameObject>("PlayerOverworld");
			this._localPlayer = (GameObject)UnityEngine.Object.Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
			this.DisableLocomotion();
		}
		foreach (Renderer renderer in this._localPlayer.GetComponentsInChildren<Renderer>())
		{
			renderer.enabled = false;
		}
		GameObject pix = this._localPlayer.GetComponent<PlayerController>().Pixie;
		if (pix != null)
		{
			foreach (Renderer renderer2 in pix.GetComponentsInChildren<Renderer>())
			{
				renderer2.enabled = false;
			}
		}
		PartyHandler.Instance.DisconnectParty();
		BasicInfoHandler.Instance.OnEnter();
		global::PerformanceManager.Instance.StartFPSCounter();
		yield break;
	}

	// Token: 0x06002BF0 RID: 11248 RVA: 0x001002CC File Offset: 0x000FE4CC
	public override void End(GameState newState, System.Action onComplete)
	{
		base.End(newState, onComplete);
		global::PerformanceManager.Instance.StopAndReportFPSCounter();
		GameStateManager.ToOverworldEvent -= this.GoToOverworld;
		if (this._gachaManager != null)
		{
			this._gachaManager.DataChanged -= this.OnGachaDataChanged;
		}
		onComplete();
		BasicInfoHandler.OnExit();
		UnityEngine.Object.Destroy(this._localPlayer);
	}

	// Token: 0x06002BF1 RID: 11249 RVA: 0x00100338 File Offset: 0x000FE538
	protected virtual void GoToOverworld(bool dungeonCompleted, OverworldRegionModel overworldRegion, int spawnAtWaypoint, POILocator? travelTarget, FusionStarSystem mapStarSystem)
	{
		GameState.Mgr.SetGameState<GameStateOverworld>(delegate(GameStateOverworld newState)
		{
			newState.WasPreviousDungeonCompleted = dungeonCompleted;
			newState.Region = overworldRegion;
			newState.SpawnAtWaypoint = spawnAtWaypoint;
			newState.TravelTarget = travelTarget;
			newState.MapStarSystem = mapStarSystem;
		});
	}

	// Token: 0x06002BF2 RID: 11250 RVA: 0x00100388 File Offset: 0x000FE588
	private void DisableLocomotion()
	{
		this._localPlayer.GetComponent<RVOController>().enabled = false;
		this._localPlayer.GetComponent<LocomotionComponentAPP>().enabled = false;
	}

	// Token: 0x06002BF3 RID: 11251 RVA: 0x001003B8 File Offset: 0x000FE5B8
	private void OnGachaDataChanged()
	{
		this._hasGachaData = true;
	}

	// Token: 0x06002BF4 RID: 11252 RVA: 0x001003C4 File Offset: 0x000FE5C4
	public void OnLeaveGacha()
	{
		GameStateManager.ToOverworld(false, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
	}

	// Token: 0x04003535 RID: 13621
	private GameObject _localPlayer;

	// Token: 0x04003536 RID: 13622
	private bool _hasGachaData;

	// Token: 0x04003537 RID: 13623
	private GachaManager _gachaManager;
}
