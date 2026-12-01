using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A0F RID: 2575
public class UINewsTemplate : MonoBehaviour
{
	// Token: 0x06004E86 RID: 20102 RVA: 0x001938B0 File Offset: 0x00191AB0
	public static UINewsTemplate Create(DynamicEventEntryData data, System.Action onDoneLoading)
	{
		UINewsTemplate.eTemplateTheme theme = UINewsTemplate.ParseTemplateTheme(data.TemplateName);
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Assets.Load<GameObject>(UINewsTemplate.TemplateStyleToPrefabPath(data.Type, theme)));
		if (gameObject != null)
		{
			UINewsTemplate component = gameObject.GetComponent<UINewsTemplate>();
			component.Type = data.Type;
			component.Theme = theme;
			component.SetModel(data, onDoneLoading);
			return component;
		}
		return null;
	}

	// Token: 0x17000CCA RID: 3274
	// (get) Token: 0x06004E87 RID: 20103 RVA: 0x00193914 File Offset: 0x00191B14
	// (set) Token: 0x06004E88 RID: 20104 RVA: 0x0019391C File Offset: 0x00191B1C
	public DynamicEventData.eEventType Type { get; private set; }

	// Token: 0x17000CCB RID: 3275
	// (get) Token: 0x06004E89 RID: 20105 RVA: 0x00193928 File Offset: 0x00191B28
	// (set) Token: 0x06004E8A RID: 20106 RVA: 0x00193930 File Offset: 0x00191B30
	public UINewsTemplate.eTemplateTheme Theme { get; private set; }

	// Token: 0x06004E8B RID: 20107 RVA: 0x0019393C File Offset: 0x00191B3C
	public void SetModel(DynamicEventEntryData data, System.Action onDoneLoading)
	{
		this._currentlyLoading = true;
		this._data = data;
		if (this.subjectLabel != null)
		{
			if (data.Data.ContainsKey("title"))
			{
				this.subjectLabel.LiteralText = Dot.String("title", data.Data, string.Empty);
			}
			else
			{
				this.subjectLabel.gameObject.SetActive(false);
			}
		}
		int i = 0;
		int num = this.lines.Length;
		while (i < num)
		{
			string text = "line" + (i + 1) + string.Empty;
			if (!(this.lines[i] == null))
			{
				UILabel uilabel = this.lines[i];
				if (!data.Data.ContainsKey(text))
				{
					uilabel.gameObject.SetActive(false);
				}
				else
				{
					uilabel.depth = 1;
					string text2 = Dot.String(text, data.Data, string.Empty);
					uilabel.LiteralText = text2;
					string text3 = "line" + (i + 1) + "Link";
					if (data.Data.ContainsKey(text3) || text2.Contains("[url="))
					{
						UINewsLine uinewsLine = uilabel.gameObject.GetComponent<UINewsLine>();
						if (uinewsLine == null)
						{
							uinewsLine = uilabel.gameObject.AddComponent<UINewsLine>();
						}
						UINewsTemplate.Link link = new UINewsTemplate.Link(Dot.String(text3, data.Data, string.Empty));
						uinewsLine.SetLink(link);
					}
				}
			}
			i++;
		}
		int j = 0;
		int num2 = this.textures.Length;
		while (j < num2)
		{
			if (!(this.textures[j] == null))
			{
				string text4 = "icons" + j;
				UITextureAsync uitextureAsync = (UITextureAsync)this.textures[j];
				if (!data.Data.ContainsKey(text4))
				{
					NGUITools.SetActive(uitextureAsync.transform.parent.gameObject, false);
				}
				else
				{
					string[] array = Dot.String(text4, data.Data, string.Empty).Split(new char[]
					{
						':'
					});
					if (array.Length > 1)
					{
						int id = int.Parse(array[1]);
						if (array[0] == "s")
						{
							SpiritModel model = SpiritCatalog.Instance.GetModel(id);
							if (model != null)
							{
								this._numberOfTexturesLoading++;
								EventDelegate.Add(uitextureAsync.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
								uitextureAsync.LoadMainTexture(model.TexturePath);
							}
							else
							{
								NGUITools.SetActive(uitextureAsync.transform.parent.gameObject, false);
							}
						}
						else if (array[0] == "i")
						{
							ItemModel model2 = ItemCatalog.Instance.GetModel(id);
							if (model2 != null)
							{
								eGender gender = CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender;
								this._numberOfTexturesLoading++;
								EventDelegate.Add(uitextureAsync.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
								uitextureAsync.LoadMainTexture((gender != eGender.Female) ? model2.itemArt.iconMaleRef.fileName : model2.itemArt.iconFemaleRef.fileName);
							}
							else
							{
								NGUITools.SetActive(uitextureAsync.transform.parent.gameObject, false);
							}
						}
						else
						{
							NGUITools.SetActive(uitextureAsync.transform.parent.gameObject, false);
						}
					}
				}
			}
			j++;
		}
		if (this.startTimeLabel != null)
		{
			this.startTimeLabel.gameObject.SetActive(false);
		}
		if (this._data.HideMotdTimer)
		{
			this.timeRemainingLabel.gameObject.SetActive(false);
		}
		else
		{
			this.SetTimeRemaining(data.EndTime, string.Empty);
		}
		if (this.background != null)
		{
			UITextureAsync uitextureAsync2 = (UITextureAsync)this.background;
			if (data.Data.ContainsKey("backgroundImage"))
			{
				this._numberOfTexturesLoading++;
				EventDelegate.Add(uitextureAsync2.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
				string text5 = Dot.String("backgroundImage", this._data.Data, string.Empty);
				if (!string.IsNullOrEmpty(text5))
				{
					EventDelegate.Add(uitextureAsync2.onTextureFailedToLoad, new EventDelegate.Callback(this.OnBackgroundFailedToLoad));
					uitextureAsync2.LoadMainTexture(this._data.Cdn + "/" + text5);
				}
				else
				{
					uitextureAsync2.LoadMainTexture(UINewsTemplate.GetDefaultTexturePathForTheme(this.Theme));
				}
			}
			else
			{
				uitextureAsync2.LoadMainTexture(UINewsTemplate.GetDefaultTexturePathForTheme(this.Theme));
			}
		}
		if (data.Data.ContainsKey("eventLink"))
		{
			this._panelLink = new UINewsTemplate.Link(Dot.String("eventLink", this._data.Data, string.Empty));
		}
		this._currentlyLoading = false;
		if (this._numberOfTexturesLoading == 0)
		{
			if (onDoneLoading != null)
			{
				onDoneLoading();
			}
		}
		else
		{
			this._onDoneLoading = onDoneLoading;
		}
	}

	// Token: 0x06004E8C RID: 20108 RVA: 0x00193E98 File Offset: 0x00192098
	public void SetTimeRemaining(int endTime, string header = "")
	{
		if (this.timeRemainingLabel != null)
		{
			this._header = ((!string.IsNullOrEmpty(header)) ? GlobalStringData.GetLocalizedString(header, true) : header);
			this.timeRemainingLabel.gameObject.SetActive(endTime > 0);
			if (endTime > 0)
			{
				this._endTime = EB.Time.FromPosixTime(endTime);
			}
			this.UpdateRemainingTime();
		}
	}

	// Token: 0x06004E8D RID: 20109 RVA: 0x00193F04 File Offset: 0x00192104
	public void SetTimeRemainingToString(string label)
	{
		if (this.timeRemainingLabel != null)
		{
			this.timeRemainingLabel.gameObject.SetActive(true);
			this.timeRemainingLabel.LiteralText = label;
			this._endTime = DateTime.MinValue;
		}
	}

	// Token: 0x06004E8E RID: 20110 RVA: 0x00193F4C File Offset: 0x0019214C
	public void setUILabelLine(int lineIndex, string body)
	{
		if (lineIndex < this.lines.Length)
		{
			this.lines[lineIndex].SetLiteralText(body);
		}
	}

	// Token: 0x06004E8F RID: 20111 RVA: 0x00193F6C File Offset: 0x0019216C
	public void OnTap()
	{
		if (this._panelLink != null)
		{
			this._panelLink.Follow();
		}
	}

	// Token: 0x06004E90 RID: 20112 RVA: 0x00193F84 File Offset: 0x00192184
	private void OnTextureLoaded()
	{
		this._numberOfTexturesLoading--;
		if (this._numberOfTexturesLoading == 0 && !this._currentlyLoading && this._onDoneLoading != null)
		{
			this._onDoneLoading();
		}
	}

	// Token: 0x06004E91 RID: 20113 RVA: 0x00193FCC File Offset: 0x001921CC
	private void OnBackgroundFailedToLoad()
	{
		DebugSystem.Log("Couldn't load server texture, defaulting to regular background", LogType.Log);
		UITextureAsync uitextureAsync = (UITextureAsync)this.background;
		EventDelegate.Remove(uitextureAsync.onTextureFailedToLoad, new EventDelegate.Callback(this.OnBackgroundFailedToLoad));
		uitextureAsync.LoadMainTexture(UINewsTemplate.GetDefaultTexturePathForTheme(this.Theme));
		uitextureAsync.enabled = true;
	}

	// Token: 0x06004E92 RID: 20114 RVA: 0x00194020 File Offset: 0x00192220
	private void Update()
	{
		if (UnityEngine.Time.time > this._nextUpdate)
		{
			this.UpdateRemainingTime();
			this._nextUpdate = UnityEngine.Time.time + 1f;
		}
	}

	// Token: 0x06004E93 RID: 20115 RVA: 0x0019404C File Offset: 0x0019224C
	private void UpdateRemainingTime()
	{
		if (this.timeRemainingLabel != null && this._endTime > DateTime.MinValue)
		{
			TimeSpan timeSpan = this._endTime - DateTime.UtcNow;
			if (timeSpan.TotalSeconds < 0.0)
			{
				this.timeRemainingLabel.gameObject.SetActive(false);
			}
			else
			{
				this.timeRemainingLabel.LiteralText = string.Concat(new object[]
				{
					this._header,
					(int)timeSpan.TotalHours,
					":",
					timeSpan.Minutes.ToString().PadLeft(2, '0'),
					":",
					timeSpan.Seconds.ToString().PadLeft(2, '0')
				});
			}
		}
	}

	// Token: 0x06004E94 RID: 20116 RVA: 0x00194130 File Offset: 0x00192330
	private static string TemplateStyleToPrefabPath(DynamicEventData.eEventType type, UINewsTemplate.eTemplateTheme theme)
	{
		string text = "UIPrefabs/MOTDTemplates/MOTD_EventTemplate_";
		if (type != DynamicEventData.eEventType.NewsBulletList && type != DynamicEventData.eEventType.NewsIconList)
		{
			theme = UINewsTemplate.eTemplateTheme.None;
		}
		switch (theme)
		{
		case UINewsTemplate.eTemplateTheme.Dungeon:
			text += "Dungeon_";
			break;
		case UINewsTemplate.eTemplateTheme.Shop:
			text += "Shop_";
			break;
		case UINewsTemplate.eTemplateTheme.Spirits:
			text += "Spirits_";
			break;
		}
		switch (type)
		{
		case DynamicEventData.eEventType.NewsSingle:
			text += "News_2";
			break;
		case DynamicEventData.eEventType.NewsMultiple:
			text += "News_1";
			break;
		case DynamicEventData.eEventType.NewsBulletList:
			text += "2";
			break;
		case DynamicEventData.eEventType.NewsIconList:
			text += "1";
			break;
		case DynamicEventData.eEventType.NewsSmallAd:
			text += "SmallAd_1";
			break;
		default:
			text += "News_2";
			break;
		}
		return text;
	}

	// Token: 0x06004E95 RID: 20117 RVA: 0x0019422C File Offset: 0x0019242C
	private static UINewsTemplate.eTemplateTheme ParseTemplateTheme(string templateTheme)
	{
		UINewsTemplate.eTemplateTheme result = UINewsTemplate.eTemplateTheme.None;
		string[] array = templateTheme.Split(new char[]
		{
			'_'
		});
		string text = array[array.Length - 1];
		string text2 = text;
		switch (text2)
		{
		case "dungeon":
			result = UINewsTemplate.eTemplateTheme.Dungeon;
			break;
		case "store":
			result = UINewsTemplate.eTemplateTheme.Shop;
			break;
		case "spirits":
			result = UINewsTemplate.eTemplateTheme.Spirits;
			break;
		}
		return result;
	}

	// Token: 0x06004E96 RID: 20118 RVA: 0x001942E0 File Offset: 0x001924E0
	private static string GetDefaultTexturePathForTheme(UINewsTemplate.eTemplateTheme theme)
	{
		string str = "Bundles/UI/UI_MOTD/MOTDTemplate_";
		switch (theme)
		{
		case UINewsTemplate.eTemplateTheme.None:
			str += "Blank";
			break;
		case UINewsTemplate.eTemplateTheme.Dungeon:
			str += "Dungeon";
			break;
		case UINewsTemplate.eTemplateTheme.Shop:
			str += "Shop";
			break;
		case UINewsTemplate.eTemplateTheme.Spirits:
			str += "Relic";
			break;
		}
		return str + ".jpg";
	}

	// Token: 0x040052CB RID: 21195
	private const string ImageUrlKey = "backgroundImage";

	// Token: 0x040052CC RID: 21196
	private const string SubjectKey = "title";

	// Token: 0x040052CD RID: 21197
	private const string LinePrefix = "line";

	// Token: 0x040052CE RID: 21198
	private const string LineTextSuffix = "";

	// Token: 0x040052CF RID: 21199
	private const string LineLinkSuffix = "Link";

	// Token: 0x040052D0 RID: 21200
	private const string iconPrefix = "icons";

	// Token: 0x040052D1 RID: 21201
	private const string EventLinkKey = "eventLink";

	// Token: 0x040052D2 RID: 21202
	private const int MaxNumberLines = 6;

	// Token: 0x040052D3 RID: 21203
	public UITexture background;

	// Token: 0x040052D4 RID: 21204
	public UITexture foreground;

	// Token: 0x040052D5 RID: 21205
	public UILabel subjectLabel;

	// Token: 0x040052D6 RID: 21206
	public UILabel[] lines;

	// Token: 0x040052D7 RID: 21207
	public UITexture[] textures;

	// Token: 0x040052D8 RID: 21208
	public UILabel startTimeLabel;

	// Token: 0x040052D9 RID: 21209
	public UILabel timeRemainingLabel;

	// Token: 0x040052DA RID: 21210
	private DynamicEventEntryData _data;

	// Token: 0x040052DB RID: 21211
	private int _numberOfTexturesLoading;

	// Token: 0x040052DC RID: 21212
	private bool _currentlyLoading;

	// Token: 0x040052DD RID: 21213
	private System.Action _onDoneLoading;

	// Token: 0x040052DE RID: 21214
	private UINewsTemplate.Link _panelLink;

	// Token: 0x040052DF RID: 21215
	private DateTime _endTime = DateTime.MinValue;

	// Token: 0x040052E0 RID: 21216
	private string _header;

	// Token: 0x040052E1 RID: 21217
	private float _nextUpdate;

	// Token: 0x02000A10 RID: 2576
	public enum eTemplateTheme
	{
		// Token: 0x040052E6 RID: 21222
		None,
		// Token: 0x040052E7 RID: 21223
		Dungeon,
		// Token: 0x040052E8 RID: 21224
		Shop,
		// Token: 0x040052E9 RID: 21225
		Spirits
	}

	// Token: 0x02000A11 RID: 2577
	public class Link
	{
		// Token: 0x06004E97 RID: 20119 RVA: 0x00194364 File Offset: 0x00192564
		public Link(string rawLink)
		{
			if (rawLink != null)
			{
				if (UINewsTemplate.Link.<>f__switch$map35 == null)
				{
					UINewsTemplate.Link.<>f__switch$map35 = new Dictionary<string, int>(2)
					{
						{
							"relic_shop",
							0
						},
						{
							"store",
							1
						}
					};
				}
				int num;
				if (UINewsTemplate.Link.<>f__switch$map35.TryGetValue(rawLink, out num))
				{
					if (num == 0)
					{
						this._link = UINewsTemplate.Link.eLink.RelicShop;
						return;
					}
					if (num == 1)
					{
						this._link = UINewsTemplate.Link.eLink.Store;
						return;
					}
				}
			}
			if (rawLink.StartsWith("d:"))
			{
				int id = int.Parse(rawLink.Substring(2));
				this._dungeonModel = DungeonCatalog.Instance.GetModel(id);
				this._link = ((!(this._dungeonModel == null)) ? UINewsTemplate.Link.eLink.Dungeon : UINewsTemplate.Link.eLink.None);
			}
			else if (rawLink.StartsWith("u:"))
			{
				this._url = UIUtils.ReplaceUserIDToken(rawLink.Substring(2));
				this._link = ((!string.IsNullOrEmpty(this._url)) ? UINewsTemplate.Link.eLink.URL : UINewsTemplate.Link.eLink.None);
			}
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x00194480 File Offset: 0x00192680
		public void Follow()
		{
			if (this.IsInvalid())
			{
				return;
			}
			switch (this._link)
			{
			case UINewsTemplate.Link.eLink.Store:
				UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_Store_Container", UIHierarchyHelper.eUIType.None, null, false);
				break;
			case UINewsTemplate.Link.eLink.RelicShop:
				UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_RelicShop_Container", UIHierarchyHelper.eUIType.None, null, false);
				break;
			case UINewsTemplate.Link.eLink.URL:
				Application.OpenURL(this._url);
				break;
			}
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x00194514 File Offset: 0x00192714
		public bool IsInvalid()
		{
			return this._link == UINewsTemplate.Link.eLink.None || (this._link == UINewsTemplate.Link.eLink.Dungeon && this._dungeonModel == null) || (this._link == UINewsTemplate.Link.eLink.URL && string.IsNullOrEmpty(this._url));
		}

		// Token: 0x040052EA RID: 21226
		private UINewsTemplate.Link.eLink _link;

		// Token: 0x040052EB RID: 21227
		private DungeonModel _dungeonModel;

		// Token: 0x040052EC RID: 21228
		private string _url;

		// Token: 0x02000A12 RID: 2578
		public enum eLink
		{
			// Token: 0x040052EF RID: 21231
			None,
			// Token: 0x040052F0 RID: 21232
			Store,
			// Token: 0x040052F1 RID: 21233
			RelicShop,
			// Token: 0x040052F2 RID: 21234
			Dungeon,
			// Token: 0x040052F3 RID: 21235
			URL
		}
	}
}
