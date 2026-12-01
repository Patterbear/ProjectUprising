using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000ADD RID: 2781
[System.Serializable]
public class TutorialComponent : MonoBehaviour, ITooltippable<TutorialEntry>, ITooltippable, IWindowable
{
	// Token: 0x140000F1 RID: 241
	// (add) Token: 0x06005503 RID: 21763 RVA: 0x001B67E8 File Offset: 0x001B49E8
	// (remove) Token: 0x06005504 RID: 21764 RVA: 0x001B6804 File Offset: 0x001B4A04
	public event System.Action onDestroyed;

	// Token: 0x17000D8A RID: 3466
	// (get) Token: 0x06005505 RID: 21765 RVA: 0x001B6820 File Offset: 0x001B4A20
	TutorialEntry ITooltippable<TutorialEntry>.TooltipData
	{
		get
		{
			TutorialEntry result;
			result.text = string.Empty;
			result.title = string.Empty;
			if (this.model == null)
			{
				this.model = TutorialCatalog.Instance.GetModel(base.gameObject.name.Replace("(Clone)", string.Empty));
			}
			if (this.model != null)
			{
				if (this._which >= 0 && this._which < this.model.tutorialEntry.Count)
				{
					return this.model.tutorialEntry[this._which];
				}
			}
			else
			{
				UnityEngine.Debug.LogError("Didn't Find Model = " + base.gameObject.name);
			}
			return result;
		}
	}

	// Token: 0x17000D8B RID: 3467
	// (get) Token: 0x06005506 RID: 21766 RVA: 0x001B68F0 File Offset: 0x001B4AF0
	public bool AutoOpenWindow
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D8C RID: 3468
	// (get) Token: 0x06005507 RID: 21767 RVA: 0x001B68F4 File Offset: 0x001B4AF4
	public bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D8D RID: 3469
	// (get) Token: 0x06005508 RID: 21768 RVA: 0x001B68F8 File Offset: 0x001B4AF8
	public bool IsFullscreenPopOver
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D8E RID: 3470
	// (get) Token: 0x06005509 RID: 21769 RVA: 0x001B68FC File Offset: 0x001B4AFC
	public bool RenderWorldWhileFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D8F RID: 3471
	// (get) Token: 0x0600550A RID: 21770 RVA: 0x001B6900 File Offset: 0x001B4B00
	public bool HasUIBlocker
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D90 RID: 3472
	// (get) Token: 0x0600550B RID: 21771 RVA: 0x001B6904 File Offset: 0x001B4B04
	public bool HasUIBlockerDim
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D91 RID: 3473
	// (get) Token: 0x0600550C RID: 21772 RVA: 0x001B6908 File Offset: 0x001B4B08
	public bool AlwaysOnTop
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D92 RID: 3474
	// (get) Token: 0x0600550D RID: 21773 RVA: 0x001B690C File Offset: 0x001B4B0C
	public bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D93 RID: 3475
	// (get) Token: 0x0600550E RID: 21774 RVA: 0x001B6910 File Offset: 0x001B4B10
	public float BackgroundUIFadeTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000D94 RID: 3476
	// (get) Token: 0x0600550F RID: 21775 RVA: 0x001B6918 File Offset: 0x001B4B18
	public bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000D95 RID: 3477
	// (get) Token: 0x06005510 RID: 21776 RVA: 0x001B691C File Offset: 0x001B4B1C
	// (set) Token: 0x06005511 RID: 21777 RVA: 0x001B6924 File Offset: 0x001B4B24
	public Window Window { get; set; }

	// Token: 0x17000D96 RID: 3478
	// (get) Token: 0x06005512 RID: 21778 RVA: 0x001B6930 File Offset: 0x001B4B30
	public List<UIPanel> Panels
	{
		get
		{
			return this._panels;
		}
	}

	// Token: 0x06005513 RID: 21779 RVA: 0x001B6938 File Offset: 0x001B4B38
	public void SetPage(int n)
	{
		if (this._page != n)
		{
			this._page = n;
			this.UpdateItems();
		}
	}

	// Token: 0x06005514 RID: 21780 RVA: 0x001B6954 File Offset: 0x001B4B54
	public int PageOf(GameObject go)
	{
		for (int i = 0; i < this.tutorialItems.Length; i++)
		{
			if (this.tutorialItems[i] == go)
			{
				return this.itemPage[i];
			}
		}
		return -1;
	}

