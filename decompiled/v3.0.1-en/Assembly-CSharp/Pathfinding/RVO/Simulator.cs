using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x02000036 RID: 54
	public class Simulator
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x00014770 File Offset: 0x00012970
		public Simulator(int workers, bool doubleBuffering)
		{
			this.workers = new Simulator.Worker[workers];
			this.doubleBuffering = doubleBuffering;
			for (int i = 0; i < workers; i++)
			{
				this.workers[i] = new Simulator.Worker(this);
			}
			this.kdTree = new KDTree(this);
			this.agents = new List<Agent>();
			this.obstacles = new List<ObstacleVertex>();
			this._dynamicObstacles = new List<ObstacleVertex>();
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00014814 File Offset: 0x00012A14
		public KDTree KDTree
		{
			get
			{
				return this.kdTree;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x0001481C File Offset: 0x00012A1C
		public float FrameDeltaTime
		{
			get
			{
				return this.frameDeltaTime;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00014824 File Offset: 0x00012A24
		public float DeltaTime
		{
			get
			{
				return this.deltaTime;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0001482C File Offset: 0x00012A2C
		public float PrevDeltaTime
		{
			get
			{
				return this.prevDeltaTime;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00014834 File Offset: 0x00012A34
		public bool Multithreading
		{
			get
			{
				return this.workers != null && this.workers.Length > 0;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00014850 File Offset: 0x00012A50
		// (set) Token: 0x060002CC RID: 716 RVA: 0x00014858 File Offset: 0x00012A58
		public float DesiredDeltaTime
		{
			get
			{
				return this.desiredDeltaTime;
			}
			set
			{
				this.desiredDeltaTime = Math.Max(value, 0f);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002CD RID: 717 RVA: 0x0001486C File Offset: 0x00012A6C
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00014874 File Offset: 0x00012A74
		public bool UseUnityTimeDelta
		{
			get
			{
				return this._useUnityTimeDelta;
			}
			set
			{
				this._useUnityTimeDelta = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00014880 File Offset: 0x00012A80
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00014888 File Offset: 0x00012A88
		public bool Interpolation
		{
			get
			{
				return this.interpolation;
			}
			set
			{
				this.interpolation = value;
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00014894 File Offset: 0x00012A94
		public List<Agent> GetAgents()
		{
			return this.agents;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0001489C File Offset: 0x00012A9C
		public List<ObstacleVertex> GetObstacles()
		{
			return this.obstacles;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000148A4 File Offset: 0x00012AA4
		public void GetStaticAndDynamicObstacles(List<ObstacleVertex> obstacles, Vector3 position, float rangeSq)
		{
			this.KDTree.GetObstacles(obstacles, position, rangeSq);
			for (int i = 0; i < this._dynamicObstacles.Count; i++)
			{
				if (this._dynamicObstacles[i].isActive)
				{
					ObstacleVertex obstacleVertex = this._dynamicObstacles[i];
					float num = Polygon.TriangleArea(obstacleVertex.position, obstacleVertex.next.position, position);
					Vector3 vector = obstacleVertex.position - obstacleVertex.next.position;
					vector.y = 0f;
					float num2 = num * num / vector.sqrMagnitude;
					if (num2 < rangeSq)
					{
						float num3 = AstarMath.DistancePointSegmentStrict(obstacleVertex.position, obstacleVertex.next.position, position);
						if (num3 < rangeSq)
						{
							obstacles.Add(this._dynamicObstacles[i]);
						}
					}
				}
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00014984 File Offset: 0x00012B84
		public void GetStaticAndDynamicObstacleNeighbours(Agent agent, float rangeSq)
		{
			this.KDTree.GetObstacleNeighbours(agent, rangeSq);
			for (int i = 0; i < this._dynamicObstacles.Count; i++)
			{
				if (this._dynamicObstacles[i].isActive)
				{
					ObstacleVertex obstacleVertex = this._dynamicObstacles[i];
					float num = Polygon.TriangleArea(obstacleVertex.position, obstacleVertex.next.position, agent.position);
					Vector3 vector = obstacleVertex.position - obstacleVertex.next.position;
					vector.y = 0f;
					float num2 = num * num / vector.sqrMagnitude;
					if (num2 < rangeSq)
					{
						agent.InsertObstacleNeighbour(this._dynamicObstacles[i], rangeSq);
					}
				}
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00014A48 File Offset: 0x00012C48
		public void ClearAgents()
		{
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			for (int j = 0; j < this.agents.Count; j++)
			{
				this.agents[j].simulator = null;
			}
			this.agents.Clear();
			this.kdTree.RebuildAgents();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00014AD8 File Offset: 0x00012CD8
		public void OnDestroy()
		{
			if (this.workers != null)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].Terminate();
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00014B18 File Offset: 0x00012D18
		~Simulator()
		{
			this.OnDestroy();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00014B54 File Offset: 0x00012D54
		public IAgent AddAgent(IAgent agent)
		{
			if (agent == null)
			{
				throw new ArgumentNullException("Agent must not be null");
			}
			Agent agent2 = agent as Agent;
			if (agent2 == null)
			{
				throw new ArgumentException("The agent must be of type Agent. Agent was of type " + agent.GetType());
			}
			if (agent2.simulator != null && agent2.simulator == this)
			{
				throw new ArgumentException("The agent is already in the simulation");
			}
			if (agent2.simulator != null)
			{
				throw new ArgumentException("The agent is already added to another simulation");
			}
			agent2.simulator = this;
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			this.agents.Add(agent2);
			this.kdTree.RebuildAgents();
			return agent;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00014C28 File Offset: 0x00012E28
		public IAgent AddAgent(Vector3 position)
		{
			Agent agent = new Agent(position);
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			this.agents.Add(agent);
			this.kdTree.RebuildAgents();
			agent.simulator = this;
			return agent;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00014C98 File Offset: 0x00012E98
		public void RemoveAgent(IAgent agent)
		{
			if (agent == null)
			{
				throw new ArgumentNullException("Agent must not be null");
			}
			Agent agent2 = agent as Agent;
			if (agent2 == null)
			{
				throw new ArgumentException("The agent must be of type Agent. Agent was of type " + agent.GetType());
			}
			if (agent2.simulator != this)
			{
				throw new ArgumentException("The agent is not added to this simulation");
			}
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			agent2.simulator = null;
			if (!this.agents.Remove(agent2))
			{
				throw new ArgumentException("Critical Bug! This should not happen. Please report this.");
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00014D50 File Offset: 0x00012F50
		public ObstacleVertex AddObstacle(ObstacleVertex v)
		{
			if (v == null)
			{
				throw new ArgumentNullException("Obstacle must not be null");
			}
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			this.obstacles.Add(v);
			this.UpdateObstacles();
			return v;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00014DC0 File Offset: 0x00012FC0
		public void AddDynamicObstacle(ObstacleVertex obstacle)
		{
			this._dynamicObstacles.Add(obstacle);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00014DD0 File Offset: 0x00012FD0
		public void RemoveDynamicObstacle(ObstacleVertex obstacle)
		{
			this._dynamicObstacles.Remove(obstacle);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00014DE0 File Offset: 0x00012FE0
		public ObstacleVertex AddObstacle(Vector3[] vertices, float height)
		{
			return this.AddObstacle(vertices, height, Matrix4x4.identity);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00014DF0 File Offset: 0x00012FF0
		public ObstacleVertex AddObstacle(Vector3[] vertices, float height, Matrix4x4 matrix)
		{
			if (vertices == null)
			{
				throw new ArgumentNullException("Vertices must not be null");
			}
			if (vertices.Length < 2)
			{
				throw new ArgumentException("Less than 2 vertices in an obstacle");
			}
			ObstacleVertex obstacleVertex = null;
			ObstacleVertex obstacleVertex2 = null;
			bool flag = matrix == Matrix4x4.identity;
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			for (int j = 0; j < vertices.Length; j++)
			{
				ObstacleVertex obstacleVertex3 = new ObstacleVertex();
				if (obstacleVertex == null)
				{
					obstacleVertex = obstacleVertex3;
				}
				else
				{
					obstacleVertex2.next = obstacleVertex3;
				}
				obstacleVertex3.prev = obstacleVertex2;
				obstacleVertex3.position = ((!flag) ? matrix.MultiplyPoint3x4(vertices[j]) : vertices[j]);
				obstacleVertex3.height = height;
				obstacleVertex2 = obstacleVertex3;
			}
			obstacleVertex2.next = obstacleVertex;
			obstacleVertex.prev = obstacleVertex2;
			ObstacleVertex obstacleVertex4 = obstacleVertex;
			do
			{
				Vector3 vector = obstacleVertex4.next.position - obstacleVertex4.position;
				ObstacleVertex obstacleVertex5 = obstacleVertex4;
				Vector2 vector2 = new Vector2(vector.x, vector.z);
				obstacleVertex5.dir = vector2.normalized;
				if (vertices.Length == 2)
				{
					obstacleVertex4.convex = true;
				}
				else
				{
					obstacleVertex4.convex = Polygon.IsClockwiseMargin(obstacleVertex4.next.position, obstacleVertex4.position, obstacleVertex4.prev.position);
				}
				obstacleVertex4 = obstacleVertex4.next;
			}
			while (obstacleVertex4 != obstacleVertex);
			this.obstacles.Add(obstacleVertex);
			this.UpdateObstacles();
			return obstacleVertex;
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00014F9C File Offset: 0x0001319C
		public ObstacleVertex AddObstacle(Vector3 a, Vector3 b, Vector3 pushAwayDir, float height, bool isActive)
		{
			ObstacleVertex obstacleVertex = this.CreateObstacle(a, b, pushAwayDir, height, isActive);
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			this.obstacles.Add(obstacleVertex);
			this.UpdateObstacles();
			return obstacleVertex;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00015008 File Offset: 0x00013208
		public ObstacleVertex CreateObstacle(Vector3 a, Vector3 b, Vector3 pushAwayDir, float height, bool isActive)
		{
			ObstacleVertex obstacleVertex = new ObstacleVertex();
			ObstacleVertex obstacleVertex2 = new ObstacleVertex();
			obstacleVertex.pushAwayDir = pushAwayDir;
			obstacleVertex2.pushAwayDir = pushAwayDir;
			ObstacleVertex obstacleVertex3 = obstacleVertex;
			obstacleVertex2.isActive = isActive;
			obstacleVertex3.isActive = isActive;
			obstacleVertex.prev = obstacleVertex2;
			obstacleVertex2.prev = obstacleVertex;
			obstacleVertex.next = obstacleVertex2;
			obstacleVertex2.next = obstacleVertex;
			obstacleVertex.position = a;
			obstacleVertex2.position = b;
			obstacleVertex.height = height;
			obstacleVertex2.height = height;
			obstacleVertex.convex = true;
			obstacleVertex2.convex = true;
			ObstacleVertex obstacleVertex4 = obstacleVertex;
			Vector2 vector = new Vector2(b.x - a.x, b.z - a.z);
			obstacleVertex4.dir = vector.normalized;
			obstacleVertex2.dir = -obstacleVertex.dir;
			return obstacleVertex;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000150CC File Offset: 0x000132CC
		public void SetObstacleActive(ObstacleVertex obstacle, bool isActive)
		{
			ObstacleVertex obstacleVertex = obstacle;
			do
			{
				obstacleVertex.isActive = isActive;
				obstacleVertex = obstacleVertex.next;
			}
			while (obstacleVertex != obstacle);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x000150F0 File Offset: 0x000132F0
		public void UpdateObstacle(ObstacleVertex obstacle, Vector3[] vertices, Matrix4x4 matrix)
		{
			if (vertices == null)
			{
				throw new ArgumentNullException("Vertices must not be null");
			}
			if (obstacle == null)
			{
				throw new ArgumentNullException("Obstacle must not be null");
			}
			if (vertices.Length < 2)
			{
				throw new ArgumentException("Less than 2 vertices in an obstacle");
			}
			if (obstacle.split)
			{
				throw new ArgumentException("Obstacle is not a start vertex. You should only pass those ObstacleVertices got from AddObstacle method calls");
			}
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			int num = 0;
			ObstacleVertex obstacleVertex = obstacle;
			for (;;)
			{
				while (obstacleVertex.next.split)
				{
					obstacleVertex.next = obstacleVertex.next.next;
					obstacleVertex.next.prev = obstacleVertex;
				}
				if (num >= vertices.Length)
				{
					break;
				}
				obstacleVertex.position = matrix.MultiplyPoint3x4(vertices[num]);
				num++;
				obstacleVertex = obstacleVertex.next;
				if (obstacleVertex == obstacle)
				{
					goto Block_9;
				}
			}
			Debug.DrawLine(obstacleVertex.prev.position, obstacleVertex.position, Color.red);
			throw new ArgumentException("Obstacle has more vertices than supplied for updating (" + vertices.Length + " supplied)");
			Block_9:
			obstacleVertex = obstacle;
			do
			{
				Vector3 vector = obstacleVertex.next.position - obstacleVertex.position;
				ObstacleVertex obstacleVertex2 = obstacleVertex;
				Vector2 vector2 = new Vector2(vector.x, vector.z);
				obstacleVertex2.dir = vector2.normalized;
				if (vertices.Length == 2)
				{
					obstacleVertex.convex = true;
				}
				else
				{
					obstacleVertex.convex = Polygon.IsClockwiseMargin(obstacleVertex.next.position, obstacleVertex.position, obstacleVertex.prev.position);
				}
				obstacleVertex = obstacleVertex.next;
			}
			while (obstacleVertex != obstacle);
			this.ScheduleCleanObstacles();
			this.UpdateObstacles();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000152B8 File Offset: 0x000134B8
		private void ScheduleCleanObstacles()
		{
			this.doCleanObstacles = true;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000152C4 File Offset: 0x000134C4
		private void CleanObstacles()
		{
			for (int i = 0; i < this.obstacles.Count; i++)
			{
				ObstacleVertex obstacleVertex = this.obstacles[i];
				ObstacleVertex obstacleVertex2 = obstacleVertex;
				do
				{
					while (obstacleVertex2.next.split)
					{
						obstacleVertex2.next = obstacleVertex2.next.next;
						obstacleVertex2.next.prev = obstacleVertex2;
					}
					obstacleVertex2 = obstacleVertex2.next;
				}
				while (obstacleVertex2 != obstacleVertex);
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0001533C File Offset: 0x0001353C
		public void RemoveObstacle(ObstacleVertex v)
		{
			if (v == null)
			{
				throw new ArgumentNullException("Vertex must not be null");
			}
			if (this.Multithreading && this.doubleBuffering)
			{
				for (int i = 0; i < this.workers.Length; i++)
				{
					this.workers[i].WaitOne();
				}
			}
			this.obstacles.Remove(v);
			this.UpdateObstacles();
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000153AC File Offset: 0x000135AC
		public void UpdateObstacles()
		{
			this.doUpdateObstacles = true;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000153B8 File Offset: 0x000135B8
		public void Update()
		{
			if (this.lastStep < 0f)
			{
				this.lastStep = Time.time;
				this.deltaTime = this.DesiredDeltaTime;
			}
			if (this._useUnityTimeDelta || Time.time - this.lastStep > this.DesiredDeltaTime)
			{
				this.prevDeltaTime = this.DeltaTime;
				this.deltaTime = Time.time - this.lastStep;
				this.lastStep = Time.time;
				this.frameTimeBufferIndex++;
				this.frameTimeBufferIndex %= this.frameTimeBuffer.Length;
				this.frameTimeBuffer[this.frameTimeBufferIndex] = this.deltaTime;
				float num = 0f;
				for (int i = 0; i < this.frameTimeBuffer.Length; i++)
				{
					num += this.frameTimeBuffer[i];
				}
				num /= (float)this.frameTimeBuffer.Length;
				this.deltaTime = num;
				this.deltaTime = Math.Max(this.deltaTime, 0.0005f);
				this.frameDeltaTime = this.DeltaTime;
				if (this._useUnityTimeDelta)
				{
					this.deltaTime = (this.frameDeltaTime = Time.deltaTime);
					this.interpolation = false;
				}
				if (this.Multithreading)
				{
					if (this.doubleBuffering)
					{
						for (int j = 0; j < this.workers.Length; j++)
						{
							this.workers[j].WaitOne();
						}
						if (!this.Interpolation)
						{
							for (int k = 0; k < this.agents.Count; k++)
							{
								this.agents[k].Interpolate(1f);
							}
						}
					}
					if (this.doCleanObstacles)
					{
						this.CleanObstacles();
						this.doCleanObstacles = false;
						this.doUpdateObstacles = true;
					}
					if (this.doUpdateObstacles)
					{
						this.doUpdateObstacles = false;
						this.kdTree.BuildObstacleTree();
					}
					this.kdTree.BuildAgentTree();
					for (int l = 0; l < this.workers.Length; l++)
					{
						this.workers[l].start = l * this.agents.Count / this.workers.Length;
						this.workers[l].end = (l + 1) * this.agents.Count / this.workers.Length;
					}
					for (int m = 0; m < this.workers.Length; m++)
					{
						this.workers[m].Execute(1);
					}
					for (int n = 0; n < this.workers.Length; n++)
					{
						this.workers[n].WaitOne();
					}
					for (int num2 = 0; num2 < this.workers.Length; num2++)
					{
						this.workers[num2].Execute(2);
					}
					for (int num3 = 0; num3 < this.workers.Length; num3++)
					{
						this.workers[num3].WaitOne();
					}
					for (int num4 = 0; num4 < this.workers.Length; num4++)
					{
						this.workers[num4].Execute(0);
					}
					if (!this.doubleBuffering)
					{
						for (int num5 = 0; num5 < this.workers.Length; num5++)
						{
							this.workers[num5].WaitOne();
						}
						if (!this.Interpolation)
						{
							for (int num6 = 0; num6 < this.agents.Count; num6++)
							{
								this.agents[num6].Interpolate(1f);
							}
						}
					}
				}
				else
				{
					if (this.doCleanObstacles)
					{
						this.CleanObstacles();
						this.doCleanObstacles = false;
						this.doUpdateObstacles = true;
					}
					if (this.doUpdateObstacles)
					{
						this.doUpdateObstacles = false;
						this.kdTree.BuildObstacleTree();
					}
					this.kdTree.BuildAgentTree();
					for (int num7 = 0; num7 < this.agents.Count; num7++)
					{
						this.agents[num7].BufferSwitch();
					}
					for (int num8 = 0; num8 < this.agents.Count; num8++)
					{
						this.agents[num8].CalculateNeighbours();
						this.agents[num8].CalculateVelocity();
					}
					for (int num9 = 0; num9 < this.agents.Count; num9++)
					{
						this.agents[num9].Update();
					}
					if (!this.Interpolation)
					{
						for (int num10 = 0; num10 < this.agents.Count; num10++)
						{
							this.agents[num10].Interpolate(1f);
						}
					}
				}
			}
			this.frameDeltaTime = Time.time - this.lastFrame;
			this.lastFrame = Time.time;
			if (this.Interpolation)
			{
				for (int num11 = 0; num11 < this.agents.Count; num11++)
				{
					this.agents[num11].Interpolate((Time.time + this.frameDeltaTime - this.lastStep) / this.DeltaTime);
				}
			}
		}

		// Token: 0x040001EF RID: 495
		private bool doubleBuffering = true;

		// Token: 0x040001F0 RID: 496
		private float desiredDeltaTime = 0.05f;

		// Token: 0x040001F1 RID: 497
		private bool _useUnityTimeDelta;

		// Token: 0x040001F2 RID: 498
		private bool interpolation = true;

		// Token: 0x040001F3 RID: 499
		private Simulator.Worker[] workers;

		// Token: 0x040001F4 RID: 500
		private List<Agent> agents;

		// Token: 0x040001F5 RID: 501
		private List<ObstacleVertex> obstacles;

		// Token: 0x040001F6 RID: 502
		private List<ObstacleVertex> _dynamicObstacles;

		// Token: 0x040001F7 RID: 503
		private KDTree kdTree;

		// Token: 0x040001F8 RID: 504
		private float frameDeltaTime;

		// Token: 0x040001F9 RID: 505
		private float deltaTime;

		// Token: 0x040001FA RID: 506
		private float prevDeltaTime;

		// Token: 0x040001FB RID: 507
		private float lastStep = -99999f;

		// Token: 0x040001FC RID: 508
		private float lastFrame;

		// Token: 0x040001FD RID: 509
		private bool doUpdateObstacles;

		// Token: 0x040001FE RID: 510
		private bool doCleanObstacles;

		// Token: 0x040001FF RID: 511
		private int frameTimeBufferIndex;

		// Token: 0x04000200 RID: 512
		private float[] frameTimeBuffer = new float[5];

		// Token: 0x02000037 RID: 55
		private class Worker
		{
			// Token: 0x060002E9 RID: 745 RVA: 0x0001591C File Offset: 0x00013B1C
			public Worker(Simulator sim)
			{
				this.simulator = sim;
				this.thread = new Thread(new ThreadStart(this.Run));
				this.thread.IsBackground = true;
				this.thread.Name = "RVO Simulator Thread";
				this.thread.Start();
			}

			// Token: 0x060002EA RID: 746 RVA: 0x0001598C File Offset: 0x00013B8C
			public void Execute(int task)
			{
				this.task = task;
				this.waitFlag.Reset();
				this.runFlag.Set();
			}

			// Token: 0x060002EB RID: 747 RVA: 0x000159B0 File Offset: 0x00013BB0
			public void WaitOne()
			{
				this.waitFlag.WaitOne();
			}

			// Token: 0x060002EC RID: 748 RVA: 0x000159C0 File Offset: 0x00013BC0
			public void Terminate()
			{
				this.terminate = true;
			}

			// Token: 0x060002ED RID: 749 RVA: 0x000159CC File Offset: 0x00013BCC
			public void Run()
			{
				this.runFlag.WaitOne();
				while (!this.terminate)
				{
					try
					{
						List<Agent> agents = this.simulator.GetAgents();
						if (this.task == 0)
						{
							for (int i = this.start; i < this.end; i++)
							{
								agents[i].CalculateNeighbours();
								agents[i].CalculateVelocity();
							}
						}
						else if (this.task == 1)
						{
							for (int j = this.start; j < this.end; j++)
							{
								agents[j].Update();
							}
						}
						else
						{
							if (this.task != 2)
							{
								Debug.LogError("Invalid Task Number: " + this.task);
								throw new Exception("Invalid Task Number: " + this.task);
							}
							for (int k = this.start; k < this.end; k++)
							{
								agents[k].BufferSwitch();
							}
						}
					}
					catch (Exception message)
					{
						Debug.LogError(message);
					}
					this.waitFlag.Set();
					this.runFlag.WaitOne();
				}
			}

			// Token: 0x04000201 RID: 513
			public Thread thread;

			// Token: 0x04000202 RID: 514
			public int start;

			// Token: 0x04000203 RID: 515
			public int end;

			// Token: 0x04000204 RID: 516
			public int task;

			// Token: 0x04000205 RID: 517
			public AutoResetEvent runFlag = new AutoResetEvent(false);

			// Token: 0x04000206 RID: 518
			public ManualResetEvent waitFlag = new ManualResetEvent(true);

			// Token: 0x04000207 RID: 519
			public Simulator simulator;

			// Token: 0x04000208 RID: 520
			private bool terminate;
		}
	}
}
