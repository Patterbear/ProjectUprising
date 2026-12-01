using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x02000730 RID: 1840
[ActionCategory(ActionCategory.Debug)]
[HutongGames.PlayMaker.Tooltip("Draw gizmos shape")]
public class DebugDrawShape : FsmStateAction
{
	// Token: 0x06003365 RID: 13157 RVA: 0x000DDBB8 File Offset: 0x000DBDB8
	public override void Reset()
	{
		this.gameObject = null;
		this.shape = DebugDrawShape.ShapeType.Sphere;
		this.color = Color.grey;
		this.radius = 1f;
		this.size = new Vector3(1f, 1f, 1f);
	}

	// Token: 0x06003366 RID: 13158 RVA: 0x000DDC14 File Offset: 0x000DBE14
	public override void OnDrawGizmos()
	{
		Transform transform = base.Fsm.GetOwnerDefaultTarget(this.gameObject).transform;
		if (transform == null)
		{
			return;
		}
		Gizmos.color = this.color.Value;
		switch (this.shape)
		{
		case DebugDrawShape.ShapeType.Sphere:
			Gizmos.DrawSphere(transform.position, this.radius.Value);
			break;
		case DebugDrawShape.ShapeType.Cube:
			Gizmos.DrawCube(transform.position, this.size.Value);
			break;
		case DebugDrawShape.ShapeType.WireSphere:
			Gizmos.DrawWireSphere(transform.position, this.radius.Value);
			break;
		case DebugDrawShape.ShapeType.WireCube:
			Gizmos.DrawWireCube(transform.position, this.size.Value);
			break;
		}
	}

	// Token: 0x0400218A RID: 8586
	[RequiredField]
	public FsmOwnerDefault gameObject;

	// Token: 0x0400218B RID: 8587
	public DebugDrawShape.ShapeType shape;

	// Token: 0x0400218C RID: 8588
	public FsmColor color;

	// Token: 0x0400218D RID: 8589
	[HutongGames.PlayMaker.Tooltip("Use this for sphere gizmos")]
	public FsmFloat radius;

	// Token: 0x0400218E RID: 8590
	[HutongGames.PlayMaker.Tooltip("Use this for cube gizmos")]
	public FsmVector3 size;

	// Token: 0x02000731 RID: 1841
	public enum ShapeType
	{
		// Token: 0x04002190 RID: 8592
		Sphere,
		// Token: 0x04002191 RID: 8593
		Cube,
		// Token: 0x04002192 RID: 8594
		WireSphere,
		// Token: 0x04002193 RID: 8595
		WireCube
	}
}
