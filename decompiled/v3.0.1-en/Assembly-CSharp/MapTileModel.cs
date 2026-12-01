using System;
using UnityEngine;

// Token: 0x020008D0 RID: 2256
[Serializable]
public class MapTileModel : ScriptableObject
{
	// Token: 0x0600434F RID: 17231 RVA: 0x00160BB0 File Offset: 0x0015EDB0
	public override string ToString()
	{
		return string.Concat(new object[]
		{
			this.tileName,
			" at ",
			this.position,
			" with rotation ",
			this.rotation
		});
	}

	// Token: 0x040049A9 RID: 18857
	public string tileName;

	// Token: 0x040049AA RID: 18858
	public Vector3 position;

	// Token: 0x040049AB RID: 18859
	public Vector3 rotation;
}
