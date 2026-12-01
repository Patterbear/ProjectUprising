using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x02000038 RID: 56
	public class KDTree
	{
		// Token: 0x060002EE RID: 750 RVA: 0x00015B34 File Offset: 0x00013D34
		public KDTree(Simulator simulator)
		{
			this.simulator = simulator;
			this.agentTree = new KDTree.AgentTreeNode[0];
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00015B5C File Offset: 0x00013D5C
		public void RebuildAgents()
		{
			this.rebuildAgents = true;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00015B68 File Offset: 0x00013D68
		public void BuildAgentTree()
		{
			List<Agent> list = this.simulator.GetAgents();
			if (this.agents == null || this.agents.Count != list.Count || this.rebuildAgents)
			{
				this.rebuildAgents = false;
				if (this.agents == null)
				{
					this.agents = new List<Agent>(list.Count);
				}
				else
				{
					this.agents.Clear();
				}
				this.agents.AddRange(this.simulator.GetAgents());
			}
			if (this.agentTree.Length != this.agents.Count * 2)
			{
				this.agentTree = new KDTree.AgentTreeNode[this.agents.Count * 2];
				for (int i = 0; i < this.agentTree.Length; i++)
				{
					this.agentTree[i] = default(KDTree.AgentTreeNode);
				}
			}
			if (this.agents.Count != 0)
			{
				this.BuildAgentTreeRecursive(0, this.agents.Count, 0);
			}
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00015C80 File Offset: 0x00013E80
		private void BuildAgentTreeRecursive(int start, int end, int node)
		{
			KDTree.AgentTreeNode agentTreeNode = this.agentTree[node];
			agentTreeNode.start = start;
			agentTreeNode.end = end;
			agentTreeNode.xmin = (agentTreeNode.xmax = this.agents[start].position.x);
			agentTreeNode.ymin = (agentTreeNode.ymax = this.agents[start].position.z);
			for (int i = start + 1; i < end; i++)
			{
				agentTreeNode.xmin = Math.Min(agentTreeNode.xmin, this.agents[i].position.x);
				agentTreeNode.xmax = Math.Max(agentTreeNode.xmax, this.agents[i].position.x);
				agentTreeNode.ymin = Math.Min(agentTreeNode.ymin, this.agents[i].position.z);
				agentTreeNode.ymax = Math.Max(agentTreeNode.ymax, this.agents[i].position.z);
			}
			if (end - start > 10)
			{
				bool flag = agentTreeNode.xmax - agentTreeNode.xmin > agentTreeNode.ymax - agentTreeNode.ymin;
				float num = (!flag) ? (0.5f * (agentTreeNode.ymax + agentTreeNode.ymin)) : (0.5f * (agentTreeNode.xmax + agentTreeNode.xmin));
				int j = start;
				int num2 = end;
				while (j < num2)
				{
					while (j < num2 && ((!flag) ? this.agents[j].position.z : this.agents[j].position.x) < num)
					{
						j++;
					}
					while (num2 > j && ((!flag) ? this.agents[num2 - 1].position.z : this.agents[num2 - 1].position.x) >= num)
					{
						num2--;
					}
					if (j < num2)
					{
						Agent value = this.agents[j];
						this.agents[j] = this.agents[num2 - 1];
						this.agents[num2 - 1] = value;
						j++;
						num2--;
					}
				}
				int num3 = j - start;
				if (num3 == 0)
				{
					num3++;
					j++;
					num2++;
				}
				agentTreeNode.left = node + 1;
				agentTreeNode.right = node + 1 + (2 * num3 - 1);
				this.agentTree[node] = agentTreeNode;
				this.BuildAgentTreeRecursive(start, j, this.agentTree[node].left);
				this.BuildAgentTreeRecursive(j, end, this.agentTree[node].right);
			}
			else
			{
				this.agentTree[node] = agentTreeNode;
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00015FC0 File Offset: 0x000141C0
		public void BuildObstacleTree()
		{
			List<ObstacleVertex> list = ListPool<ObstacleVertex>.Claim();
			List<ObstacleVertex> obstacles = this.simulator.GetObstacles();
			for (int i = 0; i < obstacles.Count; i++)
			{
				ObstacleVertex obstacleVertex = obstacles[i];
				do
				{
					list.Add(obstacleVertex);
					obstacleVertex = obstacleVertex.next;
				}
				while (obstacleVertex != obstacles[i]);
			}
			KDTree.RecycleOTN(this.obstacleRoot);
			this.obstacleRoot = this.BuildObstacleTreeRecursive(list);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00016034 File Offset: 0x00014234
		private int countDepth(KDTree.ObstacleTreeNode node)
		{
			if (node == null)
			{
				return 0;
			}
			return 1 + this.countDepth(node.left) + this.countDepth(node.right);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0001605C File Offset: 0x0001425C
		private KDTree.ObstacleTreeNode BuildObstacleTreeRecursive(List<ObstacleVertex> obstacles)
		{
			if (obstacles.Count == 0)
			{
				ListPool<ObstacleVertex>.Release(obstacles);
				return null;
			}
			KDTree.ObstacleTreeNode otn = KDTree.GetOTN();
			int num = 0;
			int num2 = obstacles.Count;
			int num3 = obstacles.Count;
			int num4 = Mathf.Max(1, obstacles.Count / ((int)(Math.Log((double)obstacles.Count, 2.0) + 1.0) * 4));
			for (int i = 0; i < obstacles.Count; i += num4)
			{
				int num5 = 0;
				int num6 = 0;
				ObstacleVertex obstacleVertex = obstacles[i];
				ObstacleVertex next = obstacleVertex.next;
				for (int j = 0; j < obstacles.Count; j++)
				{
					if (i != j)
					{
						ObstacleVertex obstacleVertex2 = obstacles[j];
						ObstacleVertex next2 = obstacleVertex2.next;
						float num7 = Polygon.TriangleArea(obstacleVertex.position, next.position, obstacleVertex2.position);
						float num8 = Polygon.TriangleArea(obstacleVertex.position, next.position, next2.position);
						if (num7 >= -1E-45f && num8 >= -1E-45f)
						{
							num5++;
						}
						else if (num7 <= 1E-45f && num8 <= 1E-45f)
						{
							num6++;
						}
						else
						{
							num5++;
							num6++;
						}
						int num9 = Math.Max(num5, num6);
						int num10 = Math.Min(num5, num6);
						int num11 = Math.Max(num2, num3);
						int num12 = Math.Min(num2, num3);
						if (num9 >= num11 && (num11 < num9 || num10 >= num12))
						{
							break;
						}
					}
				}
				int num13 = Math.Max(num5, num6);
				int num14 = Math.Min(num5, num6);
				int num15 = Math.Max(num2, num3);
				int num16 = Math.Min(num2, num3);
				if (num13 < num15 || (num15 >= num13 && num14 < num16))
				{
					num2 = num5;
					num3 = num6;
					num = i;
				}
			}
			List<ObstacleVertex> list = ListPool<ObstacleVertex>.Claim(num2);
			List<ObstacleVertex> list2 = ListPool<ObstacleVertex>.Claim(num3);
			int index = num;
			ObstacleVertex obstacleVertex3 = obstacles[index];
			ObstacleVertex next3 = obstacleVertex3.next;
			for (int k = 0; k < obstacles.Count; k++)
			{
				if (num != k)
				{
					ObstacleVertex obstacleVertex4 = obstacles[k];
					ObstacleVertex next4 = obstacleVertex4.next;
					float num17 = Polygon.TriangleArea(obstacleVertex3.position, next3.position, obstacleVertex4.position);
					float num18 = Polygon.TriangleArea(obstacleVertex3.position, next3.position, next4.position);
					if (num17 >= -1E-45f && num18 >= -1E-45f)
					{
						list.Add(obstacleVertex4);
					}
					else if (num17 <= 1E-45f && num18 <= 1E-45f)
					{
						list2.Add(obstacleVertex4);
					}
					else
					{
						float d = Polygon.IntersectionFactor(obstacleVertex4.position, next4.position, obstacleVertex3.position, next3.position);
						Vector3 position = obstacleVertex4.position + (next4.position - obstacleVertex4.position) * d;
						ObstacleVertex obstacleVertex5 = new ObstacleVertex();
						obstacleVertex5.position = position;
						obstacleVertex4.next = obstacleVertex5;
						obstacleVertex5.prev = obstacleVertex4;
						obstacleVertex5.next = next4;
						next4.prev = obstacleVertex5;
						obstacleVertex5.dir = obstacleVertex4.dir;
						obstacleVertex5.height = obstacleVertex4.height;
						obstacleVertex5.pushAwayDir = obstacleVertex4.pushAwayDir;
						obstacleVertex5.isActive = obstacleVertex4.isActive;
						obstacleVertex5.split = true;
						obstacleVertex5.convex = true;
						if (num17 > 0f)
						{
							list.Add(obstacleVertex4);
							list2.Add(obstacleVertex5);
						}
						else
						{
							list2.Add(obstacleVertex4);
							list.Add(obstacleVertex5);
						}
					}
				}
			}
			ListPool<ObstacleVertex>.Release(obstacles);
			otn.obstacle = obstacleVertex3;
			otn.left = this.BuildObstacleTreeRecursive(list);
			otn.right = this.BuildObstacleTreeRecursive(list2);
			return otn;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00016460 File Offset: 0x00014660
		public void GetAgentNeighbours(Agent agent, float rangeSq)
		{
			this.QueryAgentTreeRecursive(agent, ref rangeSq, 0);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001646C File Offset: 0x0001466C
		public void GetObstacleNeighbours(Agent agent, float rangeSq)
		{
			this.QueryObstacleTreeRecursive(agent, rangeSq, this.obstacleRoot);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001647C File Offset: 0x0001467C
		public void GetObstacles(List<ObstacleVertex> obstacles, Vector3 pos, float rangeSq)
		{
			this.QueryObstacleTreeRecursive(obstacles, pos, rangeSq, this.obstacleRoot);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00016490 File Offset: 0x00014690
		private float Sqr(float v)
		{
			return v * v;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00016498 File Offset: 0x00014698
		private void QueryAgentTreeRecursive(Agent agent, ref float rangeSq, int node)
		{
			if (this.agentTree[node].end - this.agentTree[node].start <= 10)
			{
				for (int i = this.agentTree[node].start; i < this.agentTree[node].end; i++)
				{
					rangeSq = agent.InsertAgentNeighbour(this.agents[i], rangeSq);
				}
			}
			else
			{
				float num = this.Sqr(Math.Max(0f, this.agentTree[this.agentTree[node].left].xmin - agent.position.x)) + this.Sqr(Math.Max(0f, agent.position.x - this.agentTree[this.agentTree[node].left].xmax)) + this.Sqr(Math.Max(0f, this.agentTree[this.agentTree[node].left].ymin - agent.position.z)) + this.Sqr(Math.Max(0f, agent.position.z - this.agentTree[this.agentTree[node].left].ymax));
				float num2 = this.Sqr(Math.Max(0f, this.agentTree[this.agentTree[node].right].xmin - agent.position.x)) + this.Sqr(Math.Max(0f, agent.position.x - this.agentTree[this.agentTree[node].right].xmax)) + this.Sqr(Math.Max(0f, this.agentTree[this.agentTree[node].right].ymin - agent.position.z)) + this.Sqr(Math.Max(0f, agent.position.z - this.agentTree[this.agentTree[node].right].ymax));
				if (num < num2)
				{
					if (num < rangeSq)
					{
						this.QueryAgentTreeRecursive(agent, ref rangeSq, this.agentTree[node].left);
						if (num2 < rangeSq)
						{
							this.QueryAgentTreeRecursive(agent, ref rangeSq, this.agentTree[node].right);
						}
					}
				}
				else if (num2 < rangeSq)
				{
					this.QueryAgentTreeRecursive(agent, ref rangeSq, this.agentTree[node].right);
					if (num < rangeSq)
					{
						this.QueryAgentTreeRecursive(agent, ref rangeSq, this.agentTree[node].left);
					}
				}
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0001679C File Offset: 0x0001499C
		private void QueryObstacleTreeRecursive(Agent agent, float rangeSq, KDTree.ObstacleTreeNode node)
		{
			if (node == null)
			{
				return;
			}
			ObstacleVertex obstacle = node.obstacle;
			ObstacleVertex next = obstacle.next;
			float num = Polygon.TriangleArea(obstacle.position, next.position, agent.position);
			this.QueryObstacleTreeRecursive(agent, rangeSq, (num < 0f) ? node.right : node.left);
			Vector3 vector = obstacle.position - next.position;
			vector.y = 0f;
			float num2 = this.Sqr(num) / vector.sqrMagnitude;
			if (num2 < rangeSq)
			{
				if (num < 0f && obstacle.isActive)
				{
					agent.InsertObstacleNeighbour(node.obstacle, rangeSq);
				}
				this.QueryObstacleTreeRecursive(agent, rangeSq, (num < 0f) ? node.left : node.right);
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00016878 File Offset: 0x00014A78
		private void QueryObstacleTreeRecursive(List<ObstacleVertex> obstacles, Vector3 position, float rangeSq, KDTree.ObstacleTreeNode node)
		{
			if (node == null)
			{
				return;
			}
			ObstacleVertex obstacle = node.obstacle;
			ObstacleVertex next = obstacle.next;
			float num = Polygon.TriangleArea(obstacle.position, next.position, position);
			this.QueryObstacleTreeRecursive(obstacles, position, rangeSq, (num < 0f) ? node.right : node.left);
			Vector3 vector = obstacle.position - next.position;
			vector.y = 0f;
			float num2 = this.Sqr(num) / vector.sqrMagnitude;
			if (num2 < rangeSq)
			{
				if (num < 0f && obstacle.isActive)
				{
					float num3 = AstarMath.DistancePointSegmentStrict(node.obstacle.position, node.obstacle.next.position, position);
					if (num3 < rangeSq)
					{
						obstacles.Add(node.obstacle);
					}
				}
				this.QueryObstacleTreeRecursive(obstacles, position, rangeSq, (num < 0f) ? node.left : node.right);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00016984 File Offset: 0x00014B84
		private static KDTree.ObstacleTreeNode GetOTN()
		{
			if (KDTree.OTNPool.Count > 0)
			{
				return KDTree.OTNPool.Pop();
			}
			return new KDTree.ObstacleTreeNode();
		}

		// Token: 0x060002FE RID: 766 RVA: 0x000169B4 File Offset: 0x00014BB4
		private static void RecycleOTN(KDTree.ObstacleTreeNode node)
		{
			if (node == null)
			{
				return;
			}
			KDTree.OTNPool.Push(node);
			node.obstacle = null;
			KDTree.RecycleOTN(node.left);
			KDTree.RecycleOTN(node.right);
		}

		// Token: 0x04000209 RID: 521
		private const int MAX_LEAF_SIZE = 10;

		// Token: 0x0400020A RID: 522
		private KDTree.ObstacleTreeNode obstacleRoot;

		// Token: 0x0400020B RID: 523
		private KDTree.AgentTreeNode[] agentTree;

		// Token: 0x0400020C RID: 524
		private List<Agent> agents;

		// Token: 0x0400020D RID: 525
		private Simulator simulator;

		// Token: 0x0400020E RID: 526
		private bool rebuildAgents;

		// Token: 0x0400020F RID: 527
		private static Stack<KDTree.ObstacleTreeNode> OTNPool = new Stack<KDTree.ObstacleTreeNode>();

		// Token: 0x02000039 RID: 57
		private struct AgentTreeNode
		{
			// Token: 0x04000210 RID: 528
			public int start;

			// Token: 0x04000211 RID: 529
			public int end;

			// Token: 0x04000212 RID: 530
			public int left;

			// Token: 0x04000213 RID: 531
			public int right;

			// Token: 0x04000214 RID: 532
			public float xmax;

			// Token: 0x04000215 RID: 533
			public float ymax;

			// Token: 0x04000216 RID: 534
			public float xmin;

			// Token: 0x04000217 RID: 535
			public float ymin;
		}

		// Token: 0x0200003A RID: 58
		private class ObstacleTreeNode
		{
			// Token: 0x04000218 RID: 536
			public KDTree.ObstacleTreeNode left;

			// Token: 0x04000219 RID: 537
			public KDTree.ObstacleTreeNode right;

			// Token: 0x0400021A RID: 538
			public ObstacleVertex obstacle;
		}
	}
}
