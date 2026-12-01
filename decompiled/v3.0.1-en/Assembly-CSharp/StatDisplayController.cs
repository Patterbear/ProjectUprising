using System;
using UnityEngine;

// Token: 0x02000A88 RID: 2696
public class StatDisplayController : MonoBehaviour
{
	// Token: 0x17000D37 RID: 3383
	// (get) Token: 0x060052FA RID: 21242 RVA: 0x001AC628 File Offset: 0x001AA828
	// (set) Token: 0x060052FB RID: 21243 RVA: 0x001AC630 File Offset: 0x001AA830
	public bool ShowBackground
	{
		get
		{
			return this._showBackground;
		}
		set
		{
			this._showBackground = value;
			this.UpdateState();
		}
	}

	// Token: 0x17000D38 RID: 3384
	// (get) Token: 0x060052FC RID: 21244 RVA: 0x001AC640 File Offset: 0x001AA840
	// (set) Token: 0x060052FD RID: 21245 RVA: 0x001AC648 File Offset: 0x001AA848
	public StatModifier Stat
	{
		get
		{
			return this._stat;
		}
		set
		{
			this._stat = value;
			this.UpdateState();
		}
	}

	// Token: 0x060052FE RID: 21246 RVA: 0x001AC658 File Offset: 0x001AA858
	private void Start()
	{
		this.UpdateState();
	}

	// Token: 0x060052FF RID: 21247 RVA: 0x001AC660 File Offset: 0x001AA860
	private void UpdateState()
	{
		if (this._stat != null)
		{
			this.icon.spriteName = this._stat.GetIcon();
			this.icon.color = GlobalUIData.Instance.skillHeaderColor;
			string localizedString = GlobalStringData.GetLocalizedString(this._stat.GetName(), true);
			string localizedString2 = GlobalStringData.GetLocalizedString(this._stat.GetDescription(), true);
			string str = string.Concat(new string[]
			{
				"[",
				GameUtils.ColorToHex(GlobalUIData.Instance.skillHeaderColor),
				"]",
				localizedString,
				":[-]"
			});
			string str2 = string.Concat(new string[]
			{
				"[",
				GameUtils.ColorToHex(GlobalUIData.Instance.skillBodyColor),
				"]",
				localizedString2,
				"[-]"
			});
			this.description.LiteralText = str + " " + str2;
			this.description.color = Color.white;
		}
		else
		{
			this.icon.spriteName = "SWK_Icon_Block";
			this.icon.color = GlobalUIData.Instance.skillHeaderColor;
			this.description.text = "ID_UI_NOSKILL";
			this.description.color = GlobalUIData.Instance.skillHeaderColor;
			this._showBackground = true;
		}
		if (this.background != null)
		{
			this.background.SetActive(this._showBackground);
		}
	}

	// Token: 0x040057A9 RID: 22441
	public GameObject background;

	// Token: 0x040057AA RID: 22442
	public UISprite icon;

	// Token: 0x040057AB RID: 22443
	public UILabel description;

	// Token: 0x040057AC RID: 22444
	private bool _showBackground;

	// Token: 0x040057AD RID: 22445
	private StatModifier _stat;
}
