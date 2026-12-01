using System;
using UnityEngine;

// Token: 0x02000286 RID: 646
[ExecuteInEditMode]
public class AStarPathfindingGenerationTimeGeo : BaseComponent
{
	// Token: 0x060014BD RID: 5309 RVA: 0x000980F4 File Offset: 0x000962F4
	public static void InitGenerationtimeGeo()
	{
		GameObject gameObject = new GameObject("Generation Time Geo");
		gameObject.AddComponent<AStarPathfindingGenerationTimeGeo>();
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x00098114 File Offset: 0x00096314
	private void OnDrawGizmos()
	{
		Vector3 vector = base.transform.position - Vector3.up * 7f;
		Vector3 vector2 = base.transform.position + Vector3.up * 7f;
		Gizmos.color = Color.white;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(vector, 1f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(vector2, 1f);
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x0009819C File Offset: 0x0009639C
	public static void DestroyGenerationTimeGeoObjects()
	{
		AStarPathfindingGenerationTimeGeo[] array = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingGenerationTimeGeo)) as AStarPathfindingGenerationTimeGeo[];
		foreach (AStarPathfindingGenerationTimeGeo obj in array)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x000981E0 File Offset: 0x000963E0
	public GameObject CreateTempGameObject(LayerMask obstacleLayer)
	{
		if (null != this.mesh)
		{
			GameObject gameObject = new GameObject("Generation Time Geo DELETE NO CHECK IN");
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			gameObject.AddComponent<MeshRenderer>();
			meshFilter.sharedMesh = this.mesh;
			gameObject.layer = obstacleLayer;
			gameObject.transform.position = base.gameObject.transform.position;
			gameObject.transform.rotation = base.gameObject.transform.rotation;
			gameObject.transform.localScale = base.gameObject.transform.localScale;
			return gameObject;
		}
		return null;
	}

	// Token: 0x040011A1 RID: 4513
	public Mesh mesh;
}
