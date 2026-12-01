using System;
using UnityEngine;

// Token: 0x0200098F RID: 2447
public class FusionUIButtonController : MonoBehaviour
{
	// Token: 0x17000C37 RID: 3127
	// (get) Token: 0x06004A12 RID: 18962 RVA: 0x0017EA28 File Offset: 0x0017CC28
	// (set) Token: 0x06004A13 RID: 18963 RVA: 0x0017EA30 File Offset: 0x0017CC30
	public GameObject Instance { get; private set; }

	// Token: 0x06004A14 RID: 18964 RVA: 0x0017EA3C File Offset: 0x0017CC3C
	public void OnButtonClick()
	{
		if (this.Instance == null)
		{
			this.Instance = UIHierarchyHelper.Instance.LoadAndPlace(this._uiPrefabRef.PathWithoutExtension, this._uiType, new UIAnchor.Side?(this._uiSide), false);
			if (this.Instance != null && !string.IsNullOrEmpty(this.parameter))
			{
				this.Instance.GetComponent<FusionScreenUI>().SetLaunchParameter(this.parameter);
			}
		}
	}

	// Token: 0x04004F43 RID: 20291
	[HideInInspector]
	[SerializeField]
	private ResourcesReference _uiPrefabRef;

	// Token: 0x04004F44 RID: 20292
	public UIHierarchyHelper.eUIType _uiType;

	// Token: 0x04004F45 RID: 20293
	public UIAnchor.Side _uiSide;

	// Token: 0x04004F46 RID: 20294
	public string parameter;
}
