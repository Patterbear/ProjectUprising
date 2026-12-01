using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000129 RID: 297
[ExecuteInEditMode]
[RequireComponent(typeof(UIToggle))]
[AddComponentMenu("NGUI/Interaction/Toggled Components")]
public class UIToggledComponents : MonoBehaviour
{
	// Token: 0x06000A36 RID: 2614 RVA: 0x0005AFA8 File Offset: 0x000591A8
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

	// Token: 0x06000A37 RID: 2615 RVA: 0x0005B044 File Offset: 0x00059244
	public void Toggle()
	{
		if (base.enabled)
		{
			for (int i = 0; i < this.activate.Count; i++)
			{
				MonoBehaviour monoBehaviour = this.activate[i];
				monoBehaviour.enabled = UIToggle.current.value;
			}
			for (int j = 0; j < this.deactivate.Count; j++)
			{
				MonoBehaviour monoBehaviour2 = this.deactivate[j];
				monoBehaviour2.enabled = !UIToggle.current.value;
			}
		}
	}

	// Token: 0x0400086A RID: 2154
	public List<MonoBehaviour> activate;

	// Token: 0x0400086B RID: 2155
	public List<MonoBehaviour> deactivate;

	// Token: 0x0400086C RID: 2156
	[SerializeField]
	[HideInInspector]
	private MonoBehaviour target;

	// Token: 0x0400086D RID: 2157
	[HideInInspector]
	[SerializeField]
	private bool inverse;
}
