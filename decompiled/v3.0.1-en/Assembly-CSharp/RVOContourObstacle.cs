using System;
using System.Collections.Generic;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x020000C0 RID: 192
[AddComponentMenu("Pathfinding/Local Avoidance/Contour Obstacle")]
public class RVOContourObstacle : MonoBehaviour
{
	// Token: 0x06000708 RID: 1800 RVA: 0x00042744 File Offset: 0x00040944
	public void OnLatePostScan(Simulator sim)
	{
		this.RemoveDynamicObstacles(sim);
		this.RemoveStaticObstaclesAndCreateNew(sim);
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x00042754 File Offset: 0x00040954
	public void SetObstaclesActive(Simulator sim, bool isActive)
	{
		this._isActive = isActive;
		if (sim != null)
		{
			if (this._staticObstacles != null)
			{
				for (int i = 0; i < this._staticObstacles.Count; i++)
				{
					sim.SetObstacleActive(this._staticObstacles[i], this._isActive);
				}
			}
			if (this._dynamicObstacles != null)
			{
				for (int j = 0; j < this._dynamicObstacles.Count; j++)
				{
					sim.SetObstacleActive(this._dynamicObstacles[j], this._isActive);
				}
			}
		}
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x000427EC File Offset: 0x000409EC
	public void Move(Simulator sim)
	{
		if (this._staticObstacles != null)
		{
			this.SetObstaclesActive(sim, false);
			this._staticObstacles = null;
		}
		this.RemoveDynamicObstaclesAndCreateNew(sim);
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x00042810 File Offset: 0x00040A10
	public void CreateDynamicEdgesIfNoStaticEdgesExist(Simulator sim)
	{
		if (this._staticObstacles != null && this._staticObstacles.Count > 0)
		{
			return;
		}
		this._staticObstacles = null;
		this.RemoveDynamicObstaclesAndCreateNew(sim);
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x00042840 File Offset: 0x00040A40
	public void RemoveDynamicObstacles(Simulator sim)
	{
		if (this._dynamicObstacles != null)
		{
			if (sim != null)
			{
				for (int i = 0; i < this._dynamicObstacles.Count; i++)
				{
					sim.RemoveDynamicObstacle(this._dynamicObstacles[i]);
				}
			}
			this._dynamicObstacles.Clear();
		}
	}

	// Token: 0x0600070D RID: 1805 RVA: 0x00042898 File Offset: 0x00040A98
	private void RemoveStaticObstaclesAndCreateNew(Simulator sim)
	{
		this.RemoveStaticObstacles(sim);
		this.CreateObstacles(sim, ref this._staticObstacles);
		if (this._staticObstacles != null)
		{
			for (int i = 0; i < this._staticObstacles.Count; i++)
			{
				sim.AddObstacle(this._staticObstacles[i]);
			}
		}
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x000428F4 File Offset: 0x00040AF4
	private void RemoveDynamicObstaclesAndCreateNew(Simulator sim)
	{
		this.RemoveDynamicObstacles(sim);
		this.CreateObstacles(sim, ref this._dynamicObstacles);
		if (this._dynamicObstacles != null)
		{
			for (int i = 0; i < this._dynamicObstacles.Count; i++)
			{
				sim.AddDynamicObstacle(this._dynamicObstacles[i]);
			}
		}
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x00042950 File Offset: 0x00040B50
	private void RemoveStaticObstacles(Simulator sim)
	{
		if (this._staticObstacles != null)
		{
			for (int i = 0; i < this._staticObstacles.Count; i++)
			{
				sim.RemoveObstacle(this._staticObstacles[i]);
			}
			this._staticObstacles.Clear();
		}
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x000429A4 File Offset: 0x00040BA4
	private void CreateObstacles(Simulator sim, ref List<ObstacleVertex> obstacles)
	{
		NavmeshCut component = base.gameObject.GetComponent<NavmeshCut>();
		if (null == component)
		{
			return;
		}
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		Vector3 vector3 = default(Vector3);
		Vector3 vector4 = default(Vector3);
		component.CalculateRectangleContourPoints(ref vector, ref vector2, ref vector3, ref vector4);
		Bounds bounds = component.GetBounds();
		Vector3 origin = Vector3.Lerp(vector, vector3, 0.5f);
		origin.y = bounds.max.y;
		float y = bounds.min.y;
		RaycastHit raycastHit;
		if (Physics.SphereCast(origin, 0.35f, Vector3.down, out raycastHit, bounds.max.y - bounds.min.y, 1 << LayerMask.NameToLayer("Ground")))
		{
			y = raycastHit.point.y;
		}
		vector.y = (vector2.y = (vector3.y = (vector4.y = y)));
		Vector3[] vertices = new Vector3[]
		{
			vector2,
			vector3,
			vector4,
			vector
		};
		this.AddObstacle(vertices, Mathf.Max(0f, bounds.max.y - y), sim, ref obstacles);
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x00042B24 File Offset: 0x00040D24
	private void AddObstacle(Vector3[] vertices, float height, Simulator sim, ref List<ObstacleVertex> obstacles)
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
		if (obstacles == null)
		{
			obstacles = new List<ObstacleVertex>();
		}
		obstacles.Clear();
		if (vertices.Length > 2)
		{
			this.WindCorrectly(vertices);
		}
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 vector = vertices[i];
			Vector3 vector2 = vertices[(i + 1) % vertices.Length];
			Vector3 vector3 = vector2 - vector;
			Vector3 pushAwayDir = new Vector3(vector3.z, 0f, -vector3.x);
			obstacles.Add(sim.CreateObstacle(vector, vector2, pushAwayDir, height, this._isActive));
		}
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x00042C04 File Offset: 0x00040E04
	private void WindCorrectly(Vector3[] vertices)
	{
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
			Array.Reverse(vertices);
		}
	}

	// Token: 0x0400056F RID: 1391
	private bool _isActive;

	// Token: 0x04000570 RID: 1392
	private List<ObstacleVertex> _staticObstacles;

	// Token: 0x04000571 RID: 1393
	private List<ObstacleVertex> _dynamicObstacles;
}
