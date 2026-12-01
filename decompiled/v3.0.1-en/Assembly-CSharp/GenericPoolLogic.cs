using System;
using UnityEngine;

// Token: 0x02000475 RID: 1141
public class GenericPoolLogic : MonoBehaviour, IPoolable
{
	// Token: 0x060024A8 RID: 9384 RVA: 0x000DE4A0 File Offset: 0x000DC6A0
	private void Awake()
	{
	}

	// Token: 0x060024A9 RID: 9385 RVA: 0x000DE4A4 File Offset: 0x000DC6A4
	public void OnPoolActivate()
	{
	}

	// Token: 0x060024AA RID: 9386 RVA: 0x000DE4A8 File Offset: 0x000DC6A8
	public void OnPoolDeactivate()
	{
		DynamicPointLightInstance component = base.gameObject.GetComponent<DynamicPointLightInstance>();
		if (component != null)
		{
			component.Stop();
		}
	}
}
