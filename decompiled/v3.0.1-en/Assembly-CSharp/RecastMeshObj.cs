using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

// Token: 0x02000080 RID: 128
[AddComponentMenu("Pathfinding/Navmesh/RecastMeshObj")]
public class RecastMeshObj : MonoBehaviour
{
	// Token: 0x06000539 RID: 1337 RVA: 0x0002DA8C File Offset: 0x0002BC8C
	public static void GetAllInBounds(List<RecastMeshObj> buffer, Bounds bounds)
	{
		if (!Application.isPlaying)
		{
			RecastMeshObj[] array = UnityEngine.Object.FindObjectsOfType(typeof(RecastMeshObj)) as RecastMeshObj[];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RecalculateBounds();
				if (array[i].GetBounds().Intersects(bounds))
				{
					buffer.Add(array[i]);
				}
			}
			return;
		}
		if (Time.timeSinceLevelLoad == 0f)
		{
			RecastMeshObj[] array2 = UnityEngine.Object.FindObjectsOfType(typeof(RecastMeshObj)) as RecastMeshObj[];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].Register();
			}
		}
		for (int k = 0; k < RecastMeshObj.dynamicMeshObjs.Count; k++)
		{
			if (RecastMeshObj.dynamicMeshObjs[k].GetBounds().Intersects(bounds))
			{
				buffer.Add(RecastMeshObj.dynamicMeshObjs[k]);
			}
		}
		Rect rect = Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
		RecastMeshObj.tree.QueryInBounds(rect, buffer);
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x0002DBDC File Offset: 0x0002BDDC
	private void OnEnable()
	{
		this.Register();
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x0002DBE4 File Offset: 0x0002BDE4
	private void Register()
	{
		if (this.registered)
		{
			return;
		}
		this.registered = true;
		this.area = Mathf.Clamp(this.area, -1, 33554432);
		Renderer component = base.GetComponent<Renderer>();
		Collider component2 = base.GetComponent<Collider>();
		if (component == null && component2 == null)
		{
			throw new Exception("A renderer or a collider should be attached to the GameObject");
		}
		MeshFilter component3 = base.GetComponent<MeshFilter>();
		if (component != null && component3 == null)
		{
			throw new Exception("A renderer was attached but no mesh filter");
		}
		if (component != null)
		{
			this.bounds = component.bounds;
		}
		else
		{
			this.bounds = component2.bounds;
		}
		this._dynamic = this.dynamic;
		if (this._dynamic)
		{
			RecastMeshObj.dynamicMeshObjs.Add(this);
		}
		else
		{
			RecastMeshObj.tree.Insert(this);
		}
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x0002DCD4 File Offset: 0x0002BED4
	private void RecalculateBounds()
	{
		Renderer component = base.GetComponent<Renderer>();
		Collider collider = this.GetCollider();
		if (component == null && collider == null)
		{
			throw new Exception("A renderer or a collider should be attached to the GameObject");
		}
		MeshFilter component2 = base.GetComponent<MeshFilter>();
		if (component != null && component2 == null)
		{
			throw new Exception("A renderer was attached but no mesh filter");
		}
		if (component != null)
		{
			this.bounds = component.bounds;
		}
		else
		{
			this.bounds = collider.bounds;
		}
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x0002DD68 File Offset: 0x0002BF68
	public Bounds GetBounds()
	{
		if (this._dynamic)
		{
			this.RecalculateBounds();
		}
		return this.bounds;
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x0002DD84 File Offset: 0x0002BF84
	public MeshFilter GetMeshFilter()
	{
		return base.GetComponent<MeshFilter>();
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x0002DD8C File Offset: 0x0002BF8C
	public Collider GetCollider()
	{
		return base.GetComponent<Collider>();
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x0002DD94 File Offset: 0x0002BF94
	private void OnDisable()
	{
		this.registered = false;
		if (this._dynamic)
		{
			RecastMeshObj.dynamicMeshObjs.Remove(this);
		}
		else if (!RecastMeshObj.tree.Remove(this))
		{
			throw new Exception("Could not remove RecastMeshObj from tree named: " + base.name + " even though it should exist in it. Has the object moved without being marked as dynamic?");
		}
		this._dynamic = this.dynamic;
	}

	// Token: 0x040003D0 RID: 976
	protected static RecastBBTree tree = new RecastBBTree();

	// Token: 0x040003D1 RID: 977
	protected static List<RecastMeshObj> dynamicMeshObjs = new List<RecastMeshObj>();

	// Token: 0x040003D2 RID: 978
	[HideInInspector]
	public Bounds bounds;

	// Token: 0x040003D3 RID: 979
	public bool dynamic;

	// Token: 0x040003D4 RID: 980
	public int area;

	// Token: 0x040003D5 RID: 981
	private bool _dynamic;

	// Token: 0x040003D6 RID: 982
	private bool registered;
}