	// Token: 0x06005515 RID: 21781 RVA: 0x001B6998 File Offset: 0x001B4B98
	private bool isOn(int n)
	{
		if (!this._isOn)
		{
			return false;
		}
		if (this._page == -1)
		{
			return true;
		}
		if (n >= this.itemPage.Length)
		{
			return true;
		}
		if (this.itemPage[n] == -1)
		{
			return true;
		}
		if (this.itemPage[n] < 0)
		{
			return this._page != Mathf.Abs(this.itemPage[n]);
		}
		return this._page == this.itemPage[n];
	}

	// Token: 0x06005516 RID: 21782 RVA: 0x001B6A18 File Offset: 0x001B4C18
	private bool isMaskOn(int n)
	{
		if (!this._isOn)
		{
			return false;
		}
		if (this._page == -1)
		{
			return true;
		}
		if (n >= this.maskPage.Length)
		{
			return true;
		}
		if (this.maskPage[n] == -1)
		{
			return true;
		}
		if (this.maskPage[n] < 0)
		{
			return this._page != Mathf.Abs(this.maskPage[n]);
		}
		return this._page == this.maskPage[n];
	}

	// Token: 0x06005517 RID: 21783 RVA: 0x001B6A98 File Offset: 0x001B4C98
	private void UpdateItems()
	{
		for (int i = 0; i < this.maskItems.Length; i++)
		{
			this.maskItems[i].SetActive(this.isMaskOn(i));
		}
		for (int j = 0; j < this.tutorialItems.Length; j++)
		{
			GameObject gameObject = this.tutorialItems[j];
			if (gameObject != null)
			{
				bool flag = this.isOn(j);
				gameObject.SetActive(flag);
				if (flag)
				{
					GameObject gameObject2 = gameObject.transform.Find("BG_TutorialSelected").gameObject;
					GameObject gameObject3 = gameObject.transform.Find("BG_Tutorial").gameObject;
					GameObject gameObject4 = gameObject3.transform.Find("Help_Marker").gameObject;
					if (this._which == j)
					{
						gameObject2.SetActive(true);
					}
					else
					{
						gameObject2.SetActive(false);
					}
					TutorialButton component = gameObject.GetComponent<TutorialButton>();
					if (component == null || component.QuestionMarkVisible)
					{
						gameObject4.SetActive(this._which == -1);
						Transform[] componentsInChildren = gameObject4.transform.GetComponentsInChildren<Transform>(true);
						foreach (Transform transform in componentsInChildren)
						{
							if (transform.gameObject.name == "BG_Marker")
							{
								transform.gameObject.SetActive(false);
							}
							else if (transform.gameObject.name == "FG_Marker")
							{
								transform.gameObject.SetActive(this._which == -1);
							}
						}
					}
					else
					{
						gameObject4.SetActive(false);
					}
				}
			}
		}
		this.ShowTutorial(this._which);
		if (this._isOn)
		{
			for (int l = 0; l < this.tutorialItems.Length; l++)
			{
				if (this.tutorialItems[l] != null && this.isOn(l))
				{
					GameObject gameObject5 = this.tutorialItems[l].transform.Find("BG_Tutorial").gameObject;
					UISprite component2 = gameObject5.GetComponent<UISprite>();
					if (this._which == l)
					{
						component2.enabled = false;
					}
					else
					{
						TutorialButton component3 = this.tutorialItems[l].GetComponent<TutorialButton>();
						component2.enabled = (!(component3 != null) || component3.OverlayVisible);
					}
				}
			}
		}
		if (this.helpButton != null)
		{
			this.helpButton.SetActive(this._isOn);
		}
		if (this.root != null)
		{
			this.root.SetActive(this._isOn);
		}
	}

	// Token: 0x06005518 RID: 21784 RVA: 0x001B6D58 File Offset: 0x001B4F58
	private void ShowTutorial(int newTutorial)
	{
		if (newTutorial == this._shownTutorial)
		{
			return;
		}
		if (this._shownTutorial != -1)
		{
			GameObject gameObject = this.tutorialItems[this._shownTutorial].transform.Find("BG_Tutorial").gameObject;
			TooltipHandler component = gameObject.GetComponent<TooltipHandler>();
			component.HideTip();
		}
		this._shownTutorial = newTutorial;
		if (this._shownTutorial != -1)
		{
			GameObject gameObject2 = this.tutorialItems[this._shownTutorial].transform.Find("BG_Tutorial").gameObject;
			TooltipHandler component2 = gameObject2.GetComponent<TooltipHandler>();
			component2.ShowTip();
		}
	}

