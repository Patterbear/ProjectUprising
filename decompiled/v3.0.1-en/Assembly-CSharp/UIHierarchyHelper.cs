using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200044F RID: 1103
public class UIHierarchyHelper : HierarchyHelper
{
	// Token: 0x1400005E RID: 94
	// (add) Token: 0x06002375 RID: 9077 RVA: 0x000D7DB4 File Offset: 0x000D5FB4
	// (remove) Token: 0x06002376 RID: 9078 RVA: 0x000D7DD0 File Offset: 0x000D5FD0
	public event Action onHudCurrenciesUnfrozen;

	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x06002377 RID: 9079 RVA: 0x000D7DEC File Offset: 0x000D5FEC
	// (set) Token: 0x06002378 RID: 9080 RVA: 0x000D7DF4 File Offset: 0x000D5FF4
	public static UIHierarchyHelper Instance { get; private set; }

	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x06002379 RID: 9081 RVA: 0x000D7DFC File Offset: 0x000D5FFC
	// (set) Token: 0x0600237A RID: 9082 RVA: 0x000D7E04 File Offset: 0x000D6004
	public UICamera MainUICamera { get; private set; }

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x0600237B RID: 9083 RVA: 0x000D7E10 File Offset: 0x000D6010
	public bool AreHudCurrenciesFrozen
	{
		get
		{
			return this._hudCurrenciesFrozen;
		}
	}

	// Token: 0x0600237C RID: 9084 RVA: 0x000D7E18 File Offset: 0x000D6018
	public void FreezeHudCurrencies()
	{
		this._hudCurrenciesFrozen = true;
	}

	// Token: 0x0600237D RID: 9085 RVA: 0x000D7E24 File Offset: 0x000D6024
	public void UnfreezeHudCurrencies()
	{
		this._hudCurrenciesFrozen = false;
		if (this.onHudCurrenciesUnfrozen != null)
		{
			this.onHudCurrenciesUnfrozen();
		}
	}

