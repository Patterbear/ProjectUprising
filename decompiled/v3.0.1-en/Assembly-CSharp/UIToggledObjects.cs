using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200012A RID: 298
[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class UIToggledObjects : MonoBehaviour
{
	// Token: 0x06000A39 RID: 2617 RVA: 0x0005B0DC File Offset: 0x000592DC
	private void Awake()
	{
		if (this.target != null)
		{
			if (this.activate.Count == 0 && this.deactivate.Count == 0)
			{
				if (this.inverse)
				{
					this.deactivate.Add(this.target);
				}
				else
				{
					this.activate.Add(this.target);
				}
			}
			else
			{
				this.target = null;
			}
		}
		UIToggle component = base.GetComponent<UIToggle>();
		EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.Toggle));
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x0005B178 File Offset: 0x00059378
	public void Toggle()
	{
		bool value = UIToggle.current.value;
		if (base.enabled)
		{
			for (int i = 0; i < this.activate.Count; i++)
			{
				this.Set(this.activate[i], value);
			}
			for (int j = 0; j < this.deactivate.Count; j++)
			{
				this.Set(this.deactivate[j], !value);
			}
		}
	}

	// Token: 0x06000A3B RID: 2619 RVA: 0x0005B1FC File Offset: 0x000593FC
	private void Set(GameObject go, bool state)
	{
		if (go != null)
		{
			NGUITools.SetActive(go, state);
		}
	}

	// Token: 0x0400086E RID: 2158
	public List<GameObject> activate;

	// Token: 0x0400086F RID: 2159
	public List<GameObject> deactivate;

	// Token: 0x04000870 RID: 2160
	[SerializeField]
	[HideInInspector]
	private GameObject target;

	// Token: 0x04000871 RID: 2161
	[SerializeField]
	[HideInInspector]
	private bool inverse;
}
