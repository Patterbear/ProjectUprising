using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000C3 RID: 195
	public abstract class RVOObstacle : MonoBehaviour
	{
		// Token: 0x06000734 RID: 1844
		protected abstract void CreateObstacles();

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000735 RID: 1845
		protected abstract bool ExecuteInEditor { get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000736 RID: 1846
		protected abstract bool LocalCoordinates { get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000737 RID: 1847
		protected abstract bool StaticObstacle { get; }

		// Token: 0x06000738 RID: 1848
		protected abstract bool AreGizmosDirty();

		// Token: 0x06000739 RID: 1849 RVA: 0x00043854 File Offset: 0x00041A54
		public void OnDrawGizmos()
		{
			this.OnDrawGizmos(false);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x00043860 File Offset: 0x00041A60
		public void OnDrawGizmosSelected()
		{
			this.OnDrawGizmos(true);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0004386C File Offset: 0x00041A6C
		public void OnDrawGizmos(bool selected)
		{
			this.gizmoDrawing = true;
			Gizmos.color = new Color(0.615f, 1f, 0.06f, (!selected) ? 0.7f : 1f);
			if (this.gizmoVerts == null || this.AreGizmosDirty() || this._obstacleMode != this.obstacleMode)
			{
				this._obstacleMode = this.obstacleMode;
				if (this.gizmoVerts == null)
				{
					this.gizmoVerts = new List<Vector3[]>();
				}
				else
				{
					this.gizmoVerts.Clear();
				}
				this.CreateObstacles();
			}
			Matrix4x4 matrix = this.GetMatrix();
			for (int i = 0; i < this.gizmoVerts.Count; i++)
			{
				Vector3[] array = this.gizmoVerts[i];
				int j = 0;
				int num = array.Length - 1;
				while (j < array.Length)
				{
					Gizmos.DrawLine(matrix.MultiplyPoint3x4(array[j]), matrix.MultiplyPoint3x4(array[num]));
					num = j++;
				}
				if (selected && this.obstacleMode != RVOObstacle.ObstacleVertexWinding.Both)
				{
					int k = 0;
					int num2 = array.Length - 1;
					while (k < array.Length)
					{
						Vector3 vector = matrix.MultiplyPoint3x4(array[num2]);
						Vector3 vector2 = matrix.MultiplyPoint3x4(array[k]);
						Vector3 vector3 = (vector + vector2) * 0.5f;
						Vector3 normalized = (vector2 - vector).normalized;
						if (!(normalized == Vector3.zero))
						{
							Vector3 vector4 = Vector3.Cross(Vector3.up, normalized);
							Gizmos.DrawLine(vector3, vector3 + vector4);
							Gizmos.DrawLine(vector3 + vector4, vector3 + vector4 * 0.5f + normalized * 0.5f);
							Gizmos.DrawLine(vector3 + vector4, vector3 + vector4 * 0.5f - normalized * 0.5f);
						}
						num2 = k++;
					}
				}
			}
			this.gizmoDrawing = false;
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00043AB0 File Offset: 0x00041CB0
		protected virtual Matrix4x4 GetMatrix()
		{
			if (this.LocalCoordinates)
			{
				return base.transform.localToWorldMatrix;
			}
			return Matrix4x4.identity;
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00043ADC File Offset: 0x00041CDC
		public void OnDisable()
		{
			if (this.addedObstacles != null)
			{
				if (this.sim == null)
				{
					throw new Exception("This should not happen! Make sure you are not overriding the OnEnable function");
				}
				for (int i = 0; i < this.addedObstacles.Count; i++)
				{
					this.sim.RemoveObstacle(this.addedObstacles[i]);
				}
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00043B40 File Offset: 0x00041D40
		public void OnEnable()
		{
			if (this.addedObstacles != null)
			{
				if (this.sim == null)
				{
					throw new Exception("This should not happen! Make sure you are not overriding the OnDisable function");
				}
				for (int i = 0; i < this.addedObstacles.Count; i++)
				{
					this.sim.AddObstacle(this.addedObstacles[i]);
				}
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00043BA4 File Offset: 0x00041DA4
		public void Start()
		{
			this.addedObstacles = new List<ObstacleVertex>();
			this.sourceObstacles = new List<Vector3[]>();
			this.prevUpdateMatrix = this.GetMatrix();
			this.CreateObstacles();
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00043BDC File Offset: 0x00041DDC
		public void Update()
		{
			Matrix4x4 matrix = this.GetMatrix();
			if (matrix != this.prevUpdateMatrix)
			{
				for (int i = 0; i < this.addedObstacles.Count; i++)
				{
					this.sim.UpdateObstacle(this.addedObstacles[i], this.sourceObstacles[i], matrix);
				}
				this.prevUpdateMatrix = matrix;
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00043C48 File Offset: 0x00041E48
		protected void FindSimulator()
		{
			RVOSimulator rvosimulator = UnityEngine.Object.FindObjectOfType(typeof(RVOSimulator)) as RVOSimulator;
			if (rvosimulator == null)
			{
				throw new InvalidOperationException("No RVOSimulator could be found in the scene. Please add one to any GameObject");
			}
			this.sim = rvosimulator.GetSimulator();
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00043C90 File Offset: 0x00041E90
		protected void AddObstacle(Vector3[] vertices, float height)
		{
			if (vertices == null)
			{
				throw new ArgumentNullException("Vertices Must Not Be Null");
			}
			if (height < 0f)
			{
				throw new ArgumentOutOfRangeException("Height must be non-negative");
			}
			if (vertices.Length < 2)
			{
				throw new ArgumentException("An obstacle must have at least two vertices");
			}
			if (this.gizmoDrawing)
			{
				Vector3[] array = new Vector3[vertices.Length];
				this.WindCorrectly(vertices);
				Array.Copy(vertices, array, vertices.Length);
				this.gizmoVerts.Add(array);
				return;
			}
			if (this.sim == null)
			{
				this.FindSimulator();
			}
			if (vertices.Length == 2)
			{
				this.AddObstacleInternal(vertices, height);
				return;
			}
			if (this.obstacleMode == RVOObstacle.ObstacleVertexWinding.Both)
			{
				int i = 0;
				int num = vertices.Length - 1;
				while (i < vertices.Length)
				{
					this.AddObstacleInternal(new Vector3[]
					{
						vertices[num],
						vertices[i]
					}, height);
					num = i++;
				}
			}
			else
			{
				this.WindCorrectly(vertices);
				this.AddObstacleInternal(vertices, height);
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00043DA8 File Offset: 0x00041FA8
		private void AddObstacleInternal(Vector3[] vertices, float height)
		{
			this.addedObstacles.Add(this.sim.AddObstacle(vertices, height, this.GetMatrix()));
			this.sourceObstacles.Add(vertices);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00043DE0 File Offset: 0x00041FE0
		private void WindCorrectly(Vector3[] vertices)
		{
			if (this.obstacleMode == RVOObstacle.ObstacleVertexWinding.Both)
			{
				return;
			}
			int num = 0;
			float num2 = float.PositiveInfinity;
			for (int i = 0; i < vertices.Length; i++)
			{
				if (vertices[i].x < num2)
				{
					num = i;
					num2 = vertices[i].x;
				}
			}
			if (Polygon.IsClockwise(vertices[(num - 1 + vertices.Length) % vertices.Length], vertices[num], vertices[(num + 1) % vertices.Length]))
			{
				if (this.obstacleMode == RVOObstacle.ObstacleVertexWinding.KeepOut)
				{
					Array.Reverse(vertices);
				}
			}
			else if (this.obstacleMode == RVOObstacle.ObstacleVertexWinding.KeepIn)
			{
				Array.Reverse(vertices);
			}
		}

		// Token: 0x0400059A RID: 1434
		public RVOObstacle.ObstacleVertexWinding obstacleMode;

		// Token: 0x0400059B RID: 1435
		protected Simulator sim;

		// Token: 0x0400059C RID: 1436
		private List<ObstacleVertex> addedObstacles;

		// Token: 0x0400059D RID: 1437
		private List<Vector3[]> sourceObstacles;

		// Token: 0x0400059E RID: 1438
		private bool gizmoDrawing;

		// Token: 0x0400059F RID: 1439
		private List<Vector3[]> gizmoVerts;

		// Token: 0x040005A0 RID: 1440
		private RVOObstacle.ObstacleVertexWinding _obstacleMode;

		// Token: 0x040005A1 RID: 1441
		private Matrix4x4 prevUpdateMatrix;

		// Token: 0x020000C4 RID: 196
		public enum ObstacleVertexWinding
		{
			// Token: 0x040005A3 RID: 1443
			KeepOut,
			// Token: 0x040005A4 RID: 1444
			KeepIn,
			// Token: 0x040005A5 RID: 1445
			Both
		}
	}
}
