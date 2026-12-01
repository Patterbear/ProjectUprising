using System;
using UnityEngine;

// Token: 0x0200035F RID: 863
public struct TransformData
{
	// Token: 0x06001D96 RID: 7574 RVA: 0x000C4ED8 File Offset: 0x000C30D8
	public TransformData(CharacterModel cm, Vector3 pos, Quaternion rot)
	{
		this.characterModel = cm;
		this.position = pos;
		this.rotation = rot;
	}

	// Token: 0x0400172D RID: 5933
	public CharacterModel characterModel;

	// Token: 0x0400172E RID: 5934
	public Vector3 position;

	// Token: 0x0400172F RID: 5935
	public Quaternion rotation;
}
