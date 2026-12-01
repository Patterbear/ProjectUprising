using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004C1 RID: 1217
public class StoryQuestGiverIndicator
{
	// Token: 0x060027C6 RID: 10182 RVA: 0x000ECA80 File Offset: 0x000EAC80
	public void RegisterForGameCallbacks()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		EventManager.instance.AddListener<PopulateZonesPlayingEvent>(new EventManager.EventDelegate<PopulateZonesPlayingEvent>(this.OnPopulateZones), 0);
		EventManager.instance.AddListener<LevelEndEvent>(new EventManager.EventDelegate<LevelEndEvent>(this.OnLevelEnd), 0);
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
		EventManager.instance.AddListener<StoryTaskEvent>(new EventManager.EventDelegate<StoryTaskEvent>(this.OnStoryTaskEvent), 0);
		EventManager.instance.AddListener<ExitStoneAppearedEvent>(new EventManager.EventDelegate<ExitStoneAppearedEvent>(this.OnExitStoneAppearedEvent), 0);
		EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDialogueEvent), 0);
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent), 0);
		OpportunityController.GetSparxOpportunityManager().OnOpportunitiesRefreshed += this.OnOpportunitiesRefreshed;
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x000ECB5C File Offset: 0x000EAD5C
	private void HighlightQuestGiverStatus()
	{
		if (this._thisFrame == UnityEngine.Time.frameCount)
		{
			this.TryToHighlightNextFrame();
		}
		else
		{
			this._thisFrame = UnityEngine.Time.frameCount;
			if (this._highlightQuestGiverCoroutine != null)
			{
				Coroutines.Stop(this._highlightQuestGiverCoroutine);
			}
			this._highlightQuestGiverCoroutine = this.HighlightQuestGiverStatusInternal();
			Coroutines.Run(this._highlightQuestGiverCoroutine);
		}
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x000ECBC0 File Offset: 0x000EADC0
	private IEnumerator HighlightQuestGiverStatusInternal()
	{
		while (StoryLog.Instance.IsWaitingForServer)
		{
			yield return null;
		}
		this.ClearHighlightData();
		GameStateOverworld overworldGameState = GameStateManager.Instance.GetGameState<GameStateOverworld>();
		OverworldRegionModel overworldRegion = (overworldGameState == null) ? null : overworldGameState.Region;
		List<QuestLine> allQuestLines = StoryDataInterface.GetAllQuestLines();
		for (int line = 0; line < allQuestLines.Count; line++)
		{
			if (!allQuestLines[line].IsClosed)
			{
				QuestGiver questGiverForLine = allQuestLines[line].QuestGiver;
				if (null != questGiverForLine && this._allQuestGivers.Add(questGiverForLine.Id) && questGiverForLine.Type != QuestGiver.eType.Unkown)
				{
					GameObject inCurrentLevel = null;
					this.GetQuestGiverGameObject(questGiverForLine, overworldRegion, ref inCurrentLevel);
					if (null != inCurrentLevel)
					{
						string indicatorPrefab = string.Empty;
						QuestLine questLine;
						StoryQuestGiverIndicator.eIndicatorType type = StoryQuestGiverIndicator.GetIndicatorType(questGiverForLine, out indicatorPrefab, out questLine);
						if ((questLine == null || questLine.Type != QuestLine.eType.Event) && type != StoryQuestGiverIndicator.eIndicatorType.NONE && type != StoryQuestGiverIndicator.eIndicatorType.ACTIVE_NO_QUEST)
						{
							this.AttachIndicatorToQuestGiver(questGiverForLine, inCurrentLevel, type, indicatorPrefab);
						}
						yield return null;
					}
				}
			}
		}
		yield return null;
		Dictionary<int, ActiveFusionOpportunity> activeOpps = OpportunityController.GetSparxOpportunityManager().ActiveOpportunitiesByNPC;
		foreach (KeyValuePair<int, ActiveFusionOpportunity> pair in activeOpps)
		{
			if (!pair.Value.HasAccepted && !pair.Value.HasCompleted && pair.Value.Opportunity.Type != eOpportunityType.Merchant)
			{
				this.AttachIndicatorToOpportunity(pair.Value, StoryQuestGiverIndicator.eIndicatorType.AVAILABLE);
			}
		}
		yield return null;
		MerchantManager manager = Hub.Instance.GetManager<MerchantManager>();
		Dictionary<CharacterModel, GameObject> activeMerchants = manager.Controller.CurrentActiveMerchants();
		foreach (KeyValuePair<CharacterModel, GameObject> pair2 in activeMerchants)
		{
			this.AttachIndicatorToMerchant(pair2.Value, pair2.Key, StoryQuestGiverIndicator.eIndicatorType.AVAILABLE);
		}
		yield return null;
		foreach (GameObject external in this._externalNPCsToHighlight)
		{
			this.AttachIndicatorToExternal(external);
		}
		yield return null;
		this.SetIndicators();
		this._highlightQuestGiverCoroutine = null;
		yield break;
	}

	// Token: 0x060027C9 RID: 10185 RVA: 0x000ECBDC File Offset: 0x000EADDC
	public GameObject GetNextQuestGiverIndicator()
	{
		return this._nextQuestGiverIndicator;
	}

	// Token: 0x060027CA RID: 10186 RVA: 0x000ECBE4 File Offset: 0x000EADE4
	public QuestGiver GetNextQuestGiver()
	{
		return this._nextQuestGiver;
	}

	// Token: 0x060027CB RID: 10187 RVA: 0x000ECBEC File Offset: 0x000EADEC
	public void AddExternal(GameObject attachTo)
	{
		this._externalNPCsToHighlight.Add(attachTo);
		this.AttachIndicatorToExternal(attachTo);
		this.SetIndicators();
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x000ECC08 File Offset: 0x000EAE08
	public void RemoveExternal(GameObject attachedTo)
	{
		this._externalNPCsToHighlight.Remove(attachedTo);
		KeyValuePair<StoryQuestGiverIndicator.eIndicatorType, GameObject> keyValuePair;
		if (this._currentlyWithAttachedIndicators.TryGetValue(attachedTo, out keyValuePair))
		{
			this._questGiverIndicatorsToDisplayFromPool.Remove(keyValuePair.Value);
			keyValuePair.Value.transform.parent = null;
			this._currentlyWithAttachedIndicators.Remove(attachedTo);
		}
		this.SetIndicators();
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x000ECC70 File Offset: 0x000EAE70
	public static StoryQuestGiverIndicator.eIndicatorType GetIndicatorType(QuestGiver questGiver)
	{
		string empty = string.Empty;
		QuestLine questLine;
		return StoryQuestGiverIndicator.GetIndicatorType(questGiver, out empty, out questLine);
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x000ECC90 File Offset: 0x000EAE90
	public void HideIndicators(bool hide)
	{
		this._hideIndicatorRequestCounter += ((!hide) ? -1 : 1);
		this.SetIndicators();
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x000ECCC0 File Offset: 0x000EAEC0
	public static StoryQuestGiverIndicator.eIndicatorType GetIndicatorType(QuestGiver questGiver, out string indicatorPrefab, out QuestLine questLine)
	{
		StoryQuestGiverIndicator.eIndicatorType result = StoryQuestGiverIndicator.eIndicatorType.NONE;
		questLine = null;
		if (null != questGiver)
		{
			List<TaskBase> inProgressTasksAwaitingTurnInToQuestGiver = StoryLogQuery.GetInProgressTasksAwaitingTurnInToQuestGiver(questGiver);
			if (inProgressTasksAwaitingTurnInToQuestGiver != null && inProgressTasksAwaitingTurnInToQuestGiver.Count > 0)
			{
				indicatorPrefab = StoryQuestGiverIndicator.IndicatorPool.DetermineQuestGiverPrefabRequired(inProgressTasksAwaitingTurnInToQuestGiver);
				return StoryQuestGiverIndicator.eIndicatorType.TURN_IN;
			}
			if (StoryLogQuery.AreFailedTasksWithDialogFromQuestGiverCurrentlyInProgress(questGiver, out questLine))
			{
				result = StoryQuestGiverIndicator.eIndicatorType.FAILED;
			}
			else
			{
				result = StoryPrereqs.TryGetIndicatorForGiver(questGiver, out questLine);
			}
		}
		QuestLine.eType lineType = (!(questLine != null)) ? QuestLine.eType.Unknown : questLine.Type;
		QuestLine.eDisplayType displayType = (!(questLine != null)) ? QuestLine.eDisplayType.Unknown : questLine.DisplayType;
		indicatorPrefab = StoryQuestGiverIndicator.IndicatorPool.DetermineQuestGiverPrefabRequired(lineType, displayType);
		return result;
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x000ECD5C File Offset: 0x000EAF5C
	private void SetIndicators()
	{
		foreach (KeyValuePair<string, List<GameObject>> keyValuePair in this._questGiverIndicatorPool.pool)
		{
			List<GameObject> value = keyValuePair.Value;
			int num = 0;
			while (value != null && num < value.Count)
			{
				if (null != value[num])
				{
					bool active = this._hideIndicatorRequestCounter <= 0 && this._questGiverIndicatorsToDisplayFromPool.Contains(value[num]);
					value[num].SetActive(active);
				}
				num++;
			}
		}
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x000ECE2C File Offset: 0x000EB02C
	public void AttachIndicatorToExternal(GameObject attachTo)
	{
		GameStateDungeon gameState = GameStateManager.Instance.GetGameState<GameStateDungeon>();
		TaskBase currentTask = gameState.GetCurrentTask();
		QuestLine.eType lineType = (currentTask == null) ? QuestLine.eType.Main : currentTask.Line.Type;
		QuestLine.eDisplayType displayType = (currentTask == null) ? QuestLine.eDisplayType.Unknown : currentTask.Line.DisplayType;
		this.AttachIndicatorToGameObject(attachTo, StoryQuestGiverIndicator.eIndicatorType.TURN_IN, StoryQuestGiverIndicator.IndicatorPool.DetermineQuestGiverPrefabRequired(lineType, displayType));
	}

	// Token: 0x060027D2 RID: 10194 RVA: 0x000ECE8C File Offset: 0x000EB08C
	private void AttachIndicatorToMerchant(GameObject merchant, CharacterModel character, StoryQuestGiverIndicator.eIndicatorType type)
	{
		this.AttachIndicatorToGameObject(merchant, type, StoryQuestGiverIndicator.IndicatorPool.DetermineMerchantPrefabRequirement(type, character));
	}

	// Token: 0x060027D3 RID: 10195 RVA: 0x000ECEA0 File Offset: 0x000EB0A0
	private void AttachIndicatorToOpportunity(ActiveFusionOpportunity opp, StoryQuestGiverIndicator.eIndicatorType type)
	{
		GameObject gameObject = OpportunityController.FindGameObjectForOpportunity(opp);
		if (gameObject != null)
		{
			this.AttachIndicatorToGameObject(gameObject, type, StoryQuestGiverIndicator.IndicatorPool.DetermineOpportunityPrefabRequired(type, opp));
		}
		else if (this.retries < 5)
		{
			this.retries++;
			this.TryToHighlightNextFrame();
		}
	}

	// Token: 0x060027D4 RID: 10196 RVA: 0x000ECEF8 File Offset: 0x000EB0F8
	private void TryToHighlightNextFrame()
	{
		Coroutines.NextFrame(delegate
		{
			this.HighlightQuestGiverStatus();
		});
	}

	// Token: 0x060027D5 RID: 10197 RVA: 0x000ECF0C File Offset: 0x000EB10C
	private void AttachIndicatorToQuestGiver(QuestGiver questGiver, GameObject questGiverGameObject, StoryQuestGiverIndicator.eIndicatorType type, string indicatorPrefab)
	{
		if (null != questGiverGameObject && (type != StoryQuestGiverIndicator.eIndicatorType.REPEATABLE || !ExitStone.IsExitStone(questGiverGameObject)))
		{
			this._nextQuestGiverIndicator = this.AttachIndicatorToGameObject(questGiverGameObject, type, indicatorPrefab);
			this._nextQuestGiver = questGiver;
		}
	}

	// Token: 0x060027D6 RID: 10198 RVA: 0x000ECF54 File Offset: 0x000EB154
	private GameObject AttachIndicatorToGameObject(GameObject attachTo, StoryQuestGiverIndicator.eIndicatorType type, string prefabName)
	{
		KeyValuePair<StoryQuestGiverIndicator.eIndicatorType, GameObject> keyValuePair;
		if (this._currentlyWithAttachedIndicators.TryGetValue(attachTo, out keyValuePair))
		{
			if (keyValuePair.Key > type)
			{
				return keyValuePair.Value;
			}
			this._questGiverIndicatorsToDisplayFromPool.Remove(keyValuePair.Value);
			keyValuePair.Value.transform.parent = null;
		}
		GameObject gameObject = this.CreateOrRetrieveIndicator(prefabName);
		StoryQuestGiverIndicator.AttachChildIndicator(attachTo, gameObject);
		this._currentlyWithAttachedIndicators[attachTo] = new KeyValuePair<StoryQuestGiverIndicator.eIndicatorType, GameObject>(type, gameObject);
		return gameObject;
	}

	// Token: 0x060027D7 RID: 10199 RVA: 0x000ECFD8 File Offset: 0x000EB1D8
	private static void AttachChildIndicator(GameObject attachTo, GameObject childIndicator)
	{
		Transform transform = attachTo.transform;
		if (childIndicator.transform.parent != transform)
		{
			Transform transform2 = transform.Find("HUDAnchor");
			childIndicator.transform.parent = ((!(transform2 == null)) ? transform2 : transform);
		}
		Camera main = Camera.main;
		if (main != null)
		{
			Vector3 forward = -main.transform.forward;
			forward.y = 0f;
			childIndicator.transform.rotation = Quaternion.LookRotation(forward) * Quaternion.Euler(0f, 90f, 0f);
		}
		else
		{
			childIndicator.transform.localRotation = Quaternion.identity;
		}
		childIndicator.transform.localPosition = Vector3.zero;
	}

	// Token: 0x060027D8 RID: 10200 RVA: 0x000ED0AC File Offset: 0x000EB2AC
	private GameObject CreateOrRetrieveIndicator(string prefabName)
	{
		List<GameObject> list = null;
		this._questGiverIndicatorPool.RetrieveIndicatorsOfType(prefabName, out list);
		GameObject gameObject = list.Find((GameObject individualIdicatorInList) => null != individualIdicatorInList && !this._questGiverIndicatorsToDisplayFromPool.Contains(individualIdicatorInList));
		if (null == gameObject)
		{
			gameObject = StoryQuestGiverIndicator.CreateNewIndicator(prefabName);
			list.Add(gameObject);
		}
		this._questGiverIndicatorsToDisplayFromPool.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060027D9 RID: 10201 RVA: 0x000ED104 File Offset: 0x000EB304
	private static GameObject CreateNewIndicator(string prefabName)
	{
		UnityEngine.Object original = FusionLoader.Load(prefabName, eFileExtension.PREFAB);
		return UnityEngine.Object.Instantiate(original, Vector3.zero, Quaternion.identity) as GameObject;
	}

	// Token: 0x060027DA RID: 10202 RVA: 0x000ED130 File Offset: 0x000EB330
	private void OnPopulateZones(PopulateZonesPlayingEvent evt)
	{
		this._hideIndicatorRequestCounter = 0;
	}

	// Token: 0x060027DB RID: 10203 RVA: 0x000ED13C File Offset: 0x000EB33C
	private void OnLevelStart(LevelStartEvent e)
	{
		this.TryClearDeletedIndicators();
		this.retries = 0;
		this.HighlightQuestGiverStatus();
	}

	// Token: 0x060027DC RID: 10204 RVA: 0x000ED154 File Offset: 0x000EB354
	private void OnLevelEnd(LevelEndEvent evt)
	{
		this._questGiverIndicatorPool.ClearPoolOnDungeonEnd();
		this._externalNPCsToHighlight.Clear();
		this.ClearHighlightData();
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x000ED174 File Offset: 0x000EB374
	private void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		this.retries = 0;
		this.HighlightQuestGiverStatus();
	}

	// Token: 0x060027DE RID: 10206 RVA: 0x000ED184 File Offset: 0x000EB384
	private void OnStoryTaskEvent(StoryTaskEvent evt)
	{
		this.retries = 0;
		this.HighlightQuestGiverStatus();
	}

	// Token: 0x060027DF RID: 10207 RVA: 0x000ED194 File Offset: 0x000EB394
	private void OnOpportunitiesRefreshed(List<ActiveFusionOpportunity> opps)
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			this.retries = 0;
			this.HighlightQuestGiverStatus();
		}
	}

	// Token: 0x060027E0 RID: 10208 RVA: 0x000ED1B4 File Offset: 0x000EB3B4
	private void OnExitStoneAppearedEvent(ExitStoneAppearedEvent evt)
	{
		GameStateTown gameState = GameStateManager.Instance.GetGameState<GameStateTown>();
		if (gameState != null)
		{
			this.HighlightQuestGiverStatus();
		}
	}

	// Token: 0x060027E1 RID: 10209 RVA: 0x000ED1D8 File Offset: 0x000EB3D8
	private void OnCinematicEvent(CinematicEvent evt)
	{
		this.HideIndicators(evt.GetCinematicEventType() == CinematicEvent.CinematicEventType.starting);
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x000ED1EC File Offset: 0x000EB3EC
	private void OnDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.start)
		{
			this.HideIndicators(true);
		}
		else if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			this.HideIndicators(false);
		}
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x000ED224 File Offset: 0x000EB424
	private void TryClearDeletedIndicators()
	{
		this._questGiverIndicatorPool.TryClearDeletedIndicators();
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x000ED234 File Offset: 0x000EB434
	private void ClearHighlightData()
	{
		this._questGiverIndicatorsToDisplayFromPool.Clear();
		this._allQuestGivers.Clear();
		this._currentlyWithAttachedIndicators.Clear();
		this._nextQuestGiverIndicator = null;
		this._nextQuestGiver = null;
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x000ED268 File Offset: 0x000EB468
	private void GetQuestGiverGameObject(QuestGiver questGiver, OverworldRegionModel overworldRegion, ref GameObject obj)
	{
		obj = StoryQuestGiverManager.GetQuestGiverGameObject(questGiver, false);
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x000ED274 File Offset: 0x000EB474
	public bool HasQuestGiverIndicator(GameObject go)
	{
		return this._currentlyWithAttachedIndicators != null && this._currentlyWithAttachedIndicators.ContainsKey(go);
	}

	// Token: 0x0400319E RID: 12702
	private StoryQuestGiverIndicator.IndicatorPool _questGiverIndicatorPool = new StoryQuestGiverIndicator.IndicatorPool();

	// Token: 0x0400319F RID: 12703
	private HashSet<GameObject> _questGiverIndicatorsToDisplayFromPool = new HashSet<GameObject>();

	// Token: 0x040031A0 RID: 12704
	private HashSet<string> _allQuestGivers = new HashSet<string>();

	// Token: 0x040031A1 RID: 12705
	private Dictionary<GameObject, KeyValuePair<StoryQuestGiverIndicator.eIndicatorType, GameObject>> _currentlyWithAttachedIndicators = new Dictionary<GameObject, KeyValuePair<StoryQuestGiverIndicator.eIndicatorType, GameObject>>();

	// Token: 0x040031A2 RID: 12706
	private GameObject _nextQuestGiverIndicator;

	// Token: 0x040031A3 RID: 12707
	private QuestGiver _nextQuestGiver;

	// Token: 0x040031A4 RID: 12708
	private HashSet<GameObject> _externalNPCsToHighlight = new HashSet<GameObject>();

	// Token: 0x040031A5 RID: 12709
	private int retries;

	// Token: 0x040031A6 RID: 12710
	private int _hideIndicatorRequestCounter;

	// Token: 0x040031A7 RID: 12711
	private int _thisFrame = -1;

	// Token: 0x040031A8 RID: 12712
	private IEnumerator _highlightQuestGiverCoroutine;

	// Token: 0x020004C2 RID: 1218
	public enum eIndicatorType
	{
		// Token: 0x040031AA RID: 12714
		NONE = -1,
		// Token: 0x040031AB RID: 12715
		ACTIVE_NO_QUEST,
		// Token: 0x040031AC RID: 12716
		REPEATABLE,
		// Token: 0x040031AD RID: 12717
		AVAILABLE,
		// Token: 0x040031AE RID: 12718
		FAILED,
		// Token: 0x040031AF RID: 12719
		TURN_IN
	}

	// Token: 0x020004C3 RID: 1219
	private class IndicatorPool
	{
		// Token: 0x060027EA RID: 10218 RVA: 0x000ED2CC File Offset: 0x000EB4CC
		public static string GetDefaultPrefab()
		{
			return "Bundles/VFX/FX_QuestMarkerRepeatableMission";
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x000ED2D4 File Offset: 0x000EB4D4
		public static string DetermineOpportunityPrefabRequired(StoryQuestGiverIndicator.eIndicatorType type, ActiveFusionOpportunity opp)
		{
			if (type != StoryQuestGiverIndicator.eIndicatorType.REPEATABLE && type != StoryQuestGiverIndicator.eIndicatorType.AVAILABLE)
			{
				return StoryQuestGiverIndicator.IndicatorPool.GetDefaultPrefab();
			}
			switch (opp.Opportunity.Category)
			{
			case eOpportunityCategory.Cartel:
				return "Bundles/VFX/FX_QuestMarkerCartelOpportunity";
			case eOpportunityCategory.Imperial:
				return "Bundles/VFX/FX_QuestMarkerImperialOpportunity";
			case eOpportunityCategory.Battle:
				return "Bundles/VFX/FX_QuestMarkerBattleOpportunity";
			}
			return "Bundles/VFX/FX_QuestMarkerOpportunity";
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x000ED344 File Offset: 0x000EB544
		public static string DetermineQuestGiverPrefabRequired(List<TaskBase> tasks)
		{
			if (tasks != null && tasks.Count > 0)
			{
				for (int i = 0; i < tasks.Count; i++)
				{
					string text = StoryQuestGiverIndicator.IndicatorPool.DetermineQuestGiverPrefabRequired(tasks[i].Line.Type, tasks[i].Line.DisplayType);
					if (text != StoryQuestGiverIndicator.IndicatorPool.GetDefaultPrefab())
					{
						return text;
					}
				}
			}
			return StoryQuestGiverIndicator.IndicatorPool.GetDefaultPrefab();
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x000ED3BC File Offset: 0x000EB5BC
		public static string DetermineQuestGiverPrefabRequired(QuestLine.eType lineType, QuestLine.eDisplayType displayType)
		{
			switch (lineType)
			{
			case QuestLine.eType.ForceLight:
				return "Bundles/VFX/FX_ForceLight_Marker";
			case QuestLine.eType.ForceDark:
				return "Bundles/VFX/FX_ForceDark_Marker";
			case QuestLine.eType.ForceNeutral:
				return "Bundles/VFX/FX_LightSaber_Marker";
			default:
				if (lineType == QuestLine.eType.Main)
				{
					return "Bundles/VFX/FX_QuestMarkerStoryMission";
				}
				if (displayType == QuestLine.eDisplayType.Lando)
				{
					return "Bundles/VFX/FX_QuestMarkerLando";
				}
				return StoryQuestGiverIndicator.IndicatorPool.GetDefaultPrefab();
			}
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000ED418 File Offset: 0x000EB618
		public static string DetermineMerchantPrefabRequirement(StoryQuestGiverIndicator.eIndicatorType type, CharacterModel character)
		{
			if (type == StoryQuestGiverIndicator.eIndicatorType.AVAILABLE)
			{
				if (character.overrideIndicator != null && character.overrideIndicator.Value != null)
				{
					return character.overrideIndicator.PathWithoutExtension;
				}
				eMerchantType merchantType = character.merchantType;
				if (merchantType == eMerchantType.Trainer)
				{
					return "Bundles/VFX/FX_TrainerMarker";
				}
				if (merchantType == eMerchantType.Vendor)
				{
					return "Bundles/VFX/FX_VendorMarker";
				}
			}
			return StoryQuestGiverIndicator.IndicatorPool.GetDefaultPrefab();
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000ED484 File Offset: 0x000EB684
		public void RetrieveIndicatorsOfType(string prefabName, out List<GameObject> indicatorList)
		{
			if (!this.pool.TryGetValue(prefabName, out indicatorList))
			{
				indicatorList = new List<GameObject>();
				this.pool[prefabName] = indicatorList;
			}
			else
			{
				this.TryClearDeletedIndicators(indicatorList);
			}
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x000ED4C8 File Offset: 0x000EB6C8
		public void ClearPoolOnDungeonEnd()
		{
			this.TryClearDeletedIndicators();
			foreach (KeyValuePair<string, List<GameObject>> keyValuePair in this.pool)
			{
				List<GameObject> value = keyValuePair.Value;
				int num = 0;
				while (value != null && num < value.Count)
				{
					if (null != value[num])
					{
						value[num].transform.parent = null;
					}
					num++;
				}
			}
			this.pool.Clear();
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x000ED584 File Offset: 0x000EB784
		public void TryClearDeletedIndicators()
		{
			foreach (KeyValuePair<string, List<GameObject>> keyValuePair in this.pool)
			{
				List<GameObject> value = keyValuePair.Value;
				this.TryClearDeletedIndicators(value);
			}
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x000ED5F4 File Offset: 0x000EB7F4
		private void TryClearDeletedIndicators(List<GameObject> indicatorList)
		{
			if (indicatorList != null)
			{
				int i = 0;
				while (i < indicatorList.Count)
				{
					if (null == indicatorList[i])
					{
						indicatorList.RemoveAt(i);
					}
					else
					{
						i++;
					}
				}
			}
		}

		// Token: 0x040031B0 RID: 12720
		private const string defaultIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerRepeatableMission";

		// Token: 0x040031B1 RID: 12721
		private const string storyMissionIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerStoryMission";

		// Token: 0x040031B2 RID: 12722
		private const string opportunityIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerOpportunity";

		// Token: 0x040031B3 RID: 12723
		private const string battleOpportunityIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerBattleOpportunity";

		// Token: 0x040031B4 RID: 12724
		private const string cartelOpportunityIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerCartelOpportunity";

		// Token: 0x040031B5 RID: 12725
		private const string imperialOpportunityIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerImperialOpportunity";

		// Token: 0x040031B6 RID: 12726
		private const string forceLightMissionIndicatorPrefab = "Bundles/VFX/FX_ForceLight_Marker";

		// Token: 0x040031B7 RID: 12727
		private const string forceDarkMissionIndicatorPrefab = "Bundles/VFX/FX_ForceDark_Marker";

		// Token: 0x040031B8 RID: 12728
		private const string forceNeutralMissionIndicatorPrefab = "Bundles/VFX/FX_LightSaber_Marker";

		// Token: 0x040031B9 RID: 12729
		private const string landoMissionIndicatorPrefab = "Bundles/VFX/FX_QuestMarkerLando";

		// Token: 0x040031BA RID: 12730
		public Dictionary<string, List<GameObject>> pool = new Dictionary<string, List<GameObject>>();
	}
}
