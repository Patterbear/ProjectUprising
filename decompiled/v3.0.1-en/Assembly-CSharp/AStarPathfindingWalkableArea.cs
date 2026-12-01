using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200028B RID: 651
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class AStarPathfindingWalkableArea : BaseComponent
{
	// Token: 0x060014F6 RID: 5366 RVA: 0x0009A2C4 File Offset: 0x000984C4
	public void EnableRendererComponent(bool enable)
	{
		MeshRenderer component = base.gameObject.GetComponent<MeshRenderer>();
		if (null != component)
		{
			component.enabled = enable;
		}
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x0009A2F0 File Offset: 0x000984F0
	public bool CheckForNavMeshXZOverlap(ref string errorMessage)
	{
		MeshFilter component = base.gameObject.GetComponent<MeshFilter>();
		if (null != component && null != component.sharedMesh)
		{
			HashSet<int> hashSet = MeshUtils.CalculateXZOverlappingTriangles(component.sharedMesh, base.gameObject.transform);
			if (hashSet.Count > 0)
			{
				string text = errorMessage;
				errorMessage = string.Concat(new object[]
				{
					text,
					"\n",
					hashSet.Count,
					" XZ overlap: "
				});
				ZoneDescriptor zoneDescriptor = GameUtils.FindFirstComponentUpwards<ZoneDescriptor>(base.transform);
				errorMessage += ((!(null != zoneDescriptor)) ? string.Empty : zoneDescriptor.name);
				return true;
			}
		}
		return false;
	}
}
