using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Pathfinding.Serialization;
using Pathfinding.Serialization.JsonFx;
using Pathfinding.Util;
using Pathfinding.Voxels;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000074 RID: 116
	[JsonOptIn]
	[Serializable]
	public class RecastGraph : NavGraph, IUpdatableGraph, IRaycastableGraph, INavmesh, INavmeshHolder, IFunnelGraph
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x00026BB8 File Offset: 0x00024DB8
		public override void CreateNodes(int number)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00026BC0 File Offset: 0x00024DC0
		public Bounds forcedBounds
		{
			get
			{
				return new Bounds(this.forcedBoundsCenter, this.forcedBoundsSize);
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00026BD4 File Offset: 0x00024DD4
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00026BDC File Offset: 0x00024DDC
		public BBTree bbTree
		{
			get
			{
				return this._bbTree;
			}
			set
			{
				this._bbTree = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00026BE8 File Offset: 0x00024DE8
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00026BF0 File Offset: 0x00024DF0
		public Int3[] vertices
		{
			get
			{
				return this._vertices;
			}
			set
			{
				this._vertices = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00026BFC File Offset: 0x00024DFC
		public Vector3[] vectorVertices
		{
			get
			{
				if (this._vectorVertices != null && this._vectorVertices.Length == this.vertices.Length)
				{
					return this._vectorVertices;
				}
				if (this.vertices == null)
				{
					return null;
				}
				this._vectorVertices = new Vector3[this.vertices.Length];
				for (int i = 0; i < this._vectorVertices.Length; i++)
				{
					this._vectorVertices[i] = (Vector3)this.vertices[i];
				}
				return this._vectorVertices;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00026C98 File Offset: 0x00024E98
		public TriangleMeshNode[] TriNodes
		{
			get
			{
				return this.nodes;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00026CA0 File Offset: 0x00024EA0
		public Int3 GetVertex(int index)
		{
			int num = index >> 12 & 524287;
			return this.tiles[num].GetVertex(index);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00026CC8 File Offset: 0x00024EC8
		public int GetTileIndex(int index)
		{
			return index >> 12 & 524287;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00026CD4 File Offset: 0x00024ED4
		public int GetVertexArrayIndex(int index)
		{
			return index & 4095;
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00026CE0 File Offset: 0x00024EE0
		public void GetTileCoordinates(int tileIndex, out int x, out int z)
		{
			z = Math.DivRem(tileIndex, this.tileXCount, out x);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00026CF4 File Offset: 0x00024EF4
		public RecastGraph.NavmeshTile[] GetTiles()
		{
			return this.tiles;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00026CFC File Offset: 0x00024EFC
		public Bounds GetTileBounds(int x, int z)
		{
			Bounds result = default(Bounds);
			result.SetMinMax(new Vector3((float)(x * this.tileSizeX) * this.cellSize, 0f, (float)(z * this.tileSizeZ) * this.cellSize) + this.forcedBounds.min, new Vector3((float)((x + 1) * this.tileSizeX) * this.cellSize, this.forcedBounds.size.y, (float)((z + 1) * this.tileSizeZ) * this.cellSize) + this.forcedBounds.min);
			return result;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00026DAC File Offset: 0x00024FAC
		public Bounds GetTileBounds(int x, int z, int width, int depth)
		{
			Bounds result = default(Bounds);
			result.SetMinMax(new Vector3((float)(x * this.tileSizeX) * this.cellSize, 0f, (float)(z * this.tileSizeZ) * this.cellSize) + this.forcedBounds.min, new Vector3((float)((x + width) * this.tileSizeX) * this.cellSize, this.forcedBounds.size.y, (float)((z + depth) * this.tileSizeZ) * this.cellSize) + this.forcedBounds.min);
			return result;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00026E5C File Offset: 0x0002505C
		public Int2 GetTileCoordinates(Vector3 p)
		{
			p -= this.forcedBounds.min;
			p.x /= this.cellSize * (float)this.tileSizeX;
			p.z /= this.cellSize * (float)this.tileSizeZ;
			return new Int2((int)p.x, (int)p.z);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00026ECC File Offset: 0x000250CC
		public override void OnDestroy()
		{
			base.OnDestroy();
			TriangleMeshNode.SetNavmeshHolder(this.active.astarData.GetGraphIndex(this), null);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00026EEC File Offset: 0x000250EC
		private static RecastGraph.NavmeshTile NewEmptyTile(int x, int z)
		{
			RecastGraph.NavmeshTile navmeshTile = new RecastGraph.NavmeshTile();
			navmeshTile.x = x;
			navmeshTile.z = z;
			navmeshTile.w = 1;
			navmeshTile.d = 1;
			navmeshTile.verts = new Int3[0];
			navmeshTile.tris = new int[0];
			navmeshTile.nodes = new TriangleMeshNode[0];
			navmeshTile.bbTree = new BBTree(navmeshTile);
			return navmeshTile;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00026F4C File Offset: 0x0002514C
		public override void GetNodes(GraphNodeDelegateCancelable del)
		{
			if (this.tiles == null)
			{
				return;
			}
			for (int i = 0; i < this.tiles.Length; i++)
			{
				if (this.tiles[i] != null && this.tiles[i].x + this.tiles[i].z * this.tileXCount == i)
				{
					TriangleMeshNode[] array = this.tiles[i].nodes;
					if (array != null)
					{
						int num = 0;
						while (num < array.Length && del(array[num]))
						{
							num++;
						}
					}
				}
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00026FF4 File Offset: 0x000251F4
		public Vector3 ClosestPointOnNode(TriangleMeshNode node, Vector3 pos)
		{
			return Polygon.ClosestPointOnTriangle((Vector3)this.GetVertex(node.v0), (Vector3)this.GetVertex(node.v1), (Vector3)this.GetVertex(node.v2), pos);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0002703C File Offset: 0x0002523C
		public bool ContainsPoint(TriangleMeshNode node, Vector3 pos)
		{
			return Polygon.IsClockwise((Vector3)this.GetVertex(node.v0), (Vector3)this.GetVertex(node.v1), pos) && Polygon.IsClockwise((Vector3)this.GetVertex(node.v1), (Vector3)this.GetVertex(node.v2), pos) && Polygon.IsClockwise((Vector3)this.GetVertex(node.v2), (Vector3)this.GetVertex(node.v0), pos);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x000270D4 File Offset: 0x000252D4
		public void SnapForceBoundsToScene()
		{
			List<ExtraMesh> sceneMeshes = this.GetSceneMeshes(this.forcedBounds);
			if (sceneMeshes.Count == 0)
			{
				return;
			}
			Bounds bounds = default(Bounds);
			bounds = sceneMeshes[0].bounds;
			for (int i = 1; i < sceneMeshes.Count; i++)
			{
				bounds.Encapsulate(sceneMeshes[i].bounds);
			}
			this.forcedBoundsCenter = bounds.center;
			this.forcedBoundsSize = bounds.size;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0002715C File Offset: 0x0002535C
		public void GetRecastMeshObjs(Bounds bounds, List<ExtraMesh> buffer)
		{
			List<RecastMeshObj> list = ListPool<RecastMeshObj>.Claim();
			RecastMeshObj.GetAllInBounds(list, bounds);
			Dictionary<Mesh, Vector3[]> dictionary = new Dictionary<Mesh, Vector3[]>();
			Dictionary<Mesh, int[]> dictionary2 = new Dictionary<Mesh, int[]>();
			for (int i = 0; i < list.Count; i++)
			{
				MeshFilter meshFilter = list[i].GetMeshFilter();
				if (meshFilter != null)
				{
					Mesh sharedMesh = meshFilter.sharedMesh;
					if (null == sharedMesh)
					{
						Debug.LogError("RecastGenerator.GetRecastMeshObjs(): " + meshFilter.name + " has a RecastMeshObj, but does not have a MeshFilter");
					}
					ExtraMesh item = default(ExtraMesh);
					item.matrix = meshFilter.GetComponent<Renderer>().localToWorldMatrix;
					item.original = meshFilter;
					item.area = list[i].area;
					if (dictionary.ContainsKey(sharedMesh))
					{
						item.vertices = dictionary[sharedMesh];
						item.triangles = dictionary2[sharedMesh];
					}
					else
					{
						item.vertices = sharedMesh.vertices;
						item.triangles = sharedMesh.triangles;
						dictionary[sharedMesh] = item.vertices;
						dictionary2[sharedMesh] = item.triangles;
					}
					item.bounds = meshFilter.GetComponent<Renderer>().bounds;
					buffer.Add(item);
				}
				else
				{
					Collider collider = list[i].GetCollider();
					if (collider == null)
					{
						Debug.LogError("RecastMeshObject (" + list[i].gameObject.name + ") didn't have a collider or MeshFilter attached");
					}
					else
					{
						ExtraMesh item2 = this.RasterizeCollider(collider);
						item2.area = list[i].area;
						if (item2.vertices != null)
						{
							buffer.Add(item2);
						}
					}
				}
			}
			this.capsuleCache.Clear();
			ListPool<RecastMeshObj>.Release(list);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00027330 File Offset: 0x00025530
		public List<ExtraMesh> GetSceneMeshes(Bounds bounds)
		{
			if ((this.tagMask != null && this.tagMask.Count > 0) || this.mask != 0)
			{
				MeshFilter[] array = UnityEngine.Object.FindObjectsOfType(typeof(MeshFilter)) as MeshFilter[];
				List<MeshFilter> list = new List<MeshFilter>(array.Length / 3);
				foreach (MeshFilter meshFilter in array)
				{
					if (meshFilter.GetComponent<Renderer>() != null && meshFilter.sharedMesh != null && meshFilter.GetComponent<Renderer>().enabled && ((1 << meshFilter.gameObject.layer & this.mask) == 1 << meshFilter.gameObject.layer || this.tagMask.Contains(meshFilter.tag)) && meshFilter.GetComponent<RecastMeshObj>() == null)
					{
						list.Add(meshFilter);
					}
				}
				List<ExtraMesh> list2 = new List<ExtraMesh>();
				Dictionary<Mesh, Vector3[]> dictionary = new Dictionary<Mesh, Vector3[]>();
				Dictionary<Mesh, int[]> dictionary2 = new Dictionary<Mesh, int[]>();
				HashSet<Mesh> hashSet = new HashSet<Mesh>();
				foreach (MeshFilter meshFilter2 in list)
				{
					if (meshFilter2.GetComponent<Renderer>().isPartOfStaticBatch)
					{
						Mesh sharedMesh = meshFilter2.sharedMesh;
						if (!hashSet.Contains(sharedMesh))
						{
							hashSet.Add(sharedMesh);
							ExtraMesh item = default(ExtraMesh);
							item.original = meshFilter2;
							if (dictionary.ContainsKey(sharedMesh))
							{
								item.vertices = dictionary[sharedMesh];
								item.triangles = dictionary2[sharedMesh];
							}
							else
							{
								item.vertices = sharedMesh.vertices;
								item.triangles = sharedMesh.triangles;
								dictionary[sharedMesh] = item.vertices;
								dictionary2[sharedMesh] = item.triangles;
							}
							item.bounds = meshFilter2.GetComponent<Renderer>().bounds;
							item.matrix = Matrix4x4.identity;
							list2.Add(item);
						}
						else
						{
							ExtraMesh extraMesh;
							for (int j = 0; j < list2.Count; j++)
							{
								if (list2[j].original == sharedMesh)
								{
									extraMesh = list2[j];
									break;
								}
							}
							extraMesh.bounds.Encapsulate(meshFilter2.GetComponent<Renderer>().bounds);
						}
					}
					else if (meshFilter2.GetComponent<Renderer>().bounds.Intersects(bounds))
					{
						Mesh sharedMesh2 = meshFilter2.sharedMesh;
						ExtraMesh item2 = default(ExtraMesh);
						item2.matrix = meshFilter2.GetComponent<Renderer>().localToWorldMatrix;
						item2.original = meshFilter2;
						if (GameUtils.IsGameObjectInLayerMask(meshFilter2.gameObject, this.excludeMask))
						{
							item2.area = -1;
						}
						if (dictionary.ContainsKey(sharedMesh2))
						{
							item2.vertices = dictionary[sharedMesh2];
							item2.triangles = dictionary2[sharedMesh2];
						}
						else
						{
							item2.vertices = sharedMesh2.vertices;
							item2.triangles = sharedMesh2.triangles;
							dictionary[sharedMesh2] = item2.vertices;
							dictionary2[sharedMesh2] = item2.triangles;
						}
						item2.bounds = meshFilter2.GetComponent<Renderer>().bounds;
						list2.Add(item2);
					}
				}
				return list2;
			}
			return new List<ExtraMesh>();
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x000276E0 File Offset: 0x000258E0
		public IntRect GetTouchingTiles(Bounds b)
		{
			b.center -= this.forcedBounds.min;
			IntRect intRect = new IntRect(Mathf.FloorToInt(b.min.x / ((float)this.tileSizeX * this.cellSize)), Mathf.FloorToInt(b.min.z / ((float)this.tileSizeZ * this.cellSize)), Mathf.FloorToInt(b.max.x / ((float)this.tileSizeX * this.cellSize)), Mathf.FloorToInt(b.max.z / ((float)this.tileSizeZ * this.cellSize)));
			intRect = IntRect.Intersection(intRect, new IntRect(0, 0, this.tileXCount - 1, this.tileZCount - 1));
			return intRect;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000277C4 File Offset: 0x000259C4
		public IntRect GetTouchingTilesRound(Bounds b)
		{
			b.center -= this.forcedBounds.min;
			IntRect intRect = new IntRect(Mathf.RoundToInt(b.min.x / ((float)this.tileSizeX * this.cellSize)), Mathf.RoundToInt(b.min.z / ((float)this.tileSizeZ * this.cellSize)), Mathf.RoundToInt(b.max.x / ((float)this.tileSizeX * this.cellSize)) - 1, Mathf.RoundToInt(b.max.z / ((float)this.tileSizeZ * this.cellSize)) - 1);
			intRect = IntRect.Intersection(intRect, new IntRect(0, 0, this.tileXCount - 1, this.tileZCount - 1));
			return intRect;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x000278AC File Offset: 0x00025AAC
		public GraphUpdateThreading CanUpdateAsync(GraphUpdateObject o)
		{
			if (o.updatePhysics)
			{
				return GraphUpdateThreading.SeparateAndUnityInit;
			}
			return GraphUpdateThreading.SeparateThread;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x000278BC File Offset: 0x00025ABC
		public void UpdateAreaInit(GraphUpdateObject o)
		{
			if (!o.updatePhysics)
			{
				return;
			}
			if (!this.dynamic)
			{
				throw new Exception("Recast graph must be marked as dynamic to enable graph updates");
			}
			RelevantGraphSurface.UpdateAllPositions();
			IntRect touchingTiles = this.GetTouchingTiles(o.bounds);
			Bounds bounds = default(Bounds);
			Vector3 min = this.forcedBounds.min;
			Vector3 max = this.forcedBounds.max;
			float num = (float)this.tileSizeX * this.cellSize;
			float num2 = (float)this.tileSizeZ * this.cellSize;
			bounds.SetMinMax(new Vector3((float)touchingTiles.xmin * num, 0f, (float)touchingTiles.ymin * num2) + min, new Vector3((float)(touchingTiles.xmax + 1) * num + min.x, max.y, (float)(touchingTiles.ymax + 1) * num2 + min.z));
			int num3 = Mathf.CeilToInt(this.characterRadius / this.cellSize);
			int num4 = num3 + 3;
			bounds.Expand(new Vector3((float)num4, 0f, (float)num4) * this.cellSize * 2f);
			Debug.DrawLine(bounds.min, bounds.max);
			List<ExtraMesh> inputExtraMeshes;
			if (!this.CollectMeshes(out inputExtraMeshes, bounds))
			{
			}
			Voxelize voxelize = this.globalVox;
			if (voxelize == null)
			{
				voxelize = new Voxelize(this.cellHeight, this.cellSize, this.walkableClimb, this.walkableHeight, this.maxSlope);
				voxelize.maxEdgeLength = this.maxEdgeLength;
				if (this.dynamic)
				{
					this.globalVox = voxelize;
				}
			}
			voxelize.inputExtraMeshes = inputExtraMeshes;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00027A6C File Offset: 0x00025C6C
		public void UpdateArea(GraphUpdateObject guo)
		{
			Bounds bounds = guo.bounds;
			bounds.center -= this.forcedBounds.min;
			IntRect a = new IntRect(Mathf.FloorToInt(bounds.min.x / ((float)this.tileSizeX * this.cellSize)), Mathf.FloorToInt(bounds.min.z / ((float)this.tileSizeZ * this.cellSize)), Mathf.FloorToInt(bounds.max.x / ((float)this.tileSizeX * this.cellSize)), Mathf.FloorToInt(bounds.max.z / ((float)this.tileSizeZ * this.cellSize)));
			a = IntRect.Intersection(a, new IntRect(0, 0, this.tileXCount - 1, this.tileZCount - 1));
			if (!guo.updatePhysics)
			{
				for (int i = a.ymin; i <= a.ymax; i++)
				{
					for (int j = a.xmin; j <= a.xmax; j++)
					{
						RecastGraph.NavmeshTile navmeshTile = this.tiles[i * this.tileXCount + j];
						navmeshTile.flag = true;
					}
				}
				for (int k = a.ymin; k <= a.ymax; k++)
				{
					for (int l = a.xmin; l <= a.xmax; l++)
					{
						RecastGraph.NavmeshTile navmeshTile2 = this.tiles[k * this.tileXCount + l];
						if (navmeshTile2.flag)
						{
							navmeshTile2.flag = false;
							NavMeshGraph.UpdateArea(guo, navmeshTile2);
						}
					}
				}
				return;
			}
			if (!this.dynamic)
			{
				throw new Exception("Recast graph must be marked as dynamic to enable graph updates with updatePhysics = true");
			}
			Voxelize voxelize = this.globalVox;
			if (voxelize == null)
			{
				throw new InvalidOperationException("No Voxelizer object. UpdateAreaInit should have been called before this function.");
			}
			for (int m = a.xmin; m <= a.xmax; m++)
			{
				for (int n = a.ymin; n <= a.ymax; n++)
				{
					this.RemoveConnectionsFromTile(this.tiles[m + n * this.tileXCount]);
				}
			}
			for (int num = a.xmin; num <= a.xmax; num++)
			{
				for (int num2 = a.ymin; num2 <= a.ymax; num2++)
				{
					this.BuildTileMesh(voxelize, num, num2);
				}
			}
			uint graphIndex = (uint)AstarPath.active.astarData.GetGraphIndex(this);
			for (int num3 = a.xmin; num3 <= a.xmax; num3++)
			{
				for (int num4 = a.ymin; num4 <= a.ymax; num4++)
				{
					RecastGraph.NavmeshTile navmeshTile3 = this.tiles[num3 + num4 * this.tileXCount];
					GraphNode[] array = navmeshTile3.nodes;
					for (int num5 = 0; num5 < array.Length; num5++)
					{
						array[num5].GraphIndex = graphIndex;
					}
				}
			}
			a = a.Expand(1);
			a = IntRect.Intersection(a, new IntRect(0, 0, this.tileXCount - 1, this.tileZCount - 1));
			for (int num6 = a.xmin; num6 <= a.xmax; num6++)
			{
				for (int num7 = a.ymin; num7 <= a.ymax; num7++)
				{
					if (num6 < this.tileXCount - 1 && a.Contains(num6 + 1, num7))
					{
						this.ConnectTiles(this.tiles[num6 + num7 * this.tileXCount], this.tiles[num6 + 1 + num7 * this.tileXCount]);
					}
					if (num7 < this.tileZCount - 1 && a.Contains(num6, num7 + 1))
					{
						this.ConnectTiles(this.tiles[num6 + num7 * this.tileXCount], this.tiles[num6 + (num7 + 1) * this.tileXCount]);
					}
				}
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00027EB0 File Offset: 0x000260B0
		public void ConnectTileWithNeighbours(RecastGraph.NavmeshTile tile)
		{
			if (tile.x > 0)
			{
				int num = tile.x - 1;
				for (int i = tile.z; i < tile.z + tile.d; i++)
				{
					this.ConnectTiles(this.tiles[num + i * this.tileXCount], tile);
				}
			}
			if (tile.x + tile.w < this.tileXCount)
			{
				int num2 = tile.x + tile.w;
				for (int j = tile.z; j < tile.z + tile.d; j++)
				{
					this.ConnectTiles(this.tiles[num2 + j * this.tileXCount], tile);
				}
			}
			if (tile.z > 0)
			{
				int num3 = tile.z - 1;
				for (int k = tile.x; k < tile.x + tile.w; k++)
				{
					this.ConnectTiles(this.tiles[k + num3 * this.tileXCount], tile);
				}
			}
			if (tile.z + tile.d < this.tileZCount)
			{
				int num4 = tile.z + tile.d;
				for (int l = tile.x; l < tile.x + tile.w; l++)
				{
					this.ConnectTiles(this.tiles[l + num4 * this.tileXCount], tile);
				}
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00028030 File Offset: 0x00026230
		public void RemoveConnectionsFromTile(RecastGraph.NavmeshTile tile)
		{
			if (tile.x > 0)
			{
				int num = tile.x - 1;
				for (int i = tile.z; i < tile.z + tile.d; i++)
				{
					this.RemoveConnectionsFromTo(this.tiles[num + i * this.tileXCount], tile);
				}
			}
			if (tile.x + tile.w < this.tileXCount)
			{
				int num2 = tile.x + tile.w;
				for (int j = tile.z; j < tile.z + tile.d; j++)
				{
					this.RemoveConnectionsFromTo(this.tiles[num2 + j * this.tileXCount], tile);
				}
			}
			if (tile.z > 0)
			{
				int num3 = tile.z - 1;
				for (int k = tile.x; k < tile.x + tile.w; k++)
				{
					this.RemoveConnectionsFromTo(this.tiles[k + num3 * this.tileXCount], tile);
				}
			}
			if (tile.z + tile.d < this.tileZCount)
			{
				int num4 = tile.z + tile.d;
				for (int l = tile.x; l < tile.x + tile.w; l++)
				{
					this.RemoveConnectionsFromTo(this.tiles[l + num4 * this.tileXCount], tile);
				}
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000281B0 File Offset: 0x000263B0
		public void RemoveConnectionsFromTo(RecastGraph.NavmeshTile a, RecastGraph.NavmeshTile b)
		{
			if (a == null || b == null)
			{
				return;
			}
			if (a == b)
			{
				return;
			}
			int num = b.x + b.z * this.tileXCount;
			for (int i = 0; i < a.nodes.Length; i++)
			{
				TriangleMeshNode triangleMeshNode = a.nodes[i];
				if (triangleMeshNode.connections != null)
				{
					for (int j = 0; j < triangleMeshNode.connections.Length; j++)
					{
						TriangleMeshNode triangleMeshNode2 = triangleMeshNode.connections[j] as TriangleMeshNode;
						if (triangleMeshNode2 != null)
						{
							int num2 = triangleMeshNode2.GetVertexIndex(0);
							num2 = (num2 >> 12 & 524287);
							if (num2 == num)
							{
								triangleMeshNode.RemoveConnection(triangleMeshNode.connections[j]);
								j--;
							}
						}
					}
				}
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00028288 File Offset: 0x00026488
		public override NNInfo GetNearest(Vector3 position, NNConstraint constraint, GraphNode hint)
		{
			return this.GetNearestForce(position, constraint);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x000282A0 File Offset: 0x000264A0
		public override NNInfo GetNearestForce(Vector3 position, NNConstraint constraint)
		{
			if (this.tiles == null)
			{
				return default(NNInfo);
			}
			Vector3 vector = position - this.forcedBounds.min;
			int num = Mathf.FloorToInt(vector.x / (this.cellSize * (float)this.tileSizeX));
			int num2 = Mathf.FloorToInt(vector.z / (this.cellSize * (float)this.tileSizeZ));
			num = Mathf.Clamp(num, 0, this.tileXCount - 1);
			num2 = Mathf.Clamp(num2, 0, this.tileZCount - 1);
			int num3 = Math.Max(this.tileXCount, this.tileZCount);
			NNInfo nninfo = default(NNInfo);
			float positiveInfinity = float.PositiveInfinity;
			bool flag = this.nearestSearchOnlyXZ || (constraint != null && constraint.distanceXZ);
			for (int i = 0; i < num3; i++)
			{
				if (!flag && positiveInfinity < (float)(i - 1) * this.cellSize * (float)Math.Max(this.tileSizeX, this.tileSizeZ))
				{
					break;
				}
				int num4 = Math.Min(i + num2 + 1, this.tileZCount);
				for (int j = Math.Max(-i + num2, 0); j < num4; j++)
				{
					int num5 = Math.Abs(i - Math.Abs(j - num2));
					if (-num5 + num >= 0)
					{
						int num6 = -num5 + num;
						RecastGraph.NavmeshTile navmeshTile = this.tiles[num6 + j * this.tileXCount];
						if (navmeshTile != null)
						{
							if (flag)
							{
								nninfo = navmeshTile.bbTree.QueryClosestXZ(position, constraint, ref positiveInfinity, nninfo);
								if (positiveInfinity < float.PositiveInfinity)
								{
									break;
								}
							}
							else
							{
								nninfo = navmeshTile.bbTree.QueryClosest(position, constraint, ref positiveInfinity, nninfo);
							}
						}
					}
					if (num5 != 0 && num5 + num < this.tileXCount)
					{
						int num7 = num5 + num;
						RecastGraph.NavmeshTile navmeshTile2 = this.tiles[num7 + j * this.tileXCount];
						if (navmeshTile2 != null)
						{
							if (flag)
							{
								nninfo = navmeshTile2.bbTree.QueryClosestXZ(position, constraint, ref positiveInfinity, nninfo);
								if (positiveInfinity < float.PositiveInfinity)
								{
									break;
								}
							}
							else
							{
								nninfo = navmeshTile2.bbTree.QueryClosest(position, constraint, ref positiveInfinity, nninfo);
							}
						}
					}
				}
			}
			nninfo.node = nninfo.constrainedNode;
			nninfo.constrainedNode = null;
			nninfo.clampedPosition = nninfo.constClampedPosition;
			return nninfo;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00028518 File Offset: 0x00026718
		public GraphNode PointOnNavmesh(Vector3 position, NNConstraint constraint)
		{
			if (this.tiles == null)
			{
				return null;
			}
			Vector3 vector = position - this.forcedBounds.min;
			int num = Mathf.FloorToInt(vector.x / (this.cellSize * (float)this.tileSizeX));
			int num2 = Mathf.FloorToInt(vector.z / (this.cellSize * (float)this.tileSizeZ));
			if (num < 0 || num2 < 0 || num >= this.tileXCount || num2 >= this.tileZCount)
			{
				return null;
			}
			RecastGraph.NavmeshTile navmeshTile = this.tiles[num + num2 * this.tileXCount];
			if (navmeshTile != null)
			{
				return navmeshTile.bbTree.QueryInside(position, constraint);
			}
			return null;
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000285D4 File Offset: 0x000267D4
		public void BuildFunnelCorridor(List<GraphNode> path, int startIndex, int endIndex, List<Vector3> left, List<Vector3> right)
		{
			NavMeshGraph.BuildFunnelCorridor(this, path, startIndex, endIndex, left, right);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000285E4 File Offset: 0x000267E4
		public void AddPortal(GraphNode n1, GraphNode n2, List<Vector3> left, List<Vector3> right)
		{
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000285E8 File Offset: 0x000267E8
		public static string GetRecastPath()
		{
			return Application.dataPath + "/Recast/recast";
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x000285FC File Offset: 0x000267FC
		public override void ScanInternal(OnScanStatus statusCallback)
		{
			TriangleMeshNode.SetNavmeshHolder(AstarPath.active.astarData.GetGraphIndex(this), this);
			this.ScanTiledNavmesh(statusCallback);
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0002861C File Offset: 0x0002681C
		public void SetUpNavMeshToFitOnOneTile()
		{
			this.forcedBoundsSize.x = (this.forcedBoundsSize.z = Mathf.Max(this.forcedBoundsSize.x, this.forcedBoundsSize.z));
			this.editorTileSize = (int)(this.forcedBoundsSize.x / this.cellSize + 10f);
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0002867C File Offset: 0x0002687C
		public void UseCenterTileOnly(bool useCenterTileOnly)
		{
			this._useCenterTileOnly = useCenterTileOnly;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00028688 File Offset: 0x00026888
		protected void ScanTiledNavmesh(OnScanStatus statusCallback)
		{
			if (this.generateFromInputMesh)
			{
				AStarPathfindingWalkableArea[] array = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingWalkableArea)) as AStarPathfindingWalkableArea[];
				if (this.isSingleInputMesh)
				{
					if (array.Length == 1)
					{
						this.GenerateTileFromInputMesh(array[0].gameObject.GetComponent<MeshFilter>().sharedMesh);
					}
				}
				else
				{
					this.GenerateTilesForZones(array);
				}
			}
			else
			{
				this.ScanAllTiles(statusCallback);
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000286FC File Offset: 0x000268FC
		protected void ScanAllTiles(OnScanStatus statusCallback)
		{
			int num = 0;
			int num2 = 0;
			this.CalculateNumberOfTiles(ref num, ref num2);
			this.tileXCount = num;
			this.tileZCount = num2;
			if (this.tileXCount * this.tileZCount > 524288)
			{
				throw new Exception(string.Concat(new object[]
				{
					"Too many tiles (",
					this.tileXCount * this.tileZCount,
					") maximum is ",
					524288,
					"\nTry disabling ASTAR_RECAST_LARGER_TILES under the 'Optimizations' tab in the A* inspector."
				}));
			}
			this.tiles = new RecastGraph.NavmeshTile[this.tileXCount * this.tileZCount];
			if (this.scanEmptyGraph)
			{
				for (int i = 0; i < num2; i++)
				{
					for (int j = 0; j < num; j++)
					{
						this.tiles[i * this.tileXCount + j] = RecastGraph.NewEmptyTile(j, i);
					}
				}
				return;
			}
			Console.WriteLine("Collecting Meshes");
			List<ExtraMesh> inputExtraMeshes;
			this.CollectMeshes(out inputExtraMeshes, this.forcedBounds);
			Voxelize voxelize = new Voxelize(this.cellHeight, this.cellSize, this.walkableClimb, this.walkableHeight, this.maxSlope);
			voxelize.inputExtraMeshes = inputExtraMeshes;
			voxelize.maxEdgeLength = this.maxEdgeLength;
			int num3 = this.tileXCount / 2;
			int num4 = this.tileZCount / 2;
			int num5 = -1;
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			for (int k = 0; k < num2; k++)
			{
				for (int l = 0; l < num; l++)
				{
					if (!this._useCenterTileOnly || (num4 == k && num3 == l))
					{
						int num6 = k * this.tileXCount + l;
						Console.WriteLine(string.Concat(new object[]
						{
							"Generating Tile #",
							num6,
							" of ",
							num2 * num
						}));
						if ((num6 * 10 / this.tiles.Length > num5 || stopwatch.ElapsedMilliseconds > 2000L) && statusCallback != null)
						{
							num5 = num6 * 10 / this.tiles.Length;
							stopwatch.Reset();
							stopwatch.Start();
							statusCallback(new Progress(AstarMath.MapToRange(0.1f, 0.9f, (float)num6 / (float)this.tiles.Length), string.Concat(new object[]
							{
								"Building Tile ",
								num6,
								"/",
								this.tiles.Length
							})));
						}
						this.BuildTileMesh(voxelize, l, k);
					}
				}
			}
			Console.WriteLine("Assigning Graph Indices");
			if (statusCallback != null)
			{
				statusCallback(new Progress(0.9f, "Connecting tiles"));
			}
			uint graphIndex = (uint)AstarPath.active.astarData.GetGraphIndex(this);
			GraphNodeDelegateCancelable del = delegate(GraphNode n)
			{
				n.GraphIndex = graphIndex;
				return true;
			};
			this.GetNodes(del);
			for (int m = 0; m < num2; m++)
			{
				for (int n2 = 0; n2 < num; n2++)
				{
					Console.WriteLine(string.Concat(new object[]
					{
						"Connecing Tile #",
						m * this.tileXCount + n2,
						" of ",
						num2 * num
					}));
					if (n2 < num - 1)
					{
						this.ConnectTiles(this.tiles[n2 + m * this.tileXCount], this.tiles[n2 + 1 + m * this.tileXCount]);
					}
					if (m < num2 - 1)
					{
						this.ConnectTiles(this.tiles[n2 + m * this.tileXCount], this.tiles[n2 + (m + 1) * this.tileXCount]);
					}
				}
			}
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00028ADC File Offset: 0x00026CDC
		private void CalculateNumberOfTiles(ref int outX, ref int outZ)
		{
			int num = (int)(this.forcedBounds.size.x / this.cellSize + 0.5f);
			int num2 = (int)(this.forcedBounds.size.z / this.cellSize + 0.5f);
			if (!this.useTiles)
			{
				this.tileSizeX = num;
				this.tileSizeZ = num2;
			}
			else
			{
				this.tileSizeX = this.editorTileSize;
				this.tileSizeZ = this.editorTileSize;
			}
			outX = (num + this.tileSizeX - 1) / this.tileSizeX;
			outZ = (num2 + this.tileSizeZ - 1) / this.tileSizeZ;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00028B94 File Offset: 0x00026D94
		private void GenerateTileFromInputMesh(Mesh inputMesh)
		{
			if (null == inputMesh)
			{
				return;
			}
			List<Vector3> allPoints = new List<Vector3>(inputMesh.vertices);
			Bounds bounds = GameUtils.CalculateBounds(allPoints);
			this.forcedBoundsCenter = bounds.center;
			this.forcedBoundsSize = bounds.size;
			this.SetUpNavMeshToFitOnOneTile();
			this.CalculateNumberOfTiles(ref this.tileXCount, ref this.tileZCount);
			if (this.tileXCount != 1 || this.tileZCount != 1)
			{
				Debug.LogError("Their should be only one tile when using a prebuilt nav mesh");
			}
			this.tiles = new RecastGraph.NavmeshTile[this.tileXCount * this.tileZCount];
			Int3[] array = new Int3[inputMesh.vertices.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (Int3)inputMesh.vertices[i];
			}
			this.tiles[0] = this.CreateTile(inputMesh.triangles, array, 0, 0);
			uint graphIndex = (uint)AstarPath.active.astarData.GetGraphIndex(this);
			GraphNodeDelegateCancelable del = delegate(GraphNode n)
			{
				n.GraphIndex = graphIndex;
				return true;
			};
			this.GetNodes(del);
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00028CC0 File Offset: 0x00026EC0
		private void GenerateTilesForZones(AStarPathfindingWalkableArea[] walkAreas)
		{
			if (walkAreas == null || walkAreas.Length == 0)
			{
				return;
			}
			LevelHelper y = UnityEngine.Object.FindObjectOfType(typeof(LevelHelper)) as LevelHelper;
			if (null == y)
			{
				return;
			}
			Vector3?[] array = new Vector3?[walkAreas.Length];
			Vector3?[] array2 = new Vector3?[walkAreas.Length];
			Vector3 vector;
			Vector3 a;
			this.CalculateAllZonesMinMax(walkAreas, out vector, out a, out array, out array2);
			this.forcedBoundsSize = a - vector;
			this.forcedBoundsCenter = vector + this.forcedBoundsSize * 0.5f;
			this.editorTileSize = (int)((float)EditorVars.GridSize / this.cellSize);
			this.CalculateNumberOfTiles(ref this.tileXCount, ref this.tileZCount);
			this.tiles = new RecastGraph.NavmeshTile[this.tileXCount * this.tileZCount];
			for (int i = 0; i < walkAreas.Length; i++)
			{
				if (array[i] != null && array2[i] != null)
				{
					Vector3 value = array[i].Value;
					Vector3 value2 = array2[i].Value;
					int z = (int)((value.z + 1f - vector.z) / (float)EditorVars.GridSize);
					int x = (int)((value.x + 1f - vector.x) / (float)EditorVars.GridSize);
					AStarPathfindingWalkableArea astarPathfindingWalkableArea = walkAreas[i];
					MeshFilter component = astarPathfindingWalkableArea.gameObject.GetComponent<MeshFilter>();
					if (null != component.sharedMesh)
					{
						Int3[] array3 = new Int3[component.sharedMesh.vertices.Length];
						for (int j = 0; j < array3.Length; j++)
						{
							Vector3 vector2 = new Vector3(component.sharedMesh.vertices[j].x, component.sharedMesh.vertices[j].y, component.sharedMesh.vertices[j].z);
							vector2 = astarPathfindingWalkableArea.transform.TransformPoint(vector2);
							vector2.x = ((vector2.x > value.x + 0.01f) ? vector2.x : value.x);
							vector2.x = ((vector2.x < value2.x - 0.01f) ? vector2.x : value2.x);
							vector2.z = ((vector2.z > value.z + 0.01f) ? vector2.z : value.z);
							vector2.z = ((vector2.z < value2.z - 0.01f) ? vector2.z : value2.z);
							array3[j] = (Int3)vector2;
						}
						RecastGraph.NavmeshTile navmeshTile = this.CreateTile(component.sharedMesh.triangles, array3, x, z);
						this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(x, z, this.tileXCount)] = navmeshTile;
					}
				}
			}
			uint graphIndex = (uint)AstarPath.active.astarData.GetGraphIndex(this);
			GraphNodeDelegateCancelable del = delegate(GraphNode n)
			{
				n.GraphIndex = graphIndex;
				return true;
			};
			this.GetNodes(del);
			for (int k = 0; k < this.tileZCount; k++)
			{
				for (int l = 0; l < this.tileXCount; l++)
				{
					this.CreateAndAddEmptyTileIfNonExists(l, k);
					this.CreateAndAddEmptyTileIfNonExists(l + 1, k);
					this.CreateAndAddEmptyTileIfNonExists(l, k + 1);
					if (l < this.tileXCount - 1)
					{
						this.ConnectTiles(this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(l, k, this.tileXCount)], this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(l + 1, k, this.tileXCount)]);
					}
					if (k < this.tileZCount - 1)
					{
						this.ConnectTiles(this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(l, k, this.tileXCount)], this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(l, k + 1, this.tileXCount)]);
					}
				}
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00029100 File Offset: 0x00027300
		private void CalculateAllZonesMinMax(AStarPathfindingWalkableArea[] walkAreas, out Vector3 outMin, out Vector3 outMax, out Vector3?[] individualZonesMin, out Vector3?[] individualZonesMax)
		{
			individualZonesMin = new Vector3?[walkAreas.Length];
			individualZonesMax = new Vector3?[walkAreas.Length];
			outMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
			outMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			for (int i = 0; i < walkAreas.Length; i++)
			{
				ZoneDescriptor zoneDescriptor = GameUtils.FindFirstComponentUpwards<ZoneDescriptor>(walkAreas[i].transform);
				if (zoneDescriptor != null)
				{
					ZoneDescriptor.CalculateZoneMinAndMax(ref zero, ref zero2, zoneDescriptor.transform);
					outMin.x = ((zero.x >= outMin.x) ? outMin.x : zero.x);
					outMax.x = ((zero2.x <= outMax.x) ? outMax.x : zero2.x);
					outMin.y = ((zero.y >= outMin.y) ? outMin.y : zero.y);
					outMax.y = ((zero2.y <= outMax.y) ? outMax.y : zero2.y);
					outMin.z = ((zero.z >= outMin.z) ? outMin.z : zero.z);
					outMax.z = ((zero2.z <= outMax.z) ? outMax.z : zero2.z);
					individualZonesMin[i] = new Vector3?(zero);
					individualZonesMax[i] = new Vector3?(zero2);
				}
				else
				{
					individualZonesMin[i] = null;
					individualZonesMax[i] = null;
				}
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000292F0 File Offset: 0x000274F0
		private int Convert2DArrayCoordTo1DArrayCoord(int x, int z, int xMax)
		{
			return x + z * xMax;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x000292F8 File Offset: 0x000274F8
		private void CreateAndAddEmptyTileIfNonExists(int x, int z)
		{
			if (this.tiles != null && x < this.tileXCount && z < this.tileZCount && this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(x, z, this.tileXCount)] == null)
			{
				Int3[] verts = new Int3[0];
				int[] tris = new int[0];
				RecastGraph.NavmeshTile navmeshTile = this.CreateTile(tris, verts, x, z);
				this.tiles[this.Convert2DArrayCoordTo1DArrayCoord(navmeshTile.x, navmeshTile.z, this.tileXCount)] = navmeshTile;
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0002937C File Offset: 0x0002757C
		public static void DestroyWalkableAreaObjects()
		{
			AStarPathfindingWalkableArea[] array = UnityEngine.Object.FindObjectsOfType(typeof(AStarPathfindingWalkableArea)) as AStarPathfindingWalkableArea[];
			foreach (AStarPathfindingWalkableArea astarPathfindingWalkableArea in array)
			{
				UnityEngine.Object.DestroyImmediate(astarPathfindingWalkableArea.gameObject);
			}
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000293C4 File Offset: 0x000275C4
		public static void DestroyRecastMeshObjComponents()
		{
			RecastMeshObj[] array = UnityEngine.Object.FindObjectsOfType(typeof(RecastMeshObj)) as RecastMeshObj[];
			foreach (RecastMeshObj obj in array)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00029408 File Offset: 0x00027608
		protected void BuildTileMesh(Voxelize vox, int x, int z)
		{
			float num = (float)this.tileSizeX * this.cellSize;
			float num2 = (float)this.tileSizeZ * this.cellSize;
			int num3 = Mathf.CeilToInt(this.characterRadius / this.cellSize);
			Vector3 min = this.forcedBounds.min;
			Vector3 max = this.forcedBounds.max;
			Bounds forcedBounds = default(Bounds);
			forcedBounds.SetMinMax(new Vector3((float)x * num, 0f, (float)z * num2) + min, new Vector3((float)(x + 1) * num + min.x, max.y, (float)(z + 1) * num2 + min.z));
			vox.borderSize = num3 + 3;
			forcedBounds.Expand(new Vector3((float)vox.borderSize, 0f, (float)vox.borderSize) * this.cellSize * 2f);
			vox.forcedBounds = forcedBounds;
			vox.width = this.tileSizeX + vox.borderSize * 2;
			vox.depth = this.tileSizeZ + vox.borderSize * 2;
			if (!this.useTiles && this.relevantGraphSurfaceMode == RecastGraph.RelevantGraphSurfaceMode.OnlyForCompletelyInsideTile)
			{
				vox.relevantGraphSurfaceMode = RecastGraph.RelevantGraphSurfaceMode.RequireForAll;
			}
			else
			{
				vox.relevantGraphSurfaceMode = this.relevantGraphSurfaceMode;
			}
			vox.minRegionSize = Mathf.RoundToInt(this.minRegionSize / (this.cellSize * this.cellSize));
			vox.Init();
			vox.CollectMeshes();
			vox.VoxelizeInput();
			if (this.importMode && File.Exists(string.Concat(new object[]
			{
				Application.dataPath,
				"/tile.",
				x,
				".",
				z
			})))
			{
				FileStream fileStream = File.OpenRead(string.Concat(new object[]
				{
					Application.dataPath,
					"/tile.",
					x,
					".",
					z
				}));
				byte[] array = new byte[fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
				VoxelArea voxelArea = new VoxelArea(vox.width, vox.depth);
				VoxelSerializeUtility.DeserializeVoxelAreaData(array, voxelArea);
				VoxelSerializeUtility.MergeVoxelAreaData(voxelArea, vox.voxelArea, vox.voxelWalkableClimb);
			}
			if (this.exportMode)
			{
				FileStream fileStream2 = File.Create(string.Concat(new object[]
				{
					Application.dataPath,
					"/tile.",
					x,
					".",
					z
				}));
				byte[] array2 = VoxelSerializeUtility.SerializeVoxelAreaData(vox.voxelArea);
				fileStream2.Write(array2, 0, array2.Length);
				fileStream2.Close();
			}
			vox.FilterLedges(vox.voxelWalkableHeight, vox.voxelWalkableClimb, vox.cellSize, vox.cellHeight, vox.forcedBounds.min);
			vox.FilterLowHeightSpans(vox.voxelWalkableHeight, vox.cellSize, vox.cellHeight, vox.forcedBounds.min);
			vox.BuildCompactField();
			vox.BuildVoxelConnections();
			vox.ErodeWalkableArea(num3);
			vox.BuildDistanceField();
			vox.BuildRegions();
			VoxelContourSet cset = new VoxelContourSet();
			vox.BuildContours(this.contourMaxError, 1, cset, 1);
			VoxelMesh voxelMesh;
			vox.BuildPolyMesh(cset, 3, out voxelMesh);
			for (int i = 0; i < voxelMesh.verts.Length; i++)
			{
				voxelMesh.verts[i] = voxelMesh.verts[i] * 1000 * vox.cellScale + (Int3)vox.voxelOffset;
			}
			RecastGraph.NavmeshTile navmeshTile = this.CreateTile(voxelMesh.tris, voxelMesh.verts, x, z);
			this.tiles[navmeshTile.x + navmeshTile.z * this.tileXCount] = navmeshTile;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000297F4 File Offset: 0x000279F4
		private RecastGraph.NavmeshTile CreateTile(int[] tris, Int3[] verts, int x, int z)
		{
			if (tris == null)
			{
				throw new ArgumentNullException("The mesh must be valid. tris is null.");
			}
			if (verts == null)
			{
				throw new ArgumentNullException("The mesh must be valid. verts is null.");
			}
			RecastGraph.NavmeshTile navmeshTile = new RecastGraph.NavmeshTile();
			navmeshTile.x = x;
			navmeshTile.z = z;
			navmeshTile.w = 1;
			navmeshTile.d = 1;
			navmeshTile.tris = tris;
			navmeshTile.verts = verts;
			navmeshTile.bbTree = new BBTree(navmeshTile);
			if (navmeshTile.tris.Length % 3 != 0)
			{
				throw new ArgumentException("Indices array's length must be a multiple of 3 (mesh.tris)");
			}
			if (navmeshTile.verts.Length >= 4095)
			{
				throw new ArgumentException("Too many vertices per tile (more than " + 4095 + ").\nTry enabling ASTAR_RECAST_LARGER_TILES under the 'Optimizations' tab in the A* Inspector");
			}
			Dictionary<Int3, int> dictionary = this.cachedInt3_int_dict;
			dictionary.Clear();
			int[] array = new int[navmeshTile.verts.Length];
			int num = 0;
			for (int i = 0; i < navmeshTile.verts.Length; i++)
			{
				try
				{
					dictionary.Add(navmeshTile.verts[i], num);
					array[i] = num;
					navmeshTile.verts[num] = navmeshTile.verts[i];
					num++;
				}
				catch
				{
					array[i] = dictionary[navmeshTile.verts[i]];
				}
			}
			for (int j = 0; j < navmeshTile.tris.Length; j++)
			{
				navmeshTile.tris[j] = array[navmeshTile.tris[j]];
			}
			Int3[] array2 = new Int3[num];
			for (int k = 0; k < num; k++)
			{
				array2[k] = navmeshTile.verts[k];
			}
			navmeshTile.verts = array2;
			TriangleMeshNode[] array3 = new TriangleMeshNode[navmeshTile.tris.Length / 3];
			navmeshTile.nodes = array3;
			int graphIndex = AstarPath.active.astarData.graphs.Length;
			TriangleMeshNode.SetNavmeshHolder(graphIndex, navmeshTile);
			int num2 = x + z * this.tileXCount;
			num2 <<= 12;
			for (int l = 0; l < array3.Length; l++)
			{
				TriangleMeshNode triangleMeshNode = new TriangleMeshNode(this.active);
				array3[l] = triangleMeshNode;
				triangleMeshNode.GraphIndex = (uint)graphIndex;
				triangleMeshNode.v0 = (navmeshTile.tris[l * 3] | num2);
				triangleMeshNode.v1 = (navmeshTile.tris[l * 3 + 1] | num2);
				triangleMeshNode.v2 = (navmeshTile.tris[l * 3 + 2] | num2);
				if (!Polygon.IsClockwise(triangleMeshNode.GetVertex(0), triangleMeshNode.GetVertex(1), triangleMeshNode.GetVertex(2)))
				{
					int v = triangleMeshNode.v0;
					triangleMeshNode.v0 = triangleMeshNode.v2;
					triangleMeshNode.v2 = v;
				}
				triangleMeshNode.Walkable = true;
				triangleMeshNode.Penalty = this.initialPenalty;
				triangleMeshNode.UpdatePositionFromVertices();
				navmeshTile.bbTree.Insert(triangleMeshNode);
			}
			this.CreateNodeConnections(navmeshTile.nodes);
			TriangleMeshNode.SetNavmeshHolder(graphIndex, null);
			return navmeshTile;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00029B28 File Offset: 0x00027D28
		private void CreateNodeConnections(TriangleMeshNode[] nodes)
		{
			List<MeshNode> list = ListPool<MeshNode>.Claim();
			List<uint> list2 = ListPool<uint>.Claim();
			Dictionary<Int2, int> dictionary = this.cachedInt2_int_dict;
			dictionary.Clear();
			for (int i = 0; i < nodes.Length; i++)
			{
				TriangleMeshNode triangleMeshNode = nodes[i];
				int vertexCount = triangleMeshNode.GetVertexCount();
				for (int j = 0; j < vertexCount; j++)
				{
					try
					{
						dictionary.Add(new Int2(triangleMeshNode.GetVertexIndex(j), triangleMeshNode.GetVertexIndex((j + 1) % vertexCount)), i);
					}
					catch (Exception)
					{
					}
				}
			}
			foreach (TriangleMeshNode triangleMeshNode2 in nodes)
			{
				list.Clear();
				list2.Clear();
				int vertexCount2 = triangleMeshNode2.GetVertexCount();
				for (int l = 0; l < vertexCount2; l++)
				{
					int vertexIndex = triangleMeshNode2.GetVertexIndex(l);
					int vertexIndex2 = triangleMeshNode2.GetVertexIndex((l + 1) % vertexCount2);
					int num;
					if (dictionary.TryGetValue(new Int2(vertexIndex2, vertexIndex), out num))
					{
						TriangleMeshNode triangleMeshNode3 = nodes[num];
						int vertexCount3 = triangleMeshNode3.GetVertexCount();
						for (int m = 0; m < vertexCount3; m++)
						{
							if (triangleMeshNode3.GetVertexIndex(m) == vertexIndex2 && triangleMeshNode3.GetVertexIndex((m + 1) % vertexCount3) == vertexIndex)
							{
								uint costMagnitude = (uint)(triangleMeshNode2.position - triangleMeshNode3.position).costMagnitude;
								list.Add(triangleMeshNode3);
								list2.Add(costMagnitude);
								break;
							}
						}
					}
				}
				triangleMeshNode2.connections = list.ToArray();
				triangleMeshNode2.connectionCosts = list2.ToArray();
			}
			ListPool<MeshNode>.Release(list);
			ListPool<uint>.Release(list2);
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00029CF0 File Offset: 0x00027EF0
		private void ConnectTiles(RecastGraph.NavmeshTile tile1, RecastGraph.NavmeshTile tile2)
		{
			if (tile1 == null)
			{
				return;
			}
			if (tile2 == null)
			{
				return;
			}
			if (tile1.nodes == null)
			{
				throw new ArgumentException("tile1 does not contain any nodes");
			}
			if (tile2.nodes == null)
			{
				throw new ArgumentException("tile2 does not contain any nodes");
			}
			int num = Mathf.Clamp(tile2.x, tile1.x, tile1.x + tile1.w - 1);
			int num2 = Mathf.Clamp(tile1.x, tile2.x, tile2.x + tile2.w - 1);
			int num3 = Mathf.Clamp(tile2.z, tile1.z, tile1.z + tile1.d - 1);
			int num4 = Mathf.Clamp(tile1.z, tile2.z, tile2.z + tile2.d - 1);
			int num5;
			int i;
			int num6;
			int num7;
			float num8;
			if (num == num2)
			{
				num5 = 2;
				i = 0;
				num6 = num3;
				num7 = num4;
				num8 = (float)this.tileSizeZ * this.cellSize;
			}
			else
			{
				if (num3 != num4)
				{
					throw new ArgumentException("Tiles are not adjacent (neither x or z coordinates match)");
				}
				num5 = 0;
				i = 2;
				num6 = num;
				num7 = num2;
				num8 = (float)this.tileSizeX * this.cellSize;
			}
			if (Math.Abs(num6 - num7) != 1)
			{
				Debug.Log(string.Concat(new object[]
				{
					tile1.x,
					" ",
					tile1.z,
					" ",
					tile1.w,
					" ",
					tile1.d,
					"\n",
					tile2.x,
					" ",
					tile2.z,
					" ",
					tile2.w,
					" ",
					tile2.d,
					"\n",
					num,
					" ",
					num3,
					" ",
					num2,
					" ",
					num4
				}));
				throw new ArgumentException(string.Concat(new object[]
				{
					"Tiles are not adjacent (tile coordinates must differ by exactly 1. Got '",
					num6,
					"' and '",
					num7,
					"')"
				}));
			}
			int num9 = (int)Math.Round((double)(((float)Math.Max(num6, num7) * num8 + this.forcedBounds.min[num5]) * 1000f));
			Int3 tolerance = new Int3(new Vector3(0f, (!this.generateFromInputMesh) ? this.walkableClimb : this.heightZoneLinkTolerance, 0f));
			TriangleMeshNode[] array = tile1.nodes;
			TriangleMeshNode[] array2 = tile2.nodes;
			foreach (TriangleMeshNode triangleMeshNode in array)
			{
				int vertexCount = triangleMeshNode.GetVertexCount();
				for (int k = 0; k < vertexCount; k++)
				{
					Int3 vertex = triangleMeshNode.GetVertex(k);
					Int3 vertex2 = triangleMeshNode.GetVertex((k + 1) % vertexCount);
					if (Math.Abs(vertex[num5] - num9) < 2 && Math.Abs(vertex2[num5] - num9) < 2)
					{
						int num10 = Math.Min(vertex[i], vertex2[i]);
						int num11 = Math.Max(vertex[i], vertex2[i]);
						if (num10 != num11)
						{
							foreach (TriangleMeshNode triangleMeshNode2 in array2)
							{
								int vertexCount2 = triangleMeshNode2.GetVertexCount();
								for (int m = 0; m < vertexCount2; m++)
								{
									Int3 vertex3 = triangleMeshNode2.GetVertex(m);
									Int3 vertex4 = triangleMeshNode2.GetVertex((m + 1) % vertexCount);
									if (Math.Abs(vertex3[num5] - num9) < 2 && Math.Abs(vertex4[num5] - num9) < 2)
									{
										int num12 = Math.Min(vertex3[i], vertex4[i]);
										int num13 = Math.Max(vertex3[i], vertex4[i]);
										if (num12 != num13)
										{
											if (num11 > num12 && num10 < num13 && ((vertex == vertex3 && vertex2 == vertex4) || (vertex == vertex4 && vertex2 == vertex3) || Polygon.DoLinesYIntersect(vertex, vertex2, vertex3, vertex4, tolerance)))
											{
												uint costMagnitude = (uint)(triangleMeshNode.position - triangleMeshNode2.position).costMagnitude;
												triangleMeshNode.AddConnection(triangleMeshNode2, costMagnitude);
												triangleMeshNode2.AddConnection(triangleMeshNode, costMagnitude);
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0002A20C File Offset: 0x0002840C
		public void StartBatchTileUpdate()
		{
			if (this.batchTileUpdate)
			{
				throw new InvalidOperationException("Calling StartBatchLoad when batching is already enabled");
			}
			this.batchTileUpdate = true;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0002A22C File Offset: 0x0002842C
		public void EndBatchTileUpdate()
		{
			if (!this.batchTileUpdate)
			{
				throw new InvalidOperationException("Calling EndBatchLoad when batching not enabled");
			}
			this.batchTileUpdate = false;
			int num = this.tileXCount;
			int num2 = this.tileZCount;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					this.tiles[j + i * this.tileXCount].flag = false;
				}
			}
			for (int k = 0; k < this.batchUpdatedTiles.Count; k++)
			{
				this.tiles[this.batchUpdatedTiles[k]].flag = true;
			}
			for (int l = 0; l < num2; l++)
			{
				for (int m = 0; m < num; m++)
				{
					if (m < num - 1 && (this.tiles[m + l * this.tileXCount].flag || this.tiles[m + 1 + l * this.tileXCount].flag) && this.tiles[m + l * this.tileXCount] != this.tiles[m + 1 + l * this.tileXCount])
					{
						this.ConnectTiles(this.tiles[m + l * this.tileXCount], this.tiles[m + 1 + l * this.tileXCount]);
					}
					if (l < num2 - 1 && (this.tiles[m + l * this.tileXCount].flag || this.tiles[m + (l + 1) * this.tileXCount].flag) && this.tiles[m + l * this.tileXCount] != this.tiles[m + (l + 1) * this.tileXCount])
					{
						this.ConnectTiles(this.tiles[m + l * this.tileXCount], this.tiles[m + (l + 1) * this.tileXCount]);
					}
				}
			}
			this.batchUpdatedTiles.Clear();
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0002A454 File Offset: 0x00028654
		public void ReplaceTile(int x, int z, Int3[] verts, int[] tris, bool worldSpace)
		{
			this.ReplaceTile(x, z, 1, 1, verts, tris, worldSpace);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0002A470 File Offset: 0x00028670
		public void ReplaceTile(int x, int z, int w, int d, Int3[] verts, int[] tris, bool worldSpace)
		{
			if (x + w > this.tileXCount || z + d > this.tileZCount || x < 0 || z < 0)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"Tile is placed at an out of bounds position or extends out of the graph bounds (",
					x,
					", ",
					z,
					" [",
					w,
					", ",
					d,
					"] ",
					this.tileXCount,
					" ",
					this.tileZCount,
					")"
				}));
			}
			if (w < 1 || d < 1)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"width and depth must be greater or equal to 1. Was ",
					w,
					", ",
					d
				}));
			}
			for (int i = z; i < z + d; i++)
			{
				for (int j = x; j < x + w; j++)
				{
					RecastGraph.NavmeshTile navmeshTile = this.tiles[j + i * this.tileXCount];
					if (navmeshTile != null)
					{
						this.RemoveConnectionsFromTile(navmeshTile);
						for (int k = 0; k < navmeshTile.nodes.Length; k++)
						{
							navmeshTile.nodes[k].Destroy();
						}
						for (int l = navmeshTile.z; l < navmeshTile.z + navmeshTile.d; l++)
						{
							for (int m = navmeshTile.x; m < navmeshTile.x + navmeshTile.w; m++)
							{
								RecastGraph.NavmeshTile navmeshTile2 = this.tiles[m + l * this.tileXCount];
								if (navmeshTile2 == null || navmeshTile2 != navmeshTile)
								{
									throw new Exception("This should not happen");
								}
								if (l < z || l >= z + d || m < x || m >= x + w)
								{
									this.tiles[m + l * this.tileXCount] = RecastGraph.NewEmptyTile(m, l);
									if (this.batchTileUpdate)
									{
										this.batchUpdatedTiles.Add(m + l * this.tileXCount);
									}
								}
								else
								{
									this.tiles[m + l * this.tileXCount] = null;
								}
							}
						}
					}
				}
			}
			RecastGraph.NavmeshTile navmeshTile3 = new RecastGraph.NavmeshTile();
			navmeshTile3.x = x;
			navmeshTile3.z = z;
			navmeshTile3.w = w;
			navmeshTile3.d = d;
			navmeshTile3.tris = tris;
			navmeshTile3.verts = verts;
			navmeshTile3.bbTree = new BBTree(navmeshTile3);
			if (navmeshTile3.tris.Length % 3 != 0)
			{
				throw new ArgumentException("Triangle array's length must be a multiple of 3 (tris)");
			}
			if (navmeshTile3.verts.Length > 65535)
			{
				throw new ArgumentException("Too many vertices per tile (more than 65535)");
			}
			if (!worldSpace)
			{
				if (!Mathf.Approximately((float)(x * this.tileSizeX) * this.cellSize * 1000f, (float)Math.Round((double)((float)(x * this.tileSizeX) * this.cellSize * 1000f))))
				{
					Debug.LogWarning("Possible numerical imprecision. Consider adjusting tileSize and/or cellSize");
				}
				if (!Mathf.Approximately((float)(z * this.tileSizeZ) * this.cellSize * 1000f, (float)Math.Round((double)((float)(z * this.tileSizeZ) * this.cellSize * 1000f))))
				{
					Debug.LogWarning("Possible numerical imprecision. Consider adjusting tileSize and/or cellSize");
				}
				Int3 rhs = (Int3)(new Vector3((float)(x * this.tileSizeX) * this.cellSize, 0f, (float)(z * this.tileSizeZ) * this.cellSize) + this.forcedBounds.min);
				for (int n = 0; n < verts.Length; n++)
				{
					verts[n] += rhs;
				}
			}
			TriangleMeshNode[] array = new TriangleMeshNode[navmeshTile3.tris.Length / 3];
			navmeshTile3.nodes = array;
			int graphIndex = AstarPath.active.astarData.graphs.Length;
			TriangleMeshNode.SetNavmeshHolder(graphIndex, navmeshTile3);
			int num = x + z * this.tileXCount;
			num <<= 12;
			for (int num2 = 0; num2 < array.Length; num2++)
			{
				TriangleMeshNode triangleMeshNode = new TriangleMeshNode(this.active);
				array[num2] = triangleMeshNode;
				triangleMeshNode.GraphIndex = (uint)graphIndex;
				triangleMeshNode.v0 = (navmeshTile3.tris[num2 * 3] | num);
				triangleMeshNode.v1 = (navmeshTile3.tris[num2 * 3 + 1] | num);
				triangleMeshNode.v2 = (navmeshTile3.tris[num2 * 3 + 2] | num);
				if (!Polygon.IsClockwise(triangleMeshNode.GetVertex(0), triangleMeshNode.GetVertex(1), triangleMeshNode.GetVertex(2)))
				{
					int v = triangleMeshNode.v0;
					triangleMeshNode.v0 = triangleMeshNode.v2;
					triangleMeshNode.v2 = v;
				}
				triangleMeshNode.Walkable = true;
				triangleMeshNode.Penalty = this.initialPenalty;
				triangleMeshNode.UpdatePositionFromVertices();
				navmeshTile3.bbTree.Insert(triangleMeshNode);
			}
			this.CreateNodeConnections(navmeshTile3.nodes);
			for (int num3 = z; num3 < z + d; num3++)
			{
				for (int num4 = x; num4 < x + w; num4++)
				{
					this.tiles[num4 + num3 * this.tileXCount] = navmeshTile3;
				}
			}
			if (this.batchTileUpdate)
			{
				this.batchUpdatedTiles.Add(x + z * this.tileXCount);
			}
			else
			{
				this.ConnectTileWithNeighbours(navmeshTile3);
			}
			TriangleMeshNode.SetNavmeshHolder(graphIndex, null);
			graphIndex = AstarPath.active.astarData.GetGraphIndex(this);
			for (int num5 = 0; num5 < array.Length; num5++)
			{
				array[num5].GraphIndex = (uint)graphIndex;
			}
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0002AA68 File Offset: 0x00028C68
		protected void ScanCRecast()
		{
			Debug.LogError("The C++ version of recast can only be used in osx editor or osx standalone mode, I'm sure it cannot be used in the webplayer, but other platforms are not tested yet\nIf you are in the Unity Editor, try switching Platform to OSX Standalone just when scanning, scanned graphs can be cached to enable them to be used in a webplayer.");
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0002AA74 File Offset: 0x00028C74
		private void CollectTreeMeshes(List<ExtraMesh> extraMeshes, Terrain terrain)
		{
			TerrainData terrainData = terrain.terrainData;
			for (int i = 0; i < terrainData.treeInstances.Length; i++)
			{
				TreeInstance treeInstance = terrainData.treeInstances[i];
				TreePrototype treePrototype = terrainData.treePrototypes[treeInstance.prototypeIndex];
				if (treePrototype.prefab.GetComponent<Collider>() == null)
				{
					Bounds b = new Bounds(terrain.transform.position + Vector3.Scale(treeInstance.position, terrainData.size), new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale));
					Matrix4x4 matrix = Matrix4x4.TRS(terrain.transform.position + Vector3.Scale(treeInstance.position, terrainData.size), Quaternion.identity, new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale) * 0.5f);
					ExtraMesh item = new ExtraMesh(this.BoxColliderVerts, this.BoxColliderTris, b, matrix);
					extraMeshes.Add(item);
				}
				else
				{
					Vector3 pos = terrain.transform.position + Vector3.Scale(treeInstance.position, terrainData.size);
					Vector3 s = new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale);
					ExtraMesh item2 = this.RasterizeCollider(treePrototype.prefab.GetComponent<Collider>(), Matrix4x4.TRS(pos, Quaternion.identity, s));
					if (item2.vertices != null)
					{
						item2.RecalculateBounds();
						extraMeshes.Add(item2);
					}
				}
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0002AC10 File Offset: 0x00028E10
		private bool CollectMeshes(out List<ExtraMesh> extraMeshes, Bounds bounds)
		{
			List<ExtraMesh> list = new List<ExtraMesh>();
			if (this.rasterizeMeshes)
			{
				list = this.GetSceneMeshes(bounds);
			}
			this.GetRecastMeshObjs(bounds, list);
			Terrain[] array = UnityEngine.Object.FindObjectsOfType(typeof(Terrain)) as Terrain[];
			if (this.rasterizeTerrain && array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					TerrainData terrainData = array[i].terrainData;
					if (!(terrainData == null))
					{
						Vector3 position = array[i].GetPosition();
						Vector3 center = position + terrainData.size * 0.5f;
						Bounds b = new Bounds(center, terrainData.size);
						if (b.Intersects(bounds))
						{
							float[,] heights = terrainData.GetHeights(0, 0, terrainData.heightmapWidth, terrainData.heightmapHeight);
							this.terrainSampleSize = ((this.terrainSampleSize >= 1) ? this.terrainSampleSize : 1);
							int heightmapWidth = terrainData.heightmapWidth;
							int heightmapHeight = terrainData.heightmapHeight;
							int num = (terrainData.heightmapWidth + this.terrainSampleSize - 1) / this.terrainSampleSize + 1;
							int num2 = (terrainData.heightmapHeight + this.terrainSampleSize - 1) / this.terrainSampleSize + 1;
							Vector3[] array2 = new Vector3[num * num2];
							Vector3 heightmapScale = terrainData.heightmapScale;
							float y = terrainData.size.y;
							int num3 = 0;
							for (int j = 0; j < num2; j++)
							{
								int num4 = 0;
								for (int k = 0; k < num; k++)
								{
									int num5 = Math.Min(num4, heightmapWidth - 1);
									int num6 = Math.Min(num3, heightmapHeight - 1);
									array2[j * num + k] = new Vector3((float)num6 * heightmapScale.z, heights[num5, num6] * y, (float)num5 * heightmapScale.x) + position;
									num4 += this.terrainSampleSize;
								}
								num3 += this.terrainSampleSize;
							}
							int[] array3 = new int[(num - 1) * (num2 - 1) * 2 * 3];
							int num7 = 0;
							for (int l = 0; l < num2 - 1; l++)
							{
								for (int m = 0; m < num - 1; m++)
								{
									array3[num7] = l * num + m;
									array3[num7 + 1] = l * num + m + 1;
									array3[num7 + 2] = (l + 1) * num + m + 1;
									num7 += 3;
									array3[num7] = l * num + m;
									array3[num7 + 1] = (l + 1) * num + m + 1;
									array3[num7 + 2] = (l + 1) * num + m;
									num7 += 3;
								}
							}
							list.Add(new ExtraMesh(array2, array3, b));
							if (this.rasterizeTrees)
							{
								this.CollectTreeMeshes(list, array[i]);
							}
						}
					}
				}
			}
			if (this.rasterizeColliders)
			{
				Collider[] array4 = UnityEngine.Object.FindObjectsOfType(typeof(Collider)) as Collider[];
				foreach (Collider collider in array4)
				{
					if ((1 << collider.gameObject.layer & this.mask) == 1 << collider.gameObject.layer && collider.enabled && !collider.isTrigger && collider.bounds.Intersects(bounds))
					{
						ExtraMesh item = this.RasterizeCollider(collider);
						if (item.vertices != null)
						{
							list.Add(item);
						}
					}
				}
				this.capsuleCache.Clear();
			}
			extraMeshes = list;
			if (list.Count == 0)
			{
				Debug.LogWarning("No MeshFilters where found contained in the layers specified by the 'mask' variable");
				return false;
			}
			return true;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0002AFE8 File Offset: 0x000291E8
		private ExtraMesh RasterizeCollider(Collider col)
		{
			return this.RasterizeCollider(col, col.transform.localToWorldMatrix);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0002AFFC File Offset: 0x000291FC
		private ExtraMesh RasterizeCollider(Collider col, Matrix4x4 localToWorldMatrix)
		{
			if (col is BoxCollider)
			{
				BoxCollider boxCollider = col as BoxCollider;
				Matrix4x4 matrix4x = Matrix4x4.TRS(boxCollider.center, Quaternion.identity, boxCollider.size * 0.5f);
				matrix4x = localToWorldMatrix * matrix4x;
				Bounds bounds = boxCollider.bounds;
				ExtraMesh result = new ExtraMesh(this.BoxColliderVerts, this.BoxColliderTris, bounds, matrix4x);
				return result;
			}
			if (col is SphereCollider || col is CapsuleCollider)
			{
				SphereCollider sphereCollider = col as SphereCollider;
				CapsuleCollider capsuleCollider = col as CapsuleCollider;
				float num = (!(sphereCollider != null)) ? capsuleCollider.radius : sphereCollider.radius;
				float num2 = (!(sphereCollider != null)) ? (capsuleCollider.height * 0.5f / num - 1f) : 0f;
				Matrix4x4 matrix4x2 = Matrix4x4.TRS((!(sphereCollider != null)) ? capsuleCollider.center : sphereCollider.center, Quaternion.identity, Vector3.one * num);
				matrix4x2 = localToWorldMatrix * matrix4x2;
				int num3 = Mathf.Max(4, Mathf.RoundToInt(this.colliderRasterizeDetail * Mathf.Sqrt(matrix4x2.MultiplyVector(Vector3.one).magnitude)));
				if (num3 > 100)
				{
					Debug.LogWarning("Very large detail for some collider meshes. Consider decreasing Collider Rasterize Detail (RecastGraph)");
				}
				int num4 = num3;
				RecastGraph.CapsuleCache capsuleCache = null;
				for (int i = 0; i < this.capsuleCache.Count; i++)
				{
					RecastGraph.CapsuleCache capsuleCache2 = this.capsuleCache[i];
					if (capsuleCache2.rows == num3 && Mathf.Approximately(capsuleCache2.height, num2))
					{
						capsuleCache = capsuleCache2;
					}
				}
				Vector3[] array;
				if (capsuleCache == null)
				{
					array = new Vector3[num3 * num4 + 2];
					List<int> list = new List<int>();
					array[array.Length - 1] = Vector3.up;
					for (int j = 0; j < num3; j++)
					{
						for (int k = 0; k < num4; k++)
						{
							array[k + j * num4] = new Vector3(Mathf.Cos((float)k * 3.1415927f * 2f / (float)num4) * Mathf.Sin((float)j * 3.1415927f / (float)(num3 - 1)), Mathf.Cos((float)j * 3.1415927f / (float)(num3 - 1)) + ((j >= num3 / 2) ? (-num2) : num2), Mathf.Sin((float)k * 3.1415927f * 2f / (float)num4) * Mathf.Sin((float)j * 3.1415927f / (float)(num3 - 1)));
						}
					}
					array[array.Length - 2] = Vector3.down;
					int l = 0;
					int num5 = num4 - 1;
					while (l < num4)
					{
						list.Add(array.Length - 1);
						list.Add(0 * num4 + num5);
						list.Add(0 * num4 + l);
						num5 = l++;
					}
					for (int m = 1; m < num3; m++)
					{
						int n = 0;
						int num6 = num4 - 1;
						while (n < num4)
						{
							list.Add(m * num4 + n);
							list.Add(m * num4 + num6);
							list.Add((m - 1) * num4 + n);
							list.Add((m - 1) * num4 + num6);
							list.Add((m - 1) * num4 + n);
							list.Add(m * num4 + num6);
							num6 = n++;
						}
					}
					int num7 = 0;
					int num8 = num4 - 1;
					while (num7 < num4)
					{
						list.Add(array.Length - 2);
						list.Add((num3 - 1) * num4 + num8);
						list.Add((num3 - 1) * num4 + num7);
						num8 = num7++;
					}
					capsuleCache = new RecastGraph.CapsuleCache();
					capsuleCache.rows = num3;
					capsuleCache.height = num2;
					capsuleCache.verts = array;
					capsuleCache.tris = list.ToArray();
					this.capsuleCache.Add(capsuleCache);
				}
				array = capsuleCache.verts;
				int[] tris = capsuleCache.tris;
				Bounds bounds2 = col.bounds;
				ExtraMesh result2 = new ExtraMesh(array, tris, bounds2, matrix4x2);
				return result2;
			}
			if (col is MeshCollider)
			{
				MeshCollider meshCollider = col as MeshCollider;
				if (meshCollider.sharedMesh != null)
				{
					ExtraMesh result3 = new ExtraMesh(meshCollider.sharedMesh.vertices, meshCollider.sharedMesh.triangles, meshCollider.bounds, localToWorldMatrix);
					return result3;
				}
			}
			return default(ExtraMesh);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0002B4C0 File Offset: 0x000296C0
		public bool Linecast(Vector3 origin, Vector3 end)
		{
			return this.Linecast(origin, end, base.GetNearest(origin, NNConstraint.None).node);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0002B4EC File Offset: 0x000296EC
		public bool Linecast(Vector3 origin, Vector3 end, GraphNode hint, out GraphHitInfo hit)
		{
			return NavMeshGraph.Linecast(this, origin, end, hint, out hit, null);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0002B4FC File Offset: 0x000296FC
		public bool Linecast(Vector3 origin, Vector3 end, GraphNode hint)
		{
			GraphHitInfo graphHitInfo;
			return NavMeshGraph.Linecast(this, origin, end, hint, out graphHitInfo, null);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0002B518 File Offset: 0x00029718
		public bool Linecast(Vector3 tmp_origin, Vector3 tmp_end, GraphNode hint, out GraphHitInfo hit, List<GraphNode> trace)
		{
			return NavMeshGraph.Linecast(this, tmp_origin, tmp_end, hint, out hit, trace);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0002B528 File Offset: 0x00029728
		public override void OnDrawGizmos(bool drawNodes)
		{
			if (!drawNodes)
			{
				return;
			}
			if (this.bbTree != null)
			{
				this.bbTree.OnDrawGizmos();
			}
			Gizmos.DrawWireCube(this.forcedBounds.center, this.forcedBounds.size);
			if (this.nodes == null)
			{
			}
			PathHandler debugData = AstarPath.active.debugPathData;
			GraphNodeDelegateCancelable del = delegate(GraphNode _node)
			{
				TriangleMeshNode triangleMeshNode = _node as TriangleMeshNode;
				if (AstarPath.active.showSearchTree && debugData != null && debugData.GetPathNode(triangleMeshNode).parent != null && debugData.GetPathNode(triangleMeshNode).parent.node != null)
				{
					Gizmos.color = this.NodeColor(triangleMeshNode, debugData);
					Gizmos.DrawLine((Vector3)triangleMeshNode.position, (Vector3)debugData.GetPathNode(triangleMeshNode).parent.node.position);
				}
				else if (this.showNodeConnections)
				{
					Gizmos.color = this.NodeColor(triangleMeshNode, null);
					for (int i = 0; i < triangleMeshNode.connections.Length; i++)
					{
						Gizmos.DrawLine((Vector3)triangleMeshNode.position, Vector3.Lerp((Vector3)triangleMeshNode.connections[i].position, (Vector3)triangleMeshNode.position, 0.4f));
					}
				}
				if (this.showMeshOutline)
				{
					Gizmos.color = this.NodeColor(triangleMeshNode, debugData);
					Gizmos.DrawLine((Vector3)triangleMeshNode.GetVertex(0), (Vector3)triangleMeshNode.GetVertex(1));
					Gizmos.DrawLine((Vector3)triangleMeshNode.GetVertex(1), (Vector3)triangleMeshNode.GetVertex(2));
					Gizmos.DrawLine((Vector3)triangleMeshNode.GetVertex(2), (Vector3)triangleMeshNode.GetVertex(0));
				}
				return true;
			};
			this.GetNodes(del);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0002B5B0 File Offset: 0x000297B0
		public override void SerializeExtraInfo(GraphSerializationContext ctx)
		{
			BinaryWriter writer = ctx.writer;
			if (this.tiles == null)
			{
				writer.Write(-1);
				return;
			}
			writer.Write(this.tileXCount);
			writer.Write(this.tileZCount);
			for (int i = 0; i < this.tileZCount; i++)
			{
				for (int j = 0; j < this.tileXCount; j++)
				{
					RecastGraph.NavmeshTile navmeshTile = this.tiles[j + i * this.tileXCount];
					if (navmeshTile == null)
					{
						throw new Exception("NULL Tile");
					}
					writer.Write(navmeshTile.x);
					writer.Write(navmeshTile.z);
					Debug.Log(string.Concat(new object[]
					{
						navmeshTile.x,
						" ",
						navmeshTile.z,
						" ",
						j,
						" ",
						i
					}));
					if (navmeshTile.x == j && navmeshTile.z == i)
					{
						writer.Write(navmeshTile.w);
						writer.Write(navmeshTile.d);
						writer.Write(navmeshTile.tris.Length);
						Debug.Log("Tris saved " + navmeshTile.tris.Length);
						for (int k = 0; k < navmeshTile.tris.Length; k++)
						{
							writer.Write(navmeshTile.tris[k]);
						}
						writer.Write(navmeshTile.verts.Length);
						for (int l = 0; l < navmeshTile.verts.Length; l++)
						{
							writer.Write(navmeshTile.verts[l].x);
							writer.Write(navmeshTile.verts[l].y);
							writer.Write(navmeshTile.verts[l].z);
						}
						writer.Write(navmeshTile.nodes.Length);
						for (int m = 0; m < navmeshTile.nodes.Length; m++)
						{
							navmeshTile.nodes[m].SerializeNode(ctx);
						}
					}
				}
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0002B7E8 File Offset: 0x000299E8
		public override void DeserializeExtraInfo(GraphSerializationContext ctx)
		{
			BinaryReader reader = ctx.reader;
			this.tileXCount = reader.ReadInt32();
			if (this.tileXCount < 0)
			{
				return;
			}
			this.tileZCount = reader.ReadInt32();
			this.tiles = new RecastGraph.NavmeshTile[this.tileXCount * this.tileZCount];
			TriangleMeshNode.SetNavmeshHolder(ctx.graphIndex, this);
			for (int i = 0; i < this.tileZCount; i++)
			{
				for (int j = 0; j < this.tileXCount; j++)
				{
					int num = j + i * this.tileXCount;
					int num2 = reader.ReadInt32();
					if (num2 < 0)
					{
						throw new Exception("Invalid tile coordinates (x < 0)");
					}
					int num3 = reader.ReadInt32();
					if (num3 < 0)
					{
						throw new Exception("Invalid tile coordinates (z < 0)");
					}
					if (num2 != j || num3 != i)
					{
						this.tiles[num] = this.tiles[num3 * this.tileXCount + num2];
					}
					else
					{
						RecastGraph.NavmeshTile navmeshTile = new RecastGraph.NavmeshTile();
						navmeshTile.x = num2;
						navmeshTile.z = num3;
						navmeshTile.w = reader.ReadInt32();
						navmeshTile.d = reader.ReadInt32();
						navmeshTile.bbTree = new BBTree(navmeshTile);
						this.tiles[num] = navmeshTile;
						int num4 = reader.ReadInt32();
						if (num4 % 3 != 0)
						{
							throw new Exception("Corrupt data. Triangle indices count must be divisable by 3. Got " + num4);
						}
						navmeshTile.tris = new int[num4];
						for (int k = 0; k < navmeshTile.tris.Length; k++)
						{
							navmeshTile.tris[k] = reader.ReadInt32();
						}
						navmeshTile.verts = new Int3[reader.ReadInt32()];
						for (int l = 0; l < navmeshTile.verts.Length; l++)
						{
							navmeshTile.verts[l] = new Int3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
						}
						int num5 = reader.ReadInt32();
						navmeshTile.nodes = new TriangleMeshNode[num5];
						num <<= 12;
						for (int m = 0; m < navmeshTile.nodes.Length; m++)
						{
							TriangleMeshNode triangleMeshNode = new TriangleMeshNode(this.active);
							navmeshTile.nodes[m] = triangleMeshNode;
							triangleMeshNode.GraphIndex = (uint)ctx.graphIndex;
							triangleMeshNode.DeserializeNode(ctx);
							triangleMeshNode.v0 = (navmeshTile.tris[m * 3] | num);
							triangleMeshNode.v1 = (navmeshTile.tris[m * 3 + 1] | num);
							triangleMeshNode.v2 = (navmeshTile.tris[m * 3 + 2] | num);
							triangleMeshNode.UpdatePositionFromVertices();
							navmeshTile.bbTree.Insert(triangleMeshNode);
						}
					}
				}
			}
		}

		// Token: 0x0400036B RID: 875
		public const int VertexIndexMask = 4095;

		// Token: 0x0400036C RID: 876
		public const int TileIndexMask = 524287;

		// Token: 0x0400036D RID: 877
		public const int TileIndexOffset = 12;

		// Token: 0x0400036E RID: 878
		public const int BorderVertexMask = 1;

		// Token: 0x0400036F RID: 879
		public const int BorderVertexOffset = 31;

		// Token: 0x04000370 RID: 880
		public bool dynamic = true;

		// Token: 0x04000371 RID: 881
		public bool importMode;

		// Token: 0x04000372 RID: 882
		public bool exportMode;

		// Token: 0x04000373 RID: 883
		[JsonMember]
		public bool generateFromInputMesh;

		// Token: 0x04000374 RID: 884
		[JsonMember]
		public bool isSingleInputMesh;

		// Token: 0x04000375 RID: 885
		[JsonMember]
		public float heightZoneLinkTolerance = 4f;

		// Token: 0x04000376 RID: 886
		[JsonMember]
		public float characterRadius = 0.5f;

		// Token: 0x04000377 RID: 887
		[JsonMember]
		public float contourMaxError = 2f;

		// Token: 0x04000378 RID: 888
		[JsonMember]
		public float cellSize = 0.5f;

		// Token: 0x04000379 RID: 889
		[JsonMember]
		public float cellHeight = 0.4f;

		// Token: 0x0400037A RID: 890
		[JsonMember]
		public float walkableHeight = 2f;

		// Token: 0x0400037B RID: 891
		[JsonMember]
		public float walkableClimb = 0.5f;

		// Token: 0x0400037C RID: 892
		[JsonMember]
		public float maxSlope = 30f;

		// Token: 0x0400037D RID: 893
		[JsonMember]
		public float maxEdgeLength = 20f;

		// Token: 0x0400037E RID: 894
		[JsonMember]
		public float minRegionSize = 3f;

		// Token: 0x0400037F RID: 895
		[JsonMember]
		public int editorTileSize = 128;

		// Token: 0x04000380 RID: 896
		[JsonMember]
		public int tileSizeX = 128;

		// Token: 0x04000381 RID: 897
		[JsonMember]
		public int tileSizeZ = 128;

		// Token: 0x04000382 RID: 898
		[JsonMember]
		public bool nearestSearchOnlyXZ;

		// Token: 0x04000383 RID: 899
		[JsonMember]
		public bool useTiles = true;

		// Token: 0x04000384 RID: 900
		public bool scanEmptyGraph;

		// Token: 0x04000385 RID: 901
		[JsonMember]
		public RecastGraph.RelevantGraphSurfaceMode relevantGraphSurfaceMode;

		// Token: 0x04000386 RID: 902
		[JsonMember]
		public bool rasterizeColliders;

		// Token: 0x04000387 RID: 903
		[JsonMember]
		public bool rasterizeMeshes = true;

		// Token: 0x04000388 RID: 904
		[JsonMember]
		public bool rasterizeTerrain = true;

		// Token: 0x04000389 RID: 905
		[JsonMember]
		public bool rasterizeTrees = true;

		// Token: 0x0400038A RID: 906
		[JsonMember]
		public float colliderRasterizeDetail = 10f;

		// Token: 0x0400038B RID: 907
		[JsonMember]
		public Vector3 forcedBoundsCenter;

		// Token: 0x0400038C RID: 908
		[JsonMember]
		public Vector3 forcedBoundsSize = new Vector3(100f, 40f, 100f);

		// Token: 0x0400038D RID: 909
		[JsonMember]
		public LayerMask mask = -1;

		// Token: 0x0400038E RID: 910
		[JsonMember]
		public LayerMask excludeMask = 0;

		// Token: 0x0400038F RID: 911
		[JsonMember]
		public List<string> tagMask = new List<string>();

		// Token: 0x04000390 RID: 912
		[JsonMember]
		public bool showMeshOutline = true;

		// Token: 0x04000391 RID: 913
		[JsonMember]
		public bool showNodeConnections;

		// Token: 0x04000392 RID: 914
		[JsonMember]
		public int terrainSampleSize = 3;

		// Token: 0x04000393 RID: 915
		private Voxelize globalVox;

		// Token: 0x04000394 RID: 916
		private bool _useCenterTileOnly;

		// Token: 0x04000395 RID: 917
		private BBTree _bbTree;

		// Token: 0x04000396 RID: 918
		private Int3[] _vertices;

		// Token: 0x04000397 RID: 919
		private Vector3[] _vectorVertices;

		// Token: 0x04000398 RID: 920
		public TriangleMeshNode[] nodes;

		// Token: 0x04000399 RID: 921
		public int tileXCount;

		// Token: 0x0400039A RID: 922
		public int tileZCount;

		// Token: 0x0400039B RID: 923
		private RecastGraph.NavmeshTile[] tiles;

		// Token: 0x0400039C RID: 924
		private bool batchTileUpdate;

		// Token: 0x0400039D RID: 925
		private List<int> batchUpdatedTiles = new List<int>();

		// Token: 0x0400039E RID: 926
		private Dictionary<Int2, int> cachedInt2_int_dict = new Dictionary<Int2, int>();

		// Token: 0x0400039F RID: 927
		private Dictionary<Int3, int> cachedInt3_int_dict = new Dictionary<Int3, int>();

		// Token: 0x040003A0 RID: 928
		private readonly int[] BoxColliderTris = new int[]
		{
			0,
			1,
			2,
			0,
			2,
			3,
			6,
			5,
			4,
			7,
			6,
			4,
			0,
			5,
			1,
			0,
			4,
			5,
			1,
			6,
			2,
			1,
			5,
			6,
			2,
			7,
			3,
			2,
			6,
			7,
			3,
			4,
			0,
			3,
			7,
			4
		};

		// Token: 0x040003A1 RID: 929
		private readonly Vector3[] BoxColliderVerts = new Vector3[]
		{
			new Vector3(-1f, -1f, -1f),
			new Vector3(1f, -1f, -1f),
			new Vector3(1f, -1f, 1f),
			new Vector3(-1f, -1f, 1f),
			new Vector3(-1f, 1f, -1f),
			new Vector3(1f, 1f, -1f),
			new Vector3(1f, 1f, 1f),
			new Vector3(-1f, 1f, 1f)
		};

		// Token: 0x040003A2 RID: 930
		private List<RecastGraph.CapsuleCache> capsuleCache = new List<RecastGraph.CapsuleCache>();

		// Token: 0x02000075 RID: 117
		public enum RelevantGraphSurfaceMode
		{
			// Token: 0x040003A4 RID: 932
			DoNotRequire,
			// Token: 0x040003A5 RID: 933
			OnlyForCompletelyInsideTile,
			// Token: 0x040003A6 RID: 934
			RequireForAll
		}

		// Token: 0x02000076 RID: 118
		public class NavmeshTile : INavmesh, INavmeshHolder
		{
			// Token: 0x060004FA RID: 1274 RVA: 0x0002BAB4 File Offset: 0x00029CB4
			public void GetTileCoordinates(int tileIndex, out int x, out int z)
			{
				x = this.x;
				z = this.z;
			}

			// Token: 0x060004FB RID: 1275 RVA: 0x0002BAC8 File Offset: 0x00029CC8
			public int GetVertexArrayIndex(int index)
			{
				return index & 4095;
			}

			// Token: 0x060004FC RID: 1276 RVA: 0x0002BAD4 File Offset: 0x00029CD4
			public Int3 GetVertex(int index)
			{
				int num = index & 4095;
				return this.verts[num];
			}

			// Token: 0x060004FD RID: 1277 RVA: 0x0002BAFC File Offset: 0x00029CFC
			public void GetNodes(GraphNodeDelegateCancelable del)
			{
				if (this.nodes == null)
				{
					return;
				}
				int num = 0;
				while (num < this.nodes.Length && del(this.nodes[num]))
				{
					num++;
				}
			}

			// Token: 0x040003A7 RID: 935
			public int[] tris;

			// Token: 0x040003A8 RID: 936
			public Int3[] verts;

			// Token: 0x040003A9 RID: 937
			public int x;

			// Token: 0x040003AA RID: 938
			public int z;

			// Token: 0x040003AB RID: 939
			public int w;

			// Token: 0x040003AC RID: 940
			public int d;

			// Token: 0x040003AD RID: 941
			public TriangleMeshNode[] nodes;

			// Token: 0x040003AE RID: 942
			public BBTree bbTree;

			// Token: 0x040003AF RID: 943
			public bool flag;
		}

		// Token: 0x02000077 RID: 119
		public struct SceneMesh
		{
			// Token: 0x040003B0 RID: 944
			public Mesh mesh;

			// Token: 0x040003B1 RID: 945
			public Matrix4x4 matrix;

			// Token: 0x040003B2 RID: 946
			public Bounds bounds;
		}

		// Token: 0x02000078 RID: 120
		private class CapsuleCache
		{
			// Token: 0x040003B3 RID: 947
			public int rows;

			// Token: 0x040003B4 RID: 948
			public float height;

			// Token: 0x040003B5 RID: 949
			public Vector3[] verts;

			// Token: 0x040003B6 RID: 950
			public int[] tris;
		}
	}
}
