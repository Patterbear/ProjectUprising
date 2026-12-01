using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007DC RID: 2012
public class UIWidgetColorizer : MonoBehaviour
{
	// Token: 0x06003A23 RID: 14883 RVA: 0x00146BB4 File Offset: 0x00144DB4
	private void Awake()
	{
		this._color = GlobalUIData.Instance.GetColorByName(this.globalUIDataColor);
	}

	// Token: 0x06003A24 RID: 14884 RVA: 0x00146BCC File Offset: 0x00144DCC
	private void Start()
	{
		this.Color();
		if (this.colorOnlyOnStart)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x06003A25 RID: 14885 RVA: 0x00146BE8 File Offset: 0x00144DE8
	public void Color()
	{
		foreach (UIWidget uiwidget in this.targets)
		{
			uiwidget.color = this._color;
		}
	}

	// Token: 0x040043BE RID: 17342
	public List<UIWidget> targets;

	// Token: 0x040043BF RID: 17343
	public bool colorOnlyOnStart;

	// Token: 0x040043C0 RID: 17344
	public string globalUIDataColor;

	// Token: 0x040043C1 RID: 17345
	private Color _color = UnityEngine.Color.magenta;
}
