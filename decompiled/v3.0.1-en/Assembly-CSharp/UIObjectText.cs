using System;
using UnityEngine;

// Token: 0x02000AFC RID: 2812
public class UIObjectText : MonoBehaviour
{
	// Token: 0x17000DB5 RID: 3509
	// (get) Token: 0x0600560C RID: 22028 RVA: 0x001BB214 File Offset: 0x001B9414
	public UILabel Label
	{
		get
		{
			return this._uiLabel;
		}
	}

	// Token: 0x0600560D RID: 22029 RVA: 0x001BB21C File Offset: 0x001B941C
	private void OnDestroy()
	{
		this._uiLabel = null;
	}

	// Token: 0x0600560E RID: 22030 RVA: 0x001BB228 File Offset: 0x001B9428
	public void Init(string text, Color color, float yOffset, bool requiresLocalization)
	{
		if (this._orthoCamGO == null)
		{
			this._orthoCamGO = GameObject.Find("OrthoCam");
		}
		if (this._orthoCamGO == null)
		{
			return;
		}
		UICamera component = this._orthoCamGO.GetComponent<UICamera>();
		this._parentGO = base.transform.parent.gameObject;
		if (component != null)
		{
			GameObject gameObject = component.gameObject;
			UIAnchor component2 = gameObject.GetComponent<UIAnchor>();
			if (component2 != null)
			{
				gameObject = component2.gameObject;
			}
			this._uiLabel = base.GetComponent<UILabel>();
			if (null == this._uiLabel)
			{
				this._uiLabel = base.GetComponentInChildren<UILabel>();
			}
			if (null != this._uiLabel)
			{
				if (requiresLocalization)
				{
					this._uiLabel.text = text;
				}
				else
				{
					this._uiLabel.LiteralText = text;
				}
				this._uiLabel.color = color;
			}
			base.transform.parent = UIHierarchyHelper.Instance.dynamicContainer.transform;
			base.transform.localPosition = Vector3.zero;
			base.transform.localRotation = Quaternion.identity;
			base.transform.localScale = Vector3.one;
			Transform transform = this._parentGO.transform.Find("HUDAnchor");
			if (transform == null)
			{
				transform = new GameObject("HUDAnchor")
				{
					transform = 
					{
						parent = this._parentGO.transform,
						localPosition = Vector3.zero
					}
				}.transform;
			}
			UnitHUD component3 = base.GetComponent<UnitHUD>();
			if (component3 != null)
			{
				component3.target = transform;
				component3.offset = new Vector3(0f, -0.01f, 0f);
			}
		}
	}

	// Token: 0x0600560F RID: 22031 RVA: 0x001BB404 File Offset: 0x001B9604
	public void SetLiteralText(string text)
	{
		this._uiLabel.LiteralText = text;
	}

	// Token: 0x04005ADD RID: 23261
	private UILabel _uiLabel;

	// Token: 0x04005ADE RID: 23262
	private GameObject _orthoCamGO;

	// Token: 0x04005ADF RID: 23263
	private GameObject _parentGO;

	// Token: 0x04005AE0 RID: 23264
	private OverworldEnterLevel _overworldEnterLevel;
}
