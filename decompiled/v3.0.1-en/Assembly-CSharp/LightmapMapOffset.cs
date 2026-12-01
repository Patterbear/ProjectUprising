using System;
using UnityEngine;

// Token: 0x020005C8 RID: 1480
[RequireComponent(typeof(Renderer))]
public class LightmapMapOffset : MonoBehaviour
{
	// Token: 0x06002F21 RID: 12065 RVA: 0x00110754 File Offset: 0x0010E954
	public void DeserializeOffset()
	{
		Renderer component = base.gameObject.GetComponent<Renderer>();
		if (null != component)
		{
			component.lightmapScaleOffset = this.m_offsets[0];
		}
	}

	// Token: 0x04003813 RID: 14355
	[SerializeField]
	private Vector4[] m_offsets = new Vector4[]
	{
		Vector4.zero,
		Vector4.zero,
		Vector4.zero
	};
}
