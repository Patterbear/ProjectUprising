using System;
using UnityEngine;

// Token: 0x02000320 RID: 800
public class MoveReticleComponent : MonoBehaviour
{
	// Token: 0x170003BF RID: 959
	// (get) Token: 0x06001B3D RID: 6973 RVA: 0x000B7EC8 File Offset: 0x000B60C8
	// (set) Token: 0x06001B3E RID: 6974 RVA: 0x000B7ED0 File Offset: 0x000B60D0
	public float CreatureScale { get; set; }

	// Token: 0x06001B3F RID: 6975 RVA: 0x000B7EDC File Offset: 0x000B60DC
	private void Start()
	{
		this.CreatureScale = 1f;
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x000B7EEC File Offset: 0x000B60EC
	private void Update()
	{
		if (this.projector != null)
		{
			this.projector.orthographicSize = this.CreatureScale * this.reticleScaleAnimation;
		}
	}

	// Token: 0x04001573 RID: 5491
	public float reticleScaleAnimation;

	// Token: 0x04001574 RID: 5492
	public Projector projector;
}
