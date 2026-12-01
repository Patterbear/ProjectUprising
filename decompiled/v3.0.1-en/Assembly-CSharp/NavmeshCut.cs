using System;
using System.Collections.Generic;
using Pathfinding;
using Pathfinding.ClipperLib;
using Pathfinding.RVO;
using Pathfinding.Util;
using UnityEngine;

// Token: 0x020000B0 RID: 176
[AddComponentMenu("Pathfinding/Navmesh/Navmesh Cut")]
public class NavmeshCut : MonoBehaviour
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000676 RID: 1654 RVA: 0x0003DCC8 File Offset: 0x0003BEC8
	// (remove) Token: 0x06000677 RID: 1655 RVA: 0x0003DCE0 File Offset: 0x0003BEE0
	public static event Action<NavmeshCut> OnDestroyCallback;

	// Token: 0x06000678 RID: 1656 RVA: 0x0003DCF8 File Offset: 0x0003BEF8
	private static void AddCut(NavmeshCut obj)
	{
		NavmeshCut.allCuts.Add(obj);
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x0003DD08 File Offset: 0x0003BF08
	private static void RemoveCut(NavmeshCut obj)
	{
		NavmeshCut.allCuts.Remove(obj);
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x0003DD18 File Offset: 0x0003BF18
	public static List<NavmeshCut> GetAllInRange(Bounds b)
	{
		List<NavmeshCut> list = ListPool<NavmeshCut>.Claim();
		for (int i = 0; i < NavmeshCut.allCuts.Count; i++)
		{
			if (NavmeshCut.allCuts[i].isActive && NavmeshCut.Intersects(b, NavmeshCut.allCuts[i].GetBounds()))
			{
				list.Add(NavmeshCut.allCuts[i]);
			}
		}
		return list;
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0003DD88 File Offset: 0x0003BF88
	private static bool Intersects(Bounds b1, Bounds b2)
	{
		Vector3 min = b1.min;
		Vector3 max = b1.max;
		Vector3 min2 = b2.min;
		Vector3 max2 = b2.max;
		return min.x <= max2.x && max.x >= min2.x && min.y <= max2.y && max.y >= min2.y && min.z <= max2.z && max.z >= min2.z;
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x0003DE2C File Offset: 0x0003C02C
	public static List<NavmeshCut> GetAll()
	{
		return NavmeshCut.allCuts;
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x0600067D RID: 1661 RVA: 0x0003DE34 File Offset: 0x0003C034
	public Bounds LastBounds
	{
		get
		{
			return this.lastBounds;
		}
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x0003DE3C File Offset: 0x0003C03C
	public void Awake()
	{
		this.tr = base.transform;
		this.SavePositionAndRotation();
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x0003DE50 File Offset: 0x0003C050
	public void OnPopulateZones(PopulateZonesPlayingEvent evt)
	{
		this.SavePositionAndRotation();
		RVOContourObstacle rvocontourObstacle = this.GetRVOContourObstacle(true);
		rvocontourObstacle.OnLatePostScan(AStarPathfindingUtils.GetSimulator());
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0003DE78 File Offset: 0x0003C078
	public void OnLevelStart(LevelStartEvent e)
	{
		RVOContourObstacle rvocontourObstacle = this.GetRVOContourObstacle(true);
		rvocontourObstacle.SetObstaclesActive(AStarPathfindingUtils.GetSimulator(), this.isActive);
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0003DEA0 File Offset: 0x0003C0A0
	public void OnEnable()
	{
		this.tr = base.transform;
		NavmeshCut.AddCut(this);
		EventManager.instance.AddListener<PopulateZonesPlayingEvent>(new EventManager.EventDelegate<PopulateZonesPlayingEvent>(this.OnPopulateZones), 0);
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x0003DEF0 File Offset: 0x0003C0F0
	public void OnDestroy()
	{
		if (NavmeshCut.OnDestroyCallback != null)
		{
			NavmeshCut.OnDestroyCallback(this);
		}
		NavmeshCut.RemoveCut(this);
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x0003DF10 File Offset: 0x0003C110
	public void OnDisable()
	{
		NavmeshCut.RemoveCut(this);
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		RVOContourObstacle rvocontourObstacle = this.GetRVOContourObstacle(false);
		if (rvocontourObstacle)
		{
			rvocontourObstacle.RemoveDynamicObstacles(simulator);
		}
		if (this._wasActive)
		{
			if (rvocontourObstacle)
			{
				rvocontourObstacle.SetObstaclesActive(simulator, false);
			}
			if (null != TileHandlerHelper.instance)
			{
				TileHandlerHelper.instance.OnNavMeshCutDisabled(this.lastBounds);
			}
		}
		this._UpdateIsRequired = false;
		EventManager.instance.RemoveListener<PopulateZonesPlayingEvent>(new EventManager.EventDelegate<PopulateZonesPlayingEvent>(this.OnPopulateZones));
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
		this._wasActive = false;
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x0003DFBC File Offset: 0x0003C1BC
	public void PreUpdate()
	{
		if (!this.isActive && this._UpdateIsRequired)
		{
			this._UpdateIsRequired = false;
		}
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x0003DFDC File Offset: 0x0003C1DC
	public void ForceUpdate()
	{
		if (this.isActive)
		{
			this._UpdateIsRequired = true;
		}
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0003DFF0 File Offset: 0x0003C1F0
	public bool RequiresUpdate()
	{
		return this.HasMoved() || this.isActive != this._wasActive || this._UpdateIsRequired;
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0003E018 File Offset: 0x0003C218
	public virtual void UsedForCut()
	{
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0003E01C File Offset: 0x0003C21C
	public void NotifyUpdated()
	{
		Simulator simulator = AStarPathfindingUtils.GetSimulator();
		RVOContourObstacle rvocontourObstacle = this.GetRVOContourObstacle(true);
		if (rvocontourObstacle)
		{
			rvocontourObstacle.SetObstaclesActive(simulator, this.isActive);
			if (this.HasMoved())
			{
				rvocontourObstacle.Move(simulator);
			}
			else if (this.isActive)
			{
				rvocontourObstacle.CreateDynamicEdgesIfNoStaticEdgesExist(simulator);
			}
		}
		this.lastPosition = this.tr.position;
		this.lastBounds = this.GetBounds();
		if (!this.lockRotation)
		{
			this.lastRotation = this.tr.rotation;
		}
		this._wasActive = this.isActive;
		this._UpdateIsRequired = false;
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x0003E0C4 File Offset: 0x0003C2C4
	private void CalculateMeshContour()
	{
		if (this.mesh == null)
		{
			return;
		}
		NavmeshCut.edges.Clear();
		NavmeshCut.pointers.Clear();
		Vector3[] vertices = this.mesh.vertices;
		int[] triangles = this.mesh.triangles;
		for (int i = 0; i < triangles.Length; i += 3)
		{
			if (Polygon.IsClockwise(vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]]))
			{
				int num = triangles[i];
				triangles[i] = triangles[i + 2];
				triangles[i + 2] = num;
			}
			NavmeshCut.edges[new Int2(triangles[i], triangles[i + 1])] = i;
			NavmeshCut.edges[new Int2(triangles[i + 1], triangles[i + 2])] = i;
			NavmeshCut.edges[new Int2(triangles[i + 2], triangles[i])] = i;
		}
		for (int j = 0; j < triangles.Length; j += 3)
		{
			for (int k = 0; k < 3; k++)
			{
				if (!NavmeshCut.edges.ContainsKey(new Int2(triangles[j + (k + 1) % 3], triangles[j + k % 3])))
				{
					NavmeshCut.pointers[triangles[j + k % 3]] = triangles[j + (k + 1) % 3];
				}
			}
		}
		List<Vector3[]> list = new List<Vector3[]>();
		List<Vector3> list2 = ListPool<Vector3>.Claim();
		for (int l = 0; l < vertices.Length; l++)
		{
			if (NavmeshCut.pointers.ContainsKey(l))
			{
				list2.Clear();
				int num2 = l;
				do
				{
					int num3 = NavmeshCut.pointers[num2];
					if (num3 == -1)
					{
						break;
					}
					NavmeshCut.pointers[num2] = -1;
					list2.Add(vertices[num2]);
					num2 = num3;
					if (num2 == -1)
					{
						goto Block_9;
					}
				}
				while (num2 != l);
				IL_20C:
				if (list2.Count > 0)
				{
					list.Add(list2.ToArray());
					goto IL_227;
				}
				goto IL_227;
				Block_9:
				Debug.LogError("Invalid Mesh '" + this.mesh.name + " in " + base.gameObject.name);
				goto IL_20C;
			}
			IL_227:;
		}
		ListPool<Vector3>.Release(list2);
		this.contours = list.ToArray();
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x0003E31C File Offset: 0x0003C51C
	public Bounds GetBounds()
	{
		switch (this.type)
		{
		case NavmeshCut.MeshType.Rectangle:
			NavmeshCut.rectangleContourPoints.Clear();
			this.CalculateRectangleContourPoints(ref NavmeshCut.rectangleContourPoints);
			this.bounds = GameUtils.CalculateBounds(NavmeshCut.rectangleContourPoints);
			this.bounds.size = new Vector3(this.bounds.size.x, this.height, this.bounds.size.z);
			break;
		case NavmeshCut.MeshType.Circle:
			if (!this.lockRotation)
			{
				this.bounds = new Bounds(this.tr.localToWorldMatrix.MultiplyPoint3x4(this.center), new Vector3(this.circleRadius * 2f, this.height, this.circleRadius * 2f));
			}
			else
			{
				this.bounds = new Bounds(base.transform.position + this.center, new Vector3(this.circleRadius * 2f, this.height, this.circleRadius * 2f));
			}
			break;
		case NavmeshCut.MeshType.CustomMesh:
			if (!(this.mesh == null))
			{
				Bounds bounds = this.mesh.bounds;
				if (!this.lockRotation)
				{
					Matrix4x4 localToWorldMatrix = this.tr.localToWorldMatrix;
					bounds.center *= this.meshScale;
					bounds.size *= this.meshScale;
					this.bounds = new Bounds(localToWorldMatrix.MultiplyPoint3x4(this.center + bounds.center), Vector3.zero);
					Vector3 max = bounds.max;
					Vector3 min = bounds.min;
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(max.x, max.y, max.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(min.x, max.y, max.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(min.x, max.y, min.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(max.x, max.y, min.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(max.x, min.y, max.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(min.x, min.y, max.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(min.x, min.y, min.z)));
					this.bounds.Encapsulate(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(max.x, min.y, min.z)));
					Vector3 size = this.bounds.size;
					size.y = Mathf.Max(size.y, this.height * this.tr.lossyScale.y);
					this.bounds.size = size;
				}
				else
				{
					Vector3 size2 = bounds.size * this.meshScale;
					size2.y = Mathf.Max(size2.y, this.height);
					this.bounds = new Bounds(base.transform.position + this.center + bounds.center * this.meshScale, size2);
				}
			}
			break;
		}
		return this.bounds;
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0003E76C File Offset: 0x0003C96C
	public void GetContour(List<List<IntPoint>> buffer)
	{
		if (this.circleResolution < 3)
		{
			this.circleResolution = 3;
		}
		Vector3 a = this.tr.position;
		switch (this.type)
		{
		case NavmeshCut.MeshType.Rectangle:
		{
			List<IntPoint> list = ListPool<IntPoint>.Claim();
			a = this.tr.position + this.center;
			NavmeshCut.rectangleContourPoints.Clear();
			this.CalculateRectangleContourPoints(ref NavmeshCut.rectangleContourPoints);
			for (int i = 0; i < NavmeshCut.rectangleContourPoints.Count; i++)
			{
				list.Add(this.V3ToIntPoint(NavmeshCut.rectangleContourPoints[i]));
			}
			buffer.Add(list);
			break;
		}
		case NavmeshCut.MeshType.Circle:
		{
			List<IntPoint> list = ListPool<IntPoint>.Claim(this.circleResolution);
			if (!this.lockRotation)
			{
				Matrix4x4 localToWorldMatrix = this.tr.localToWorldMatrix;
				for (int j = 0; j < this.circleResolution; j++)
				{
					list.Add(this.V3ToIntPoint(localToWorldMatrix.MultiplyPoint3x4(this.center + new Vector3(Mathf.Cos((float)(j * 2) * 3.1415927f / (float)this.circleResolution), 0f, Mathf.Sin((float)(j * 2) * 3.1415927f / (float)this.circleResolution)) * this.circleRadius)));
				}
			}
			else
			{
				a += this.center;
				for (int k = 0; k < this.circleResolution; k++)
				{
					list.Add(this.V3ToIntPoint(a + new Vector3(Mathf.Cos((float)(k * 2) * 3.1415927f / (float)this.circleResolution), 0f, Mathf.Sin((float)(k * 2) * 3.1415927f / (float)this.circleResolution)) * this.circleRadius));
				}
			}
			buffer.Add(list);
			break;
		}
		case NavmeshCut.MeshType.CustomMesh:
			if (this.mesh != this.lastMesh || this.contours == null)
			{
				this.CalculateMeshContour();
				this.lastMesh = this.mesh;
			}
			if (this.contours != null)
			{
				a += this.center;
				bool flag = Vector3.Dot(this.tr.up, Vector3.up) < 0f;
				for (int l = 0; l < this.contours.Length; l++)
				{
					Vector3[] array = this.contours[l];
					List<IntPoint> list = ListPool<IntPoint>.Claim(array.Length);
					if (!this.lockRotation)
					{
						Matrix4x4 localToWorldMatrix2 = this.tr.localToWorldMatrix;
						for (int m = 0; m < array.Length; m++)
						{
							list.Add(this.V3ToIntPoint(localToWorldMatrix2.MultiplyPoint3x4(this.center + array[m] * this.meshScale)));
						}
					}
					else
					{
						for (int n = 0; n < array.Length; n++)
						{
							list.Add(this.V3ToIntPoint(a + array[n] * this.meshScale));
						}
					}
					if (flag)
					{
						list.Reverse();
					}
					buffer.Add(list);
				}
			}
			break;
		}
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x0003EAC0 File Offset: 0x0003CCC0
	public IntPoint V3ToIntPoint(Vector3 p)
	{
		Int3 @int = (Int3)p;
		return new IntPoint((long)@int.x, (long)@int.z);
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x0003EAEC File Offset: 0x0003CCEC
	public Vector3 IntPointToV3(IntPoint p)
	{
		Int3 ob = new Int3((int)p.X, 0, (int)p.Y);
		return (Vector3)ob;
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0003EB18 File Offset: 0x0003CD18
	public void OnDrawGizmos()
	{
		if (this.tr == null)
		{
			this.tr = base.transform;
		}
		List<List<IntPoint>> list = ListPool<List<IntPoint>>.Claim();
		this.GetContour(list);
		Gizmos.color = NavmeshCut.GizmoColor;
		Bounds bounds = this.GetBounds();
		float y = bounds.min.y;
		Vector3 b = Vector3.up * (bounds.max.y - y);
		for (int i = 0; i < list.Count; i++)
		{
			List<IntPoint> list2 = list[i];
			for (int j = 0; j < list2.Count; j++)
			{
				Vector3 vector = this.IntPointToV3(list2[j]);
				vector.y = y;
				Vector3 vector2 = this.IntPointToV3(list2[(j + 1) % list2.Count]);
				vector2.y = y;
				Gizmos.DrawLine(vector, vector2);
				Gizmos.DrawLine(vector + b, vector2 + b);
				Gizmos.DrawLine(vector, vector + b);
				Gizmos.DrawLine(vector2, vector2 + b);
			}
		}
		ListPool<List<IntPoint>>.Release(list);
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0003EC50 File Offset: 0x0003CE50
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.Lerp(NavmeshCut.GizmoColor, new Color(1f, 1f, 1f, 0.2f), 0.9f);
		Bounds bounds = this.GetBounds();
		Gizmos.DrawCube(bounds.center, bounds.size);
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0003ECB8 File Offset: 0x0003CEB8
	public void CalculateRectangleContourPoints(ref Vector3 leftBottom, ref Vector3 rightBottom, ref Vector3 rightTop, ref Vector3 leftTop)
	{
		Vector3 forward;
		if (this.lockRotation)
		{
			forward = new Vector3(0f, 0f, 1f);
		}
		else
		{
			forward = this.tr.transform.forward;
			if (!GameUtils.NormalizeXZ(ref forward))
			{
				forward = new Vector3(0f, 0f, 1f);
			}
		}
		Vector3 a = new Vector3(forward.z, 0f, -forward.x);
		leftBottom = -this.rectangleSize.x * a + -this.rectangleSize.y * forward;
		rightBottom = this.rectangleSize.x * a + -this.rectangleSize.y * forward;
		rightTop = this.rectangleSize.x * a + this.rectangleSize.y * forward;
		leftTop = -this.rectangleSize.x * a + this.rectangleSize.y * forward;
		Vector3 a2 = this.tr.position + this.center;
		leftBottom = a2 + leftBottom * 0.5f;
		rightBottom = a2 + rightBottom * 0.5f;
		rightTop = a2 + rightTop * 0.5f;
		leftTop = a2 + leftTop * 0.5f;
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0003EE7C File Offset: 0x0003D07C
	private void CalculateRectangleContourPoints(ref List<Vector3> outPoints)
	{
		Vector3 item = default(Vector3);
		Vector3 item2 = default(Vector3);
		Vector3 item3 = default(Vector3);
		Vector3 item4 = default(Vector3);
		this.CalculateRectangleContourPoints(ref item, ref item2, ref item3, ref item4);
		outPoints.Add(item);
		outPoints.Add(item2);
		outPoints.Add(item3);
		outPoints.Add(item4);
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0003EED8 File Offset: 0x0003D0D8
	public RVOContourObstacle GetRVOContourObstacle(bool createIfRequired = true)
	{
		RVOContourObstacle rvocontourObstacle = base.gameObject.GetComponent<RVOContourObstacle>();
		if (!rvocontourObstacle && createIfRequired)
		{
			rvocontourObstacle = base.gameObject.AddComponent<RVOContourObstacle>();
		}
		return rvocontourObstacle;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0003EF10 File Offset: 0x0003D110
	private bool HasMoved()
	{
		return (this.tr.position - this.lastPosition).sqrMagnitude > this.updateDistance * this.updateDistance || (!this.lockRotation && Quaternion.Angle(this.lastRotation, this.tr.rotation) > this.updateRotationDistance);
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0003EF7C File Offset: 0x0003D17C
	private void SavePositionAndRotation()
	{
		this.lastPosition = this.tr.position;
		if (!this.lockRotation)
		{
			this.lastRotation = this.tr.rotation;
		}
	}

	// Token: 0x04000507 RID: 1287
	private static List<NavmeshCut> allCuts = new List<NavmeshCut>();

	// Token: 0x04000508 RID: 1288
	public bool lockRotation = true;

	// Token: 0x04000509 RID: 1289
	public bool isActive;

	// Token: 0x0400050A RID: 1290
	private NavmeshCut.MeshType type;

	// Token: 0x0400050B RID: 1291
	private Mesh mesh;

	// Token: 0x0400050C RID: 1292
	public Vector2 rectangleSize = new Vector2(1f, 1f);

	// Token: 0x0400050D RID: 1293
	private float circleRadius = 1f;

	// Token: 0x0400050E RID: 1294
	private int circleResolution = 6;

	// Token: 0x0400050F RID: 1295
	public float height = 1f;

	// Token: 0x04000510 RID: 1296
	private float meshScale = 1f;

	// Token: 0x04000511 RID: 1297
	public Vector3 center;

	// Token: 0x04000512 RID: 1298
	public float updateDistance = 0.4f;

	// Token: 0x04000513 RID: 1299
	public bool isDual;

	// Token: 0x04000514 RID: 1300
	public bool cutsAddedGeom = true;

	// Token: 0x04000515 RID: 1301
	public float updateRotationDistance = 10f;

	// Token: 0x04000516 RID: 1302
	private Vector3[][] contours;

	// Token: 0x04000517 RID: 1303
	protected Transform tr;

	// Token: 0x04000518 RID: 1304
	private Mesh lastMesh;

	// Token: 0x04000519 RID: 1305
	private Vector3 lastPosition;

	// Token: 0x0400051A RID: 1306
	private Quaternion lastRotation;

	// Token: 0x0400051B RID: 1307
	private Bounds bounds;

	// Token: 0x0400051C RID: 1308
	private Bounds lastBounds;

	// Token: 0x0400051D RID: 1309
	private bool _wasActive;

	// Token: 0x0400051E RID: 1310
	private bool _UpdateIsRequired;

	// Token: 0x0400051F RID: 1311
	private static readonly Dictionary<Int2, int> edges = new Dictionary<Int2, int>();

	// Token: 0x04000520 RID: 1312
	private static readonly Dictionary<int, int> pointers = new Dictionary<int, int>();

	// Token: 0x04000521 RID: 1313
	private static int NumRectangleContourPoints = 4;

	// Token: 0x04000522 RID: 1314
	private static List<Vector3> rectangleContourPoints = new List<Vector3>(NavmeshCut.NumRectangleContourPoints);

	// Token: 0x04000523 RID: 1315
	public static readonly Color GizmoColor = new Color(0.14509805f, 0.72156864f, 0.9372549f);

	// Token: 0x020000B1 RID: 177
	public enum MeshType
	{
		// Token: 0x04000526 RID: 1318
		Rectangle,
		// Token: 0x04000527 RID: 1319
		Circle,
		// Token: 0x04000528 RID: 1320
		CustomMesh
	}
}
