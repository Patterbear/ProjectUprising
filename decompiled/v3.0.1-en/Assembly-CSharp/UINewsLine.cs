using System;
using UnityEngine;

// Token: 0x02000A0E RID: 2574
[RequireComponent(typeof(UILabel))]
[RequireComponent(typeof(BoxCollider))]
public class UINewsLine : MonoBehaviour
{
	// Token: 0x06004E82 RID: 20098 RVA: 0x00193828 File Offset: 0x00191A28
	private void Start()
	{
		this._label = base.GetComponent<UILabel>();
		this._label.ResizeCollider();
	}

	// Token: 0x06004E83 RID: 20099 RVA: 0x00193844 File Offset: 0x00191A44
	public void SetLink(UINewsTemplate.Link link)
	{
		this._link = link;
	}

	// Token: 0x06004E84 RID: 20100 RVA: 0x00193850 File Offset: 0x00191A50
	private void OnClick()
	{
		string urlAtPosition = this._label.GetUrlAtPosition(UICamera.lastWorldPosition);
		if (!string.IsNullOrEmpty(urlAtPosition))
		{
			Application.OpenURL(urlAtPosition);
		}
		else if (this._link != null)
		{
			this._link.Follow();
		}
	}

	// Token: 0x040052C9 RID: 21193
	private UILabel _label;

	// Token: 0x040052CA RID: 21194
	private UINewsTemplate.Link _link;
}
