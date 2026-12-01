using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Pathfinding.Serialization;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class AstarData
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00005A5C File Offset: 0x00003C5C
		public AstarPath active
		{
			get
			{
				return AstarPath.active;
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00005A64 File Offset: 0x00003C64
		public byte[] GetData()
		{
			return this.data;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00005A6C File Offset: 0x00003C6C
		public void SetData(byte[] data, uint checksum)
		{
			this.data = data;
			this.dataChecksum = checksum;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00005A7C File Offset: 0x00003C7C
		public void Awake()
		{
			this.userConnections = new UserConnection[0];
			this.graphs = new NavGraph[0];
			if (this.cacheStartup && this.data_cachedStartup != null)
			{
				this.LoadFromCache();
			}
			else
			{
				this.DeserializeGraphs();
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005AC8 File Offset: 0x00003CC8
		public void UpdateShortcuts()
		{
			this.navmesh = (NavMeshGraph)this.FindGraphOfType(typeof(NavMeshGraph));
			this.gridGraph = (GridGraph)this.FindGraphOfType(typeof(GridGraph));
			this.pointGraph = (PointGraph)this.FindGraphOfType(typeof(PointGraph));
			this.recastGraph = (RecastGraph)this.FindGraphOfType(typeof(RecastGraph));
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00005B44 File Offset: 0x00003D44
		public void LoadFromCache()
		{
			AstarPath.active.BlockUntilPathQueueBlocked();
			if (this.data_cachedStartup != null && this.data_cachedStartup.Length > 0)
			{
				this.DeserializeGraphs(this.data_cachedStartup);
				GraphModifier.TriggerEvent(GraphModifier.EventType.PostCacheLoad);
			}
			else
			{
				Debug.LogError("Can't load from cache since the cache is empty");
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005B98 File Offset: 0x00003D98
		public void SaveCacheData(SerializeSettings settings)
		{
			this.data_cachedStartup = this.SerializeGraphs(settings);
			this.cacheStartup = true;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005BB0 File Offset: 0x00003DB0
		public byte[] SerializeGraphs()
		{
			return this.SerializeGraphs(SerializeSettings.Settings);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005BC0 File Offset: 0x00003DC0
		public byte[] SerializeGraphs(SerializeSettings settings)
		{
			uint num;
			return this.SerializeGraphs(settings, out num);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005BD8 File Offset: 0x00003DD8
		public byte[] SerializeGraphs(SerializeSettings settings, out uint checksum)
		{
			AstarPath.active.BlockUntilPathQueueBlocked();
			AstarSerializer astarSerializer = new AstarSerializer(this, settings);
			astarSerializer.OpenSerialize();
			this.SerializeGraphsPart(astarSerializer);
			byte[] result = astarSerializer.CloseSerialize();
			checksum = astarSerializer.GetChecksum();
			return result;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005C14 File Offset: 0x00003E14
		public void SerializeGraphsPart(AstarSerializer sr)
		{
			sr.SerializeGraphs(this.graphs);
			sr.SerializeUserConnections(this.userConnections);
			sr.SerializeNodes();
			sr.SerializeExtraInfo();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005C48 File Offset: 0x00003E48
		public void DeserializeGraphs()
		{
			if (this.data != null && this.data.Length > 0)
			{
				this.DeserializeGraphs(this.data);
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005C70 File Offset: 0x00003E70
		private void ClearGraphs()
		{
			if (this.graphs == null)
			{
				return;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					this.graphs[i].OnDestroy();
				}
			}
			this.graphs = null;
			this.UpdateShortcuts();
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005CCC File Offset: 0x00003ECC
		public void OnDestroy()
		{
			this.ClearGraphs();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005CD4 File Offset: 0x00003ED4
		public void DeserializeGraphs(byte[] bytes)
		{
			AstarPath.active.BlockUntilPathQueueBlocked();
			try
			{
				if (bytes == null)
				{
					throw new ArgumentNullException("Bytes should not be null when passed to DeserializeGraphs");
				}
				AstarSerializer astarSerializer = new AstarSerializer(this);
				if (astarSerializer.OpenDeserialize(bytes))
				{
					this.DeserializeGraphsPart(astarSerializer);
					astarSerializer.CloseDeserialize();
				}
				else
				{
					Debug.Log("Invalid data file (cannot read zip).\nThe data is either corrupt or it was saved using a 3.0.x or earlier version of the system");
				}
				this.active.VerifyIntegrity();
			}
			catch (Exception arg)
			{
				Debug.LogWarning("Caught exception while deserializing data.\n" + arg);
				this.data_backup = bytes;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005D7C File Offset: 0x00003F7C
		public void DeserializeGraphsAdditive(byte[] bytes)
		{
			AstarPath.active.BlockUntilPathQueueBlocked();
			try
			{
				if (bytes == null)
				{
					throw new ArgumentNullException("Bytes should not be null when passed to DeserializeGraphs");
				}
				AstarSerializer astarSerializer = new AstarSerializer(this);
				if (astarSerializer.OpenDeserialize(bytes))
				{
					this.DeserializeGraphsPartAdditive(astarSerializer);
					astarSerializer.CloseDeserialize();
				}
				else
				{
					Debug.Log("Invalid data file (cannot read zip).");
				}
				this.active.VerifyIntegrity();
			}
			catch (Exception arg)
			{
				Debug.LogWarning("Caught exception while deserializing data.\n" + arg);
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005E1C File Offset: 0x0000401C
		public void DeserializeGraphsPart(AstarSerializer sr)
		{
			this.ClearGraphs();
			this.graphs = sr.DeserializeGraphs();
			if (this.graphs != null)
			{
				for (int i = 0; i < this.graphs.Length; i++)
				{
					if (this.graphs[i] != null)
					{
						this.graphs[i].graphIndex = (uint)i;
					}
				}
			}
			this.userConnections = sr.DeserializeUserConnections();
			sr.DeserializeExtraInfo();
			sr.PostDeserialization();
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005E94 File Offset: 0x00004094
		public void DeserializeGraphsPartAdditive(AstarSerializer sr)
		{
			if (this.graphs == null)
			{
				this.graphs = new NavGraph[0];
			}
			if (this.userConnections == null)
			{
				this.userConnections = new UserConnection[0];
			}
			List<NavGraph> list = new List<NavGraph>(this.graphs);
			list.AddRange(sr.DeserializeGraphs());
			this.graphs = list.ToArray();
			if (this.graphs != null)
			{
				for (int l = 0; l < this.graphs.Length; l++)
				{
					if (this.graphs[l] != null)
					{
						this.graphs[l].graphIndex = (uint)l;
					}
				}
			}
			List<UserConnection> list2 = new List<UserConnection>(this.userConnections);
			list2.AddRange(sr.DeserializeUserConnections());
			this.userConnections = list2.ToArray();
			sr.DeserializeNodes();
			int i;
			for (i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					this.graphs[i].GetNodes(delegate(GraphNode node)
					{
						node.GraphIndex = (uint)i;
						return true;
					});
				}
			}
			sr.DeserializeExtraInfo();
			sr.PostDeserialization();
			for (int j = 0; j < this.graphs.Length; j++)
			{
				for (int k = j + 1; k < this.graphs.Length; k++)
				{
					if (this.graphs[j] != null && this.graphs[k] != null && this.graphs[j].guid == this.graphs[k].guid)
					{
						Debug.LogWarning("Guid Conflict when importing graphs additively. Imported graph will get a new Guid.\nThis message is (relatively) harmless.");
						this.graphs[j].guid = Pathfinding.Util.Guid.NewGuid();
						break;
					}
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00006074 File Offset: 0x00004274
		public void FindGraphTypes()
		{
			Assembly assembly = Assembly.GetAssembly(typeof(AstarPath));
			Type[] types = assembly.GetTypes();
			List<Type> list = new List<Type>();
			foreach (Type type in types)
			{
				for (Type baseType = type.BaseType; baseType != null; baseType = baseType.BaseType)
				{
					if (baseType == typeof(NavGraph))
					{
						list.Add(type);
						break;
					}
				}
			}
			this.graphTypes = list.ToArray();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00006108 File Offset: 0x00004308
		public Type GetGraphType(string type)
		{
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i].Name == type)
				{
					return this.graphTypes[i];
				}
			}
			return null;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00006150 File Offset: 0x00004350
		public NavGraph CreateGraph(string type)
		{
			Debug.Log("Creating Graph of type '" + type + "'");
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i].Name == type)
				{
					return this.CreateGraph(this.graphTypes[i]);
				}
			}
			Debug.LogError("Graph type (" + type + ") wasn't found");
			return null;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000061C8 File Offset: 0x000043C8
		public NavGraph CreateGraph(Type type)
		{
			NavGraph navGraph = Activator.CreateInstance(type) as NavGraph;
			navGraph.active = this.active;
			return navGraph;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000061F0 File Offset: 0x000043F0
		public NavGraph AddGraph(string type)
		{
			NavGraph navGraph = null;
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i].Name == type)
				{
					navGraph = this.CreateGraph(this.graphTypes[i]);
				}
			}
			if (navGraph == null)
			{
				Debug.LogError("No NavGraph of type '" + type + "' could be found");
				return null;
			}
			this.AddGraph(navGraph);
			return navGraph;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00006264 File Offset: 0x00004464
		public NavGraph AddGraph(Type type)
		{
			NavGraph navGraph = null;
			for (int i = 0; i < this.graphTypes.Length; i++)
			{
				if (this.graphTypes[i] == type)
				{
					navGraph = this.CreateGraph(this.graphTypes[i]);
				}
			}
			if (navGraph == null)
			{
				Debug.LogError(string.Concat(new object[]
				{
					"No NavGraph of type '",
					type,
					"' could be found, ",
					this.graphTypes.Length,
					" graph types are avaliable"
				}));
				return null;
			}
			this.AddGraph(navGraph);
			return navGraph;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000062F8 File Offset: 0x000044F8
		public void AddGraph(NavGraph graph)
		{
			AstarPath.active.BlockUntilPathQueueBlocked();
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] == null)
				{
					this.graphs[i] = graph;
					return;
				}
			}
			if (this.graphs != null && (long)this.graphs.Length >= 2L)
			{
				throw new Exception("Graph Count Limit Reached. You cannot have more than " + 3U + " graphs. Some compiler directives can change this limit, e.g ASTAR_MORE_AREAS, look under the 'Optimizations' tab in the A* Inspector");
			}
			this.graphs = new List<NavGraph>(this.graphs)
			{
				graph
			}.ToArray();
			this.UpdateShortcuts();
			graph.active = this.active;
			graph.Awake();
			graph.graphIndex = (uint)(this.graphs.Length - 1);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000063BC File Offset: 0x000045BC
		public bool RemoveGraph(NavGraph graph)
		{
			graph.SafeOnDestroy();
			int i;
			for (i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] == graph)
				{
					break;
				}
			}
			if (i == this.graphs.Length)
			{
				return false;
			}
			this.graphs[i] = null;
			this.UpdateShortcuts();
			return true;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000641C File Offset: 0x0000461C
		public static NavGraph GetGraph(GraphNode node)
		{
			if (node == null)
			{
				return null;
			}
			AstarPath active = AstarPath.active;
			if (active == null)
			{
				return null;
			}
			AstarData astarData = active.astarData;
			if (astarData == null)
			{
				return null;
			}
			if (astarData.graphs == null)
			{
				return null;
			}
			uint graphIndex = node.GraphIndex;
			if ((ulong)graphIndex >= (ulong)((long)astarData.graphs.Length))
			{
				return null;
			}
			return astarData.graphs[(int)graphIndex];
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00006484 File Offset: 0x00004684
		public GraphNode GetNode(int graphIndex, int nodeIndex)
		{
			return this.GetNode(graphIndex, nodeIndex, this.graphs);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00006494 File Offset: 0x00004694
		public GraphNode GetNode(int graphIndex, int nodeIndex, NavGraph[] graphs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000649C File Offset: 0x0000469C
		public NavGraph FindGraphOfType(Type type)
		{
			if (this.graphs != null)
			{
				for (int i = 0; i < this.graphs.Length; i++)
				{
					if (this.graphs[i] != null && this.graphs[i].GetType() == type)
					{
						return this.graphs[i];
					}
				}
			}
			return null;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000064F8 File Offset: 0x000046F8
		public IEnumerable FindGraphsOfType(Type type)
		{
			if (this.graphs == null)
			{
				yield break;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null && this.graphs[i].GetType() == type)
				{
					yield return this.graphs[i];
				}
			}
			yield break;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000652C File Offset: 0x0000472C
		public IEnumerable GetUpdateableGraphs()
		{
			if (this.graphs == null)
			{
				yield break;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null && this.graphs[i] is IUpdatableGraph)
				{
					yield return this.graphs[i];
				}
			}
			yield break;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006550 File Offset: 0x00004750
		public IEnumerable GetRaycastableGraphs()
		{
			if (this.graphs == null)
			{
				yield break;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null && this.graphs[i] is IRaycastableGraph)
				{
					yield return this.graphs[i];
				}
			}
			yield break;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00006574 File Offset: 0x00004774
		public int GetGraphIndex(NavGraph graph)
		{
			if (graph == null)
			{
				throw new ArgumentNullException("graph");
			}
			if (this.graphs != null)
			{
				for (int i = 0; i < this.graphs.Length; i++)
				{
					if (graph == this.graphs[i])
					{
						return i;
					}
				}
			}
			Debug.LogError("Graph doesn't exist");
			return -1;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000065D4 File Offset: 0x000047D4
		public int GuidToIndex(Pathfinding.Util.Guid guid)
		{
			if (this.graphs == null)
			{
				return -1;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					if (this.graphs[i].guid == guid)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00006634 File Offset: 0x00004834
		public NavGraph GuidToGraph(Pathfinding.Util.Guid guid)
		{
			if (this.graphs == null)
			{
				return null;
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					if (this.graphs[i].guid == guid)
					{
						return this.graphs[i];
					}
				}
			}
			return null;
		}

		// Token: 0x04000076 RID: 118
		[NonSerialized]
		public NavMeshGraph navmesh;

		// Token: 0x04000077 RID: 119
		[NonSerialized]
		public GridGraph gridGraph;

		// Token: 0x04000078 RID: 120
		[NonSerialized]
		public PointGraph pointGraph;

		// Token: 0x04000079 RID: 121
		[NonSerialized]
		public RecastGraph recastGraph;

		// Token: 0x0400007A RID: 122
		public Type[] graphTypes;

		// Token: 0x0400007B RID: 123
		[NonSerialized]
		public NavGraph[] graphs = new NavGraph[0];

		// Token: 0x0400007C RID: 124
		[NonSerialized]
		public UserConnection[] userConnections = new UserConnection[0];

		// Token: 0x0400007D RID: 125
		public bool hasBeenReverted;

		// Token: 0x0400007E RID: 126
		[SerializeField]
		private byte[] data;

		// Token: 0x0400007F RID: 127
		public uint dataChecksum;

		// Token: 0x04000080 RID: 128
		public byte[] data_backup;

		// Token: 0x04000081 RID: 129
		public byte[] data_cachedStartup;

		// Token: 0x04000082 RID: 130
		public byte[] revertData;

		// Token: 0x04000083 RID: 131
		[SerializeField]
		public bool cacheStartup;

		// Token: 0x04000084 RID: 132
		public bool compress;
	}
}
