using System;
using UnityEngine;

// Token: 0x02000287 RID: 647
[ExecuteInEditMode]
public class AStarPathfindingRecastCut : BaseComponent
{
	// Token: 0x060014C2 RID: 5314 RVA: 0x0009828C File Offset: 0x0009648C
	public static void InitCube()
	{
		GameObject gameObject = new GameObject("Recast Cut Cube");
		AStarPathfindingRecastCut astarPathfindingRecastCut = gameObject.AddComponent<AStarPathfindingRecastCut>();
		astarPathfindingRecastCut.shapeType = AStarPathfindingRecastCut.Shape.cube;
		gameObject.AddComponent<BoxCollider>();
		AStarPathfindingRecastCut.Init(gameObject);
	}

	// Token: 0x060014C3 RID: 5315 RVA: 0x000982C0 File Offset: 0x000964C0
	public static void InitCylinder()
	{
		GameObject gameObject = new GameObject("Recast Cut Cylinder");
		AStarPathfindingRecastCut astarPathfindingRecastCut = gameObject.AddComponent<AStarPathfindingRecastCut>();
		astarPathfindingRecastCut.shapeType = AStarPathfindingRecastCut.Shape.cylinder;
		gameObject.AddComponent<CapsuleCollider>();
		AStarPathfindingRecastCut.Init(gameObject);
	}

	// Token: 0x060014C4 RID: 5316 RVA: 0x000982F4 File Offset: 0x000964F4
	public static void DestroyRecastCutObjects()
	{
		AStarPathfindingRecastCut[] array = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingRecastCut)) as AStarPathfindingRecastCut[];
		foreach (AStarPathfindingRecastCut obj in array)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	// Token: 0x060014C5 RID: 5317 RVA: 0x00098338 File Offset: 0x00096538
	public GameObject CreateTempGameObject(LayerMask obstacleLayer)
	{
		this.EnforceConstraints();
		GameObject gameObject = null;
		if (this.shapeType == AStarPathfindingRecastCut.Shape.cube)
		{
			gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			gameObject.transform.localScale = base.gameObject.transform.localScale;
		}
		else if (this.shapeType == AStarPathfindingRecastCut.Shape.cylinder)
		{
			gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			gameObject.GetComponent<CapsuleCollider>().height = 1f;
			float num = Mathf.Max(base.gameObject.transform.localScale.x, base.gameObject.transform.localScale.z);
			gameObject.transform.localScale = new Vector3(num, base.gameObject.transform.localScale.y * 0.5f, num);
		}
		gameObject.layer = obstacleLayer;
		gameObject.transform.position = base.gameObject.transform.position;
		gameObject.transform.rotation = base.gameObject.transform.rotation;
		return gameObject;
	}

	// Token: 0x060014C6 RID: 5318 RVA: 0x0009844C File Offset: 0x0009664C
	private static void Init(GameObject recastCutObject)
	{
		if (null != Camera.current)
		{
			Ray ray = new Ray(Camera.current.transform.position, Camera.current.transform.forward);
			RaycastHit raycastHit;
			bool flag = Physics.Raycast(ray, out raycastHit, 2000f, 1 << LayerMask.NameToLayer("Ground"));
			if (flag)
			{
				recastCutObject.transform.position = raycastHit.point;
			}
		}
	}

	// Token: 0x060014C7 RID: 5319 RVA: 0x000984C4 File Offset: 0x000966C4
	private void OnDrawGizmos()
	{
		this.EnforceConstraints();
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x000984CC File Offset: 0x000966CC
	private void EnforceConstraints()
	{
		base.gameObject.transform.localScale = new Vector3(base.gameObject.transform.localScale.x, 1f, base.gameObject.transform.localScale.z);
		AStarPathfindingRecastCut.Shape shape = this.shapeType;
		if (shape != AStarPathfindingRecastCut.Shape.cube)
		{
			if (shape == AStarPathfindingRecastCut.Shape.cylinder)
			{
				BoxCollider boxCollider = base.gameObject.GetComponent<BoxCollider>();
				if (null != boxCollider)
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(boxCollider);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(boxCollider);
					}
				}
				CapsuleCollider capsuleCollider = base.gameObject.GetComponent<CapsuleCollider>();
				if (null == capsuleCollider)
				{
					capsuleCollider = base.gameObject.AddComponent<CapsuleCollider>();
				}
				capsuleCollider.center = Vector3.zero;
				capsuleCollider.radius = 0.5f;
				capsuleCollider.height = 1f;
				capsuleCollider.direction = 1;
			}
		}
		else
		{
			CapsuleCollider capsuleCollider = base.gameObject.GetComponent<CapsuleCollider>();
			if (null != capsuleCollider)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(capsuleCollider);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(capsuleCollider);
				}
			}
			BoxCollider boxCollider = base.gameObject.GetComponent<BoxCollider>();
			if (null == boxCollider)
			{
				boxCollider = base.gameObject.AddComponent<BoxCollider>();
			}
			boxCollider.center = Vector3.zero;
			boxCollider.size = Vector3.one;
		}
	}

	// Token: 0x040011A2 RID: 4514
	public AStarPathfindingRecastCut.Shape shapeType;

	// Token: 0x02000288 RID: 648
	public enum Shape
	{
		// Token: 0x040011A4 RID: 4516
		cube,
		// Token: 0x040011A5 RID: 4517
		cylinder
	}
}