	// Token: 0x06005519 RID: 21785 RVA: 0x001B6DF0 File Offset: 0x001B4FF0
	public void Start()
	{
		if (this.root != null)
		{
			UIPanel component = this.root.GetComponent<UIPanel>();
			if (component != null)
			{
				this.Panels.Add(component);
			}
		}
		for (int i = 0; i < this.tutorialItems.Length; i++)
		{
			if (this.tutorialItems[i] != null)
			{
				GameObject gameObject = this.tutorialItems[i].transform.Find("BG_TutorialSelected").gameObject;
				GameObject gameObject2 = this.tutorialItems[i].transform.Find("BG_Tutorial").gameObject;
				UIEventTrigger component2 = gameObject.GetComponent<UIEventTrigger>();
				if (component2 == null)
				{
					UnityEngine.Debug.LogError("No EventTrigger on BG_TutorialSelected " + this.tutorialItems[i]);
				}
				else
				{
					int nLocal = i;
					component2.onPress = new List<EventDelegate>();
					EventDelegate.Add(component2.onPress, delegate()
					{
						this.ClickTutorial(this.tutorialItems[nLocal]);
					});
				}
				component2 = gameObject2.GetComponent<UIEventTrigger>();
				if (component2 == null)
				{
					UnityEngine.Debug.LogError("No eventtrigger on BG_Tutorial " + this.tutorialItems[i]);
				}
				else
				{
					int nLocal = i;
					component2.onPress = new List<EventDelegate>();
					EventDelegate.Add(component2.onPress, delegate()
					{
						this.ClickTutorial(this.tutorialItems[nLocal]);
					});
				}
				if (gameObject.GetComponent<BoxCollider>() == null)
				{
					UnityEngine.Debug.LogError("No Box Collider on BG_TutorialSelected " + this.tutorialItems[i]);
				}
				if (gameObject2.GetComponent<BoxCollider>() == null)
				{
					UnityEngine.Debug.LogError("No Box Collider on BG_Tutorial " + this.tutorialItems[i]);
				}
			}
		}
		this.UpdateItems();
	}

	// Token: 0x0600551A RID: 21786 RVA: 0x001B6FCC File Offset: 0x001B51CC
	public void ClickTutorial(GameObject obj)
	{
		int which = this._which;
		if (which != -1)
		{
			this._which = -1;
		}
		else
		{
			for (int i = 0; i < this.tutorialItems.Length; i++)
			{
				if (this.tutorialItems[i] != null && obj.GetInstanceID() == this.tutorialItems[i].GetInstanceID())
				{
					for (int j = 0; j < this.TutorialButtonMap.Count; j++)
					{
						TutorialComponent.TutorialButtonMapping tutorialButtonMapping = this.TutorialButtonMap[j];
						if (!tutorialButtonMapping.TutorialButton.QuestionMarkVisible && tutorialButtonMapping.TutorialButton.HasA(obj))
						{
							return;
						}
					}
					this._which = i;
				}
			}
		}
		this.UpdateItems();
	}