	// Token: 0x0600237E RID: 9086 RVA: 0x000D7E44 File Offset: 0x000D6044
	public void EnableUIInteraction(bool enable)
	{
		UICamera uicamera = UICamera.FindCameraForLayer(LayerMask.NameToLayer("NewUI"));
		if (uicamera != null)
		{
			uicamera.eventReceiverMask = ((!enable) ? 0 : this._defaultUILayers);
		}
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x000D7E8C File Offset: 0x000D608C
	public void CreateHUDElement(eHUDElement element)
	{
		if (GlobalUIData.Instance.uiHudElementModels[(int)element].instances == null || GlobalUIData.Instance.uiHudElementModels[(int)element].instances.Length == 0)
		{
			this.LoadAndPlace(GlobalUIData.Instance.uiHudElementModels[(int)element]);
		}
	}

	// Token: 0x06002380 RID: 9088 RVA: 0x000D7EE8 File Offset: 0x000D60E8
	public GameObject[] GetHUDElement(eHUDElement element)
	{
		return GlobalUIData.Instance.uiHudElementModels[(int)element].instances;
	}

	// Token: 0x06002381 RID: 9089 RVA: 0x000D7F00 File Offset: 0x000D6100
	public GameObject GetFirstHUDElement(eHUDElement element)
	{
		GameObject[] hudelement = this.GetHUDElement(element);
		return (hudelement != null && hudelement.Length != 0) ? hudelement[0] : null;
	}

	// Token: 0x06002382 RID: 9090 RVA: 0x000D7F2C File Offset: 0x000D612C
	public GameObject GetScreen(eScreens screen)
	{
		if (this._screenToGO.ContainsKey(screen))
		{
			return this._screenToGO[screen];
		}
		return null;
	}

	// Token: 0x06002383 RID: 9091 RVA: 0x000D7F50 File Offset: 0x000D6150
	public bool WasShown(UIHierarchyHelper.eContainers container)
	{
		return this._containersShown.ContainsKey(container) && this._containersShown[container];
	}

	// Token: 0x06002384 RID: 9092 RVA: 0x000D7F74 File Offset: 0x000D6174
	public void ShowContainers(UIHierarchyHelper.eContainers containerTypes, bool show, float alphaFadeTime)
	{
		if (show && UIWindowingSystem.Instance.IsFullScreenUp)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		if ((containerTypes & UIHierarchyHelper.eContainers.Dynamic) != (UIHierarchyHelper.eContainers)0)
		{
			list.Add(this.dynamicContainer);
		}
		if ((containerTypes & UIHierarchyHelper.eContainers.HUD_Dynamic) != (UIHierarchyHelper.eContainers)0)
		{
			list.Add(this.hudDynamicContainer);
		}
		if ((containerTypes & UIHierarchyHelper.eContainers.HUD_Static) != (UIHierarchyHelper.eContainers)0)
		{
			list.Add(this.hudStaticContainer);
		}
		for (int i = 0; i < list.Count; i++)
		{
			UITweener component = list[i].GetComponent<UITweener>();
			UIPanel component2 = list[i].GetComponent<UIPanel>();
			if (alphaFadeTime > 0f)
			{
				component.duration = alphaFadeTime;
				TweenAlpha tweenAlpha = (TweenAlpha)component;
				if (show)
				{
					if (null != tweenAlpha && null != component2)
					{
						tweenAlpha.from = 1f;
						tweenAlpha.to = Mathf.Max(0f, component2.alpha);
					}
					component.PlayReverse();
				}
				else
				{
					if (null != tweenAlpha && null != component2)
					{
						tweenAlpha.from = Mathf.Min(1f, component2.alpha);
						tweenAlpha.to = 0f;
					}
					component.PlayForward();
				}
			}
			else
			{
				component.enabled = false;
				component2.alpha = ((!show) ? 0f : 1f);
				component2.Refresh();
			}
		}
	}

	// Token: 0x06002385 RID: 9093 RVA: 0x000D80E0 File Offset: 0x000D62E0
	public void ShowRegularHUD(bool show, float alphaFadeTime = 1f)
	{
		UIWindowingSystem.Instance.ShowRegularHUD(show, alphaFadeTime);
		this._containersShown[UIHierarchyHelper.eContainers.HUD_Dynamic] = show;
		this._containersShown[UIHierarchyHelper.eContainers.HUD_Static] = show;
		this._containersShown[UIHierarchyHelper.eContainers.Dynamic] = show;
		this.ShowContainers(UIHierarchyHelper.eContainers.HUD_Static | UIHierarchyHelper.eContainers.HUD_Dynamic | UIHierarchyHelper.eContainers.Dynamic, show, alphaFadeTime);
	}

	// Token: 0x06002386 RID: 9094 RVA: 0x000D812C File Offset: 0x000D632C
	public GameObject LoadAndPlaceScreen(string resourcePath)
	{
		return this.LoadAndPlace(resourcePath, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
	}

	// Token: 0x06002387 RID: 9095 RVA: 0x000D8140 File Offset: 0x000D6340
	public GameObject LoadAndPlace(string resourcePath, UIHierarchyHelper.eUIType type, UIAnchor.Side? side, bool forced = false)
	{
		if (!forced && UIUtils.IsLoadingScreenUp)
		{
			return null;
		}
		return base.LoadAndPlace(resourcePath, this.ResolvePosition(type, side));
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x000D8170 File Offset: 0x000D6370
	public GameObject LoadAndPlace(GameObject prefab, UIHierarchyHelper.eUIType type, UIAnchor.Side? side)
	{
		if (UIUtils.IsLoadingScreenUp)
		{
			return null;
		}
		return this.LoadAndPlace(prefab, this.ResolvePosition(type, side));
	}

	// Token: 0x06002389 RID: 9097 RVA: 0x000D8190 File Offset: 0x000D6390
	public void Place(GameObject instance, UIHierarchyHelper.eUIType type, UIAnchor.Side? side)
	{
		base.Place(instance, this.ResolvePosition(type, side));
	}

	// Token: 0x0600238A RID: 9098 RVA: 0x000D81A4 File Offset: 0x000D63A4
	public void PlayUIAnimation(int tweenGroup = 10, float delayTime = 0.5f)
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, tweenGroup, true);
		List<GameObject> allGameObjects = uitweenActivator.GetAllGameObjects();
		foreach (GameObject gameObject in allGameObjects)
		{
			UIWidget component = gameObject.GetComponent<UIWidget>();
			if (component != null)
			{
				component.alpha = 0f;
			}
		}
		uitweenActivator.SetDelayTime(delayTime);
		uitweenActivator.PlayForward();
	}

	// Token: 0x0600238B RID: 9099 RVA: 0x000D8244 File Offset: 0x000D6444
	public IEnumerator WaitForLoadAndPlace()
	{
		yield return null;
		yield return null;
		yield break;
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x000D8258 File Offset: 0x000D6458
	protected override Transform ResolvePosition(HierarchyPositionData positionData)
	{
		UIHierarchyPositionData uihierarchyPositionData = (UIHierarchyPositionData)positionData;
		return this.ResolvePosition(uihierarchyPositionData.uiType, new UIAnchor.Side?(uihierarchyPositionData.side));
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x000D8284 File Offset: 0x000D6484
	protected override HierarchyHelper.DynamicPrefabData[] GetAllPrefabData()
	{
		List<HierarchyHelper.DynamicPrefabData> list = new List<HierarchyHelper.DynamicPrefabData>();
		list.AddRange(GlobalUIData.Instance.uiHudElementModels);
		list.AddRange(GlobalUIData.Instance.uiLoadedOnStartup);
		return list.ToArray();
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x000D82C0 File Offset: 0x000D64C0
	protected override void OnLoadAndPlace(GameObject placed)
	{
		if (placed == null)
		{
			return;
		}
		IWindowable windowable = (IWindowable)placed.GetComponent(typeof(IWindowable));
		if (windowable != null)
		{
			windowable.Window = new Window(windowable);
			if (windowable is FusionScreenUI)
			{
				eScreens screenType = ((FusionScreenUI)windowable).screenType;
				this._screenToGO[screenType] = ((FusionScreenUI)windowable).gameObject;
			}
		}
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x000D8330 File Offset: 0x000D6530
	protected override void OnAboutToReload(bool closeAll)
	{
		if (closeAll)
		{
			UIWindowingSystem.Instance.CloseAllWindows(true);
			UIWindowingSystem.Instance.ClearEnstackQueue();
		}
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x000D8350 File Offset: 0x000D6550
	protected override void OnReload()
	{
		this.dynamicContainer.GetComponent<UIPanel>().RebuildAllDrawCalls();
		this.hudDynamicContainer.GetComponent<UIPanel>().RebuildAllDrawCalls();
		this.hudStaticContainer.GetComponent<UIPanel>().RebuildAllDrawCalls();
		UIHierarchyHelper.Instance.ShowContainers(UIHierarchyHelper.eContainers.HUD_Static | UIHierarchyHelper.eContainers.HUD_Dynamic | UIHierarchyHelper.eContainers.Dynamic, true, 0f);
		this._containersShown.Clear();
		this._containersShown[UIHierarchyHelper.eContainers.Dynamic] = true;
		this._containersShown[UIHierarchyHelper.eContainers.HUD_Dynamic] = true;
		this._containersShown[UIHierarchyHelper.eContainers.HUD_Static] = true;
	}

	// Token: 0x06002391 RID: 9105 RVA: 0x000D83D0 File Offset: 0x000D65D0
	private void Awake()
	{
		if (UIHierarchyHelper.Instance == null)
		{
			UIHierarchyHelper.Instance = this;
		}
		this.MainUICamera = base.GetComponentInChildren<UICamera>();
		float num = (float)Screen.width / (float)Screen.height;
		if (num > 1.35f)
		{
			UIRoot component = base.GetComponent<UIRoot>();
			component.minimumHeight = this.rootMinimumHeight;
			component.maximumHeight = this.rootMaximumHeight;
		}
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		this.LoadAnchors(this.hudStaticContainer, this._staticHudAnchorMap, ref this._staticHudNoAnchor);
		this.LoadAnchors(this.hudDynamicContainer, this._dynamicHudAnchorMap, ref this._dynamicHudNoAnchor);
		this.LoadAnchors(this.dynamicContainer, this._dynamicAnchorMap, ref this._dynamicNoAnchor);
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent), 0);
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuest), 0);
	}

	// Token: 0x06002392 RID: 9106 RVA: 0x000D84B8 File Offset: 0x000D66B8
	private IEnumerator Start()
	{
		UIWindowingSystem.Instance.onWindowCloses += this.OnWindowCloses;
		yield return null;
		foreach (UIAnchor anchor in base.GetComponentsInChildren<UIAnchor>())
		{
			anchor.runOnlyOnce = true;
		}
		yield break;
	}

	// Token: 0x06002393 RID: 9107 RVA: 0x000D84D4 File Offset: 0x000D66D4
	private Transform ResolvePosition(UIHierarchyHelper.eUIType uiType, UIAnchor.Side? side)
	{
		Transform result = null;
		switch (uiType)
		{
		case UIHierarchyHelper.eUIType.HUD_Static:
			result = ((side == null) ? this._staticHudNoAnchor : this._staticHudAnchorMap[side.Value]);
			break;
		case UIHierarchyHelper.eUIType.Dynamic:
			result = ((side == null) ? this._dynamicNoAnchor : this._dynamicAnchorMap[side.Value]);
			break;
		case UIHierarchyHelper.eUIType.NewPanel:
		{
			AutoClosingContainer autoClosingContainer = NGUITools.AddChild<AutoClosingContainer>(this.dynamicContainer.transform.parent.gameObject);
			if (side == null)
			{
				result = autoClosingContainer.transform;
			}
			else
			{
				UIAnchor uianchor = NGUITools.AddChild<UIAnchor>(autoClosingContainer.gameObject);
				uianchor.side = side.Value;
				uianchor.gameObject.AddComponent<AutoClosingContainer>();
				uianchor.uiCamera = UICamera.mainCamera;
				result = uianchor.transform;
			}
			break;
		}
		case UIHierarchyHelper.eUIType.None:
			result = this.dynamicContainer.transform.parent;
			break;
		case UIHierarchyHelper.eUIType.HUD_Dynamic:
			result = ((side == null) ? this._dynamicHudNoAnchor : this._dynamicHudAnchorMap[side.Value]);
			break;
		}
		return result;
	}

	// Token: 0x06002394 RID: 9108 RVA: 0x000D861C File Offset: 0x000D681C
	private void OnWindowCloses(Window window)
	{
		if (window.windowable != null && window.windowable is FusionScreenUI)
		{
			eScreens screenType = ((FusionScreenUI)window.windowable).screenType;
			this._screenToGO.Remove(screenType);
			EventManager.instance.Raise(new ScreenClosedEvent(screenType));
		}
	}

	// Token: 0x06002395 RID: 9109 RVA: 0x000D8674 File Offset: 0x000D6874
	private void LoadAnchors(GameObject container, Dictionary<UIAnchor.Side, Transform> dic, ref Transform noAnchorGo)
	{
		if (container != null)
		{
			UIAnchor[] componentsInChildren = container.GetComponentsInChildren<UIAnchor>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				dic[componentsInChildren[i].side] = componentsInChildren[i].transform;
			}
			noAnchorGo = container.transform.FindChild("NoAnchorHuds");
		}
	}

	// Token: 0x06002396 RID: 9110 RVA: 0x000D86D0 File Offset: 0x000D68D0
	private void OnDestroy()
	{
		if (UIWindowingSystem.Instance != null)
		{
			UIWindowingSystem.Instance.onWindowCloses -= this.OnWindowCloses;
		}
		if (UIHierarchyHelper.Instance == this)
		{
			UIHierarchyHelper.Instance = null;
		}
		EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent));
	}

	// Token: 0x06002397 RID: 9111 RVA: 0x000D8730 File Offset: 0x000D6930
	private void OnCinematicEvent(CinematicEvent e)
	{
		if (e.GetSwitches().ShouldHideUIDuringCinematic())
		{
			if (e.GetCinematicEventType() == CinematicEvent.CinematicEventType.starting)
			{
				UIWindowingSystem.Instance.CloseAllWindows(true);
				this.ShowRegularHUD(false, 1f);
			}
			else if (e.GetCinematicEventType() == CinematicEvent.CinematicEventType.ending)
			{
				this.ShowRegularHUD(true, 1f);
			}
		}
	}

	// Token: 0x06002398 RID: 9112 RVA: 0x000D878C File Offset: 0x000D698C
	private void OnStoryQuest(StoryQuestEvent evt)
	{
		if (evt.GetEventType() == StoryQuestEvent.EventType.completeQuestLine)
		{
			base.Reload(false, false, false);
		}
	}

	// Token: 0x04002FAE RID: 12206
	public int rootMinimumHeight = 1356;

	// Token: 0x04002FAF RID: 12207
	public int rootMaximumHeight = 1536;

	// Token: 0x04002FB0 RID: 12208
	public GameObject dynamicContainer;

	// Token: 0x04002FB1 RID: 12209
	public GameObject hudStaticContainer;

	// Token: 0x04002FB2 RID: 12210
	public GameObject hudDynamicContainer;

	// Token: 0x04002FB3 RID: 12211
	private Dictionary<UIHierarchyHelper.eContainers, bool> _containersShown = new Dictionary<UIHierarchyHelper.eContainers, bool>();

	// Token: 0x04002FB4 RID: 12212
	private Dictionary<UIAnchor.Side, Transform> _staticHudAnchorMap = new Dictionary<UIAnchor.Side, Transform>();

	// Token: 0x04002FB5 RID: 12213
	private Dictionary<UIAnchor.Side, Transform> _dynamicHudAnchorMap = new Dictionary<UIAnchor.Side, Transform>();

	// Token: 0x04002FB6 RID: 12214
	private Dictionary<UIAnchor.Side, Transform> _dynamicAnchorMap = new Dictionary<UIAnchor.Side, Transform>();

	// Token: 0x04002FB7 RID: 12215
	private Dictionary<eScreens, GameObject> _screenToGO = new Dictionary<eScreens, GameObject>();

	// Token: 0x04002FB8 RID: 12216
	private Transform _dynamicNoAnchor;

	// Token: 0x04002FB9 RID: 12217
	private Transform _staticHudNoAnchor;

	// Token: 0x04002FBA RID: 12218
	private Transform _dynamicHudNoAnchor;

	// Token: 0x04002FBB RID: 12219
	public LayerMask _defaultUILayers;

	// Token: 0x04002FBC RID: 12220
	private bool _hudCurrenciesFrozen;

	// Token: 0x02000450 RID: 1104
	public enum eUIType
	{
		// Token: 0x04002FC1 RID: 12225
		HUD_Static,
		// Token: 0x04002FC2 RID: 12226
		Dynamic,
		// Token: 0x04002FC3 RID: 12227
		NewPanel,
		// Token: 0x04002FC4 RID: 12228
		None,
		// Token: 0x04002FC5 RID: 12229
		HUD_Dynamic
	}

	// Token: 0x02000451 RID: 1105
	[Flags]
	public enum eContainers
	{
		// Token: 0x04002FC7 RID: 12231
		HUD_Static = 1,
		// Token: 0x04002FC8 RID: 12232
		HUD_Dynamic = 2,
		// Token: 0x04002FC9 RID: 12233
		Dynamic = 4
	}
}
