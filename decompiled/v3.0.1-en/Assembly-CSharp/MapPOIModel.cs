using System;
using UnityEngine;

// Token: 0x020008CF RID: 2255
[Serializable]
public class MapPOIModel : ScriptableObject
{
	// Token: 0x0600434D RID: 17229 RVA: 0x00160B90 File Offset: 0x0015ED90
	public override string ToString()
	{
		return "POI at " + this.position;
	}

	// Token: 0x040049A5 RID: 18853
	public int poiIdentifier;

	// Token: 0x040049A6 RID: 18854
	public Vector2 textOffset;

	// Token: 0x040049A7 RID: 18855
	public Vector3 position;

	// Token: 0x040049A8 RID: 18856
	public string displayName;
}