	// Token: 0x0600551B RID: 21787 RVA: 0x001B7090 File Offset: 0x001B5290
	public void ClickQuestion()
	{
		this._isOn = !this._isOn;
		this._which = -1;
		this.UpdateItems();
		EventManager.instance.Raise(new HelpButtonPressedEvent());
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.HelpButtonPressed));
		if (this._isOn)
		{
			if (this.Window == null)
			{
				new Window(this).Open();
			}
			else
			{
				this.Window.Open();
			}
		}
		else if (this.Window != null)
		{
			this.Window.Close();
		}
	}

	// Token: 0x0600551C RID: 21788 RVA: 0x001B7128 File Offset: 0x001B5328
	public void TurnOffTutorials()
	{
		if (this._isOn)
		{
			this.ClickQuestion();
		}
	}

	// Token: 0x0600551D RID: 21789 RVA: 0x001B713C File Offset: 0x001B533C
	protected void OnDestroy()
	{
		if (this.Window != null)
		{
			this.Window.Close();
		}
	}

	// Token: 0x0600551E RID: 21790 RVA: 0x001B7158 File Offset: 0x001B5358
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x0600551F RID: 21791 RVA: 0x001B715C File Offset: 0x001B535C
	private void OnUnhandledBackButton(UnhandledBackButtonEvent evt)
	{
		if (this._isOn)
		{
			if (this._which == -1)
			{
				this._isOn = false;
				if (this.Window != null)
				{
					this.Window.Close();
				}
			}
			else
			{
				this._which = -1;
			}
			evt.Use();
			this.UpdateItems();
		}
	}

	// Token: 0x06005520 RID: 21792 RVA: 0x001B71B8 File Offset: 0x001B53B8
	public Coroutine PlayOnOpened()
	{
		return Coroutines.Run(this.OnOpened());
	}

	// Token: 0x06005521 RID: 21793 RVA: 0x001B71C8 File Offset: 0x001B53C8
	public IEnumerator OnOpened()
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnUnhandledBackButton), true);
		yield break;
	}

	// Token: 0x06005522 RID: 21794 RVA: 0x001B71E4 File Offset: 0x001B53E4
	public Coroutine PlayOnClosed()
	{
		return Coroutines.Run(this.OnClosed());
	}

	// Token: 0x06005523 RID: 21795 RVA: 0x001B71F4 File Offset: 0x001B53F4
	public IEnumerator OnClosed()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnUnhandledBackButton));
		yield break;
	}

	// Token: 0x06005524 RID: 21796 RVA: 0x001B7210 File Offset: 0x001B5410
	public void Show(bool isShowing, float uiFadeTime)
	{
	}

	// Token: 0x06005525 RID: 21797 RVA: 0x001B7214 File Offset: 0x001B5414
	public void WillShow()
	{
	}

	// Token: 0x06005526 RID: 21798 RVA: 0x001B7218 File Offset: 0x001B5418
	public bool TakeBackButtonAction()
	{
		return false;
	}

	// Token: 0x06005527 RID: 21799 RVA: 0x001B721C File Offset: 0x001B541C
	public TutorialButton GetTutorialButtonFor(GameObject gameButton)
	{
		for (int i = 0; i < this.TutorialButtonMap.Count; i++)
		{
			TutorialComponent.TutorialButtonMapping tutorialButtonMapping = this.TutorialButtonMap[i];
			if (tutorialButtonMapping.GameButton == gameButton && this.PageOf(tutorialButtonMapping.TutorialButton.gameObject) == this._page)
			{
				return tutorialButtonMapping.TutorialButton;
			}
		}
		return null;
	}

	// Token: 0x04005A12 RID: 23058
	private const int Unselected = -1;

	// Token: 0x04005A13 RID: 23059
	private const int ShowAll = -1;

	// Token: 0x04005A14 RID: 23060
	private List<UIPanel> _panels = new List<UIPanel>();

	// Token: 0x04005A15 RID: 23061
	private bool _isOn;

	// Token: 0x04005A16 RID: 23062
	private int _which = -1;

	// Token: 0x04005A17 RID: 23063
	private int _shownTutorial = -1;

	// Token: 0x04005A18 RID: 23064
	private int _page = -1;

	// Token: 0x04005A19 RID: 23065
	public GameObject[] tutorialItems = new GameObject[0];

	// Token: 0x04005A1A RID: 23066
	public int[] itemPage = new int[0];

	// Token: 0x04005A1B RID: 23067
	public GameObject[] maskItems = new GameObject[0];

	// Token: 0x04005A1C RID: 23068
	public int[] maskPage = new int[0];

	// Token: 0x04005A1D RID: 23069
	public GameObject helpButton;

	// Token: 0x04005A1E RID: 23070
	public GameObject root;

	// Token: 0x04005A1F RID: 23071
	private TutorialModel model;

	// Token: 0x04005A20 RID: 23072
	public List<TutorialComponent.TutorialButtonMapping> TutorialButtonMap = new List<TutorialComponent.TutorialButtonMapping>();

	// Token: 0x02000ADE RID: 2782
	[System.Serializable]
	public class TutorialButtonMapping
	{
		// Token: 0x04005A23 RID: 23075
		public TutorialButton TutorialButton;

		// Token: 0x04005A24 RID: 23076
		public GameObject GameButton;
	}
}
