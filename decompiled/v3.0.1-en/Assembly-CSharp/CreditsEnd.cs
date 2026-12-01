using System;
using UnityEngine;

// Token: 0x02000954 RID: 2388
public class CreditsEnd : MonoBehaviour
{
	// Token: 0x06004821 RID: 18465 RVA: 0x00173A64 File Offset: 0x00171C64
	public void Start()
	{
		this.m_UICamera = NGUITools.FindCameraForLayer(LayerMask.NameToLayer("NewUI"));
	}

	// Token: 0x06004822 RID: 18466 RVA: 0x00173A7C File Offset: 0x00171C7C
	public void Update()
	{
		if (this.m_checkTime + this.m_interval < Time.time)
		{
			this.m_checkTime = Time.time;
			if (this.m_UICamera.WorldToScreenPoint(base.transform.position).y > (float)(Screen.height + 100) && this.creditsUIController != null)
			{
				this.creditsUIController.Close();
			}
		}
	}

	// Token: 0x04004D6B RID: 19819
	public CreditsUIController creditsUIController;

	// Token: 0x04004D6C RID: 19820
	private float m_checkTime;

	// Token: 0x04004D6D RID: 19821
	private float m_interval = 0.5f;

	// Token: 0x04004D6E RID: 19822
	private Camera m_UICamera;
}
