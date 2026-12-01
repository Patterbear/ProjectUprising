using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000678 RID: 1656
	[ExecuteInEditMode]
	public abstract class EBRenderSettingsBase : MonoBehaviour
	{
		// Token: 0x06002DDB RID: 11739 RVA: 0x000C1F74 File Offset: 0x000C0174
		public virtual void Clone(EBRenderSettingsBase toClone)
		{
			this.RenderSetting = toClone.RenderSetting;
			this.BlendInTime = toClone.BlendInTime;
			this.LightProbeOffset = toClone.LightProbeOffset;
			this.LightProbeScale = toClone.LightProbeScale;
			this.LightProbeMax = toClone.LightProbeMax;
		}

		// Token: 0x06002DDC RID: 11740
		public abstract void ApplyAtSceneLoad();

		// Token: 0x06002DDD RID: 11741
		public abstract void ApplyEveryFrame();

		// Token: 0x06002DDE RID: 11742
		public abstract void ApplyBlend(EBRenderSettingsBase dest, float destFactor);

		// Token: 0x06002DDF RID: 11743 RVA: 0x000C1FC0 File Offset: 0x000C01C0
		public virtual void Start()
		{
			if (Application.isPlaying)
			{
				EBRenderSettingsManager.Instance.Register(this);
			}
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000C1FD8 File Offset: 0x000C01D8
		public virtual void Update()
		{
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000C1FDC File Offset: 0x000C01DC
		public virtual void DidLoad()
		{
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000C1FE0 File Offset: 0x000C01E0
		public virtual void WillUnload()
		{
		}

		// Token: 0x04001D69 RID: 7529
		public EBWorldPainterData.eRENDER_SETTING RenderSetting;

		// Token: 0x04001D6A RID: 7530
		public float BlendInTime = 0.5f;

		// Token: 0x04001D6B RID: 7531
		public float LightProbeOffset;

		// Token: 0x04001D6C RID: 7532
		public float LightProbeScale = 1f;

		// Token: 0x04001D6D RID: 7533
		public float LightProbeMax = 1f;
	}
}
