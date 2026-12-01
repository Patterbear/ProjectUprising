using System;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x020000C2 RID: 194
[AddComponentMenu("Pathfinding/Local Avoidance/RVO Navmesh")]
public class RVONavmesh : GraphModifier
{
	// Token: 0x0600072F RID: 1839 RVA: 0x00043728 File Offset: 0x00041928
	public override void OnPostCacheLoad()
	{
		this.OnLatePostScan();
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x00043730 File Offset: 0x00041930
	public override void OnLatePostScan()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		this.RemoveObstacles();
		NavGraph[] graphs = AstarPath.active.graphs;
		RVOSimulator rvosimulator = UnityEngine.Object.FindObjectOfType(typeof(RVOSimulator)) as RVOSimulator;
		if (rvosimulator == null)
		{
			throw new NullReferenceException("No RVOSimulator could be found in the scene. Please add one to any GameObject");
		}
		Simulator simulator = rvosimulator.GetSimulator();
		for (int i = 0; i < graphs.Length; i++)
		{
			this.AddGraphObstacles(simulator, graphs[i]);
		}
		simulator.UpdateObstacles();
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x000437B0 File Offset: 0x000419B0
	public void RemoveObstacles()
	{
		if (this.lastSim == null)
		{
			return;
		}
		throw new Exception("This section of A Star Pathfinding code should never be executed");
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x000437C8 File Offset: 0x000419C8
	public void AddGraphObstacles(Simulator sim, NavGraph graph)
	{
		if (this.lastSim != null && this.lastSim != sim)
		{
			throw new Exception("This section of A Star Pathfinding code should never be executed");
		}
		this.lastSim = sim;
		INavmesh navmesh = graph as INavmesh;
		if (navmesh == null)
		{
			return;
		}
		int[] uses = new int[20];
		navmesh.GetNodes(delegate(GraphNode _node)
		{
			TriangleMeshNode triangleMeshNode = _node as TriangleMeshNode;
			uses[0] = (uses[1] = (uses[2] = 0));
			if (triangleMeshNode != null)
			{
				for (int i = 0; i < triangleMeshNode.connections.Length; i++)
				{
					TriangleMeshNode triangleMeshNode2 = triangleMeshNode.connections[i] as TriangleMeshNode;
					if (triangleMeshNode2 != null)
					{
						int num = triangleMeshNode.SharedEdge(triangleMeshNode2);
						if (num != -1)
						{
							uses[num] = 1;
						}
					}
				}
				for (int j = 0; j < 3; j++)
				{
					if (uses[j] == 0)
					{
						Vector3 a = (Vector3)triangleMeshNode.GetVertex(j);
						Vector3 b = (Vector3)triangleMeshNode.GetVertex((j + 1) % triangleMeshNode.GetVertexCount());
						Vector3 vector = (Vector3)triangleMeshNode.GetVertex((j + 2) % triangleMeshNode.GetVertexCount());
						float val = Math.Abs(a.y - b.y);
						val = Math.Max(val, 5f);
						Vector3 pushAwayDir = new Vector3(vector.x, 0f, vector.z) - AstarMath.NearestPoint(new Vector3(a.x, 0f, a.z), new Vector3(b.x, 0f, b.z), new Vector3(vector.x, 0f, vector.z));
						sim.AddObstacle(a, b, pushAwayDir, this.wallHeight, true);
					}
				}
			}
			return true;
		});
	}

	// Token: 0x04000598 RID: 1432
	public float wallHeight = 5f;

	// Token: 0x04000599 RID: 1433
	private Simulator lastSim;
}
