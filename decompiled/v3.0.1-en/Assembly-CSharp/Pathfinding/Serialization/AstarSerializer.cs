using System;
using System.IO;
using System.Text;
using Pathfinding.Ionic.Zip;
using Pathfinding.Serialization.JsonFx;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding.Serialization
{
	// Token: 0x02000044 RID: 68
	public class AstarSerializer
	{
		// Token: 0x06000320 RID: 800 RVA: 0x0001740C File Offset: 0x0001560C
		public AstarSerializer(AstarData data)
		{
			this.data = data;
			this.settings = SerializeSettings.Settings;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00017444 File Offset: 0x00015644
		public AstarSerializer(AstarData data, SerializeSettings settings)
		{
			this.data = data;
			this.settings = settings;
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00017484 File Offset: 0x00015684
		private static StringBuilder GetStringBuilder()
		{
			AstarSerializer._stringBuilder.Length = 0;
			return AstarSerializer._stringBuilder;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00017498 File Offset: 0x00015698
		public void AddChecksum(byte[] bytes)
		{
			this.checksum = Checksum.GetChecksum(bytes, this.checksum);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000174AC File Offset: 0x000156AC
		public uint GetChecksum()
		{
			return this.checksum;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000174B4 File Offset: 0x000156B4
		public void OpenSerialize()
		{
			this.zip = new ZipFile();
			this.zip.AlternateEncoding = Encoding.UTF8;
			this.zip.AlternateEncodingUsage = ZipOption.Always;
			this.writerSettings = new JsonWriterSettings();
			this.writerSettings.AddTypeConverter(new VectorConverter());
			this.writerSettings.AddTypeConverter(new BoundsConverter());
			this.writerSettings.AddTypeConverter(new LayerMaskConverter());
			this.writerSettings.AddTypeConverter(new MatrixConverter());
			this.writerSettings.AddTypeConverter(new GuidConverter());
			this.writerSettings.AddTypeConverter(new UnityObjectConverter());
			this.writerSettings.PrettyPrint = this.settings.prettyPrint;
			this.meta = new GraphMeta();
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00017574 File Offset: 0x00015774
		public byte[] CloseSerialize()
		{
			byte[] array = this.SerializeMeta();
			this.AddChecksum(array);
			this.zip.AddEntry("meta.json", array);
			MemoryStream memoryStream = new MemoryStream();
			this.zip.Save(memoryStream);
			memoryStream.Close();
			array = memoryStream.ToArray();
			this.zip.Dispose();
			this.zip = null;
			return array;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000175D4 File Offset: 0x000157D4
		public void SerializeGraphs(NavGraph[] _graphs)
		{
			if (this.graphs != null)
			{
				throw new InvalidOperationException("Cannot serialize graphs multiple times.");
			}
			this.graphs = _graphs;
			if (this.zip == null)
			{
				throw new NullReferenceException("You must not call CloseSerialize before a call to this function");
			}
			if (this.graphs == null)
			{
				this.graphs = new NavGraph[0];
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					byte[] array = this.Serialize(this.graphs[i]);
					this.AddChecksum(array);
					this.zip.AddEntry("graph" + i + ".json", array);
				}
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00017690 File Offset: 0x00015890
		public void SerializeUserConnections(UserConnection[] conns)
		{
			if (conns == null)
			{
				conns = new UserConnection[0];
			}
			StringBuilder stringBuilder = AstarSerializer.GetStringBuilder();
			JsonWriter jsonWriter = new JsonWriter(stringBuilder, this.writerSettings);
			jsonWriter.Write(conns);
			byte[] bytes = this.encoding.GetBytes(stringBuilder.ToString());
			if (bytes.Length <= 2)
			{
				return;
			}
			this.AddChecksum(bytes);
			this.zip.AddEntry("connections.json", bytes);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000176FC File Offset: 0x000158FC
		private byte[] SerializeMeta()
		{
			this.meta.version = AstarPath.Version;
			this.meta.graphs = this.data.graphs.Length;
			this.meta.guids = new string[this.data.graphs.Length];
			this.meta.typeNames = new string[this.data.graphs.Length];
			this.meta.nodeCounts = new int[this.data.graphs.Length];
			for (int i = 0; i < this.data.graphs.Length; i++)
			{
				if (this.data.graphs[i] != null)
				{
					this.meta.guids[i] = this.data.graphs[i].guid.ToString();
					this.meta.typeNames[i] = this.data.graphs[i].GetType().FullName;
				}
			}
			StringBuilder stringBuilder = AstarSerializer.GetStringBuilder();
			JsonWriter jsonWriter = new JsonWriter(stringBuilder, this.writerSettings);
			jsonWriter.Write(this.meta);
			return this.encoding.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00017838 File Offset: 0x00015A38
		public byte[] Serialize(NavGraph graph)
		{
			StringBuilder stringBuilder = AstarSerializer.GetStringBuilder();
			JsonWriter jsonWriter = new JsonWriter(stringBuilder, this.writerSettings);
			jsonWriter.Write(graph);
			return this.encoding.GetBytes(stringBuilder.ToString());
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00017870 File Offset: 0x00015A70
		public void SerializeNodes()
		{
			if (!this.settings.nodes)
			{
				return;
			}
			if (this.graphs == null)
			{
				throw new InvalidOperationException("Cannot serialize nodes with no serialized graphs (call SerializeGraphs first)");
			}
			for (int i = 0; i < this.graphs.Length; i++)
			{
				byte[] array = this.SerializeNodes(i);
				this.AddChecksum(array);
				this.zip.AddEntry("graph" + i + "_nodes.binary", array);
			}
			for (int j = 0; j < this.graphs.Length; j++)
			{
				byte[] array2 = this.SerializeNodeConnections(j);
				this.AddChecksum(array2);
				this.zip.AddEntry("graph" + j + "_conns.binary", array2);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00017938 File Offset: 0x00015B38
		private byte[] SerializeNodes(int index)
		{
			return new byte[0];
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00017940 File Offset: 0x00015B40
		public void SerializeExtraInfo()
		{
			if (!this.settings.nodes)
			{
				return;
			}
			int totCount = 0;
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					this.graphs[i].GetNodes(delegate(GraphNode node)
					{
						totCount = Math.Max(node.NodeIndex, totCount);
						if (node.NodeIndex == -1)
						{
							Debug.LogError("Graph contains destroyed nodes. This is a bug.");
						}
						return true;
					});
				}
			}
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter wr = new BinaryWriter(memoryStream);
			wr.Write(totCount);
			int c = 0;
			for (int j = 0; j < this.graphs.Length; j++)
			{
				if (this.graphs[j] != null)
				{
					this.graphs[j].GetNodes(delegate(GraphNode node)
					{
						c = Math.Max(node.NodeIndex, c);
						wr.Write(node.NodeIndex);
						return true;
					});
				}
			}
			if (c != totCount)
			{
				throw new Exception("Some graphs are not consistent in their GetNodes calls, sequential calls give different results.");
			}
			wr.Close();
			byte[] array = memoryStream.ToArray();
			this.AddChecksum(array);
			this.zip.AddEntry("graph_references.binary", array);
			for (int k = 0; k < this.graphs.Length; k++)
			{
				if (this.graphs[k] != null)
				{
					MemoryStream memoryStream2 = new MemoryStream();
					BinaryWriter binaryWriter = new BinaryWriter(memoryStream2);
					GraphSerializationContext ctx = new GraphSerializationContext(binaryWriter);
					this.graphs[k].SerializeExtraInfo(ctx);
					binaryWriter.Close();
					byte[] array2 = memoryStream2.ToArray();
					this.AddChecksum(array2);
					this.zip.AddEntry("graph" + k + "_extra.binary", array2);
					memoryStream2 = new MemoryStream();
					binaryWriter = new BinaryWriter(memoryStream2);
					ctx = new GraphSerializationContext(binaryWriter);
					this.graphs[k].GetNodes(delegate(GraphNode node)
					{
						node.SerializeReferences(ctx);
						return true;
					});
					binaryWriter.Close();
					array2 = memoryStream2.ToArray();
					this.AddChecksum(array2);
					this.zip.AddEntry("graph" + k + "_references.binary", array2);
				}
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00017B94 File Offset: 0x00015D94
		private byte[] SerializeNodeConnections(int index)
		{
			return new byte[0];
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00017B9C File Offset: 0x00015D9C
		public bool OpenDeserialize(byte[] bytes)
		{
			this.readerSettings = new JsonReaderSettings();
			this.readerSettings.AddTypeConverter(new VectorConverter());
			this.readerSettings.AddTypeConverter(new BoundsConverter());
			this.readerSettings.AddTypeConverter(new LayerMaskConverter());
			this.readerSettings.AddTypeConverter(new MatrixConverter());
			this.readerSettings.AddTypeConverter(new GuidConverter());
			this.readerSettings.AddTypeConverter(new UnityObjectConverter());
			this.str = new MemoryStream();
			this.str.Write(bytes, 0, bytes.Length);
			this.str.Position = 0L;
			try
			{
				this.zip = ZipFile.Read(this.str);
			}
			catch (ZipException arg)
			{
				Debug.LogWarning("Caught exception when loading from zip\n" + arg);
				this.str.Close();
				return false;
			}
			this.meta = this.DeserializeMeta(this.zip["meta.json"]);
			if (this.meta.version > AstarPath.Version)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Trying to load data from a newer version of the A* Pathfinding Project\nCurrent version: ",
					AstarPath.Version,
					" Data version: ",
					this.meta.version
				}));
			}
			else if (this.meta.version < AstarPath.Version)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Trying to load data from an older version of the A* Pathfinding Project\nCurrent version: ",
					AstarPath.Version,
					" Data version: ",
					this.meta.version,
					"\nThis is usually fine, it just means you have upgraded to a new version.\nHowever node data (not settings) can get corrupted between versions, so it is recommendedto recalculate any caches (those for faster startup) and resave any files. Even if it seems to load fine, it might cause subtle bugs.\n"
				}));
			}
			return true;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00017D64 File Offset: 0x00015F64
		public void CloseDeserialize()
		{
			this.str.Close();
			this.zip.Dispose();
			this.zip = null;
			this.str = null;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00017D98 File Offset: 0x00015F98
		public NavGraph[] DeserializeGraphs()
		{
			this.graphs = new NavGraph[this.meta.graphs];
			int num = 0;
			for (int i = 0; i < this.meta.graphs; i++)
			{
				Type graphType = this.meta.GetGraphType(i);
				if (graphType != null)
				{
					num++;
					ZipEntry zipEntry = this.zip["graph" + i + ".json"];
					if (zipEntry == null)
					{
						throw new FileNotFoundException(string.Concat(new object[]
						{
							"Could not find data for graph ",
							i,
							" in zip. Entry 'graph+",
							i,
							".json' does not exist"
						}));
					}
					string @string = this.GetString(zipEntry);
					NavGraph navGraph = this.data.CreateGraph(graphType);
					JsonReader jsonReader = new JsonReader(@string, this.readerSettings);
					jsonReader.PopulateObject<NavGraph>(ref navGraph);
					this.graphs[i] = navGraph;
					if (this.graphs[i].guid.ToString() != this.meta.guids[i])
					{
						throw new Exception("Guid in graph file not equal to guid defined in meta file. Have you edited the data manually?\n" + this.graphs[i].guid.ToString() + " != " + this.meta.guids[i]);
					}
				}
			}
			NavGraph[] array = new NavGraph[num];
			num = 0;
			for (int j = 0; j < this.graphs.Length; j++)
			{
				if (this.graphs[j] != null)
				{
					array[num] = this.graphs[j];
					num++;
				}
			}
			this.graphs = array;
			return this.graphs;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00017F4C File Offset: 0x0001614C
		public UserConnection[] DeserializeUserConnections()
		{
			ZipEntry zipEntry = this.zip["connections.json"];
			if (zipEntry == null)
			{
				return new UserConnection[0];
			}
			string @string = this.GetString(zipEntry);
			JsonReader jsonReader = new JsonReader(@string, this.readerSettings);
			return (UserConnection[])jsonReader.Deserialize(typeof(UserConnection[]));
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00017FA4 File Offset: 0x000161A4
		public void DeserializeNodes()
		{
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					if (this.zip.ContainsEntry("graph" + i + "_nodes.binary"))
					{
					}
				}
			}
			for (int j = 0; j < this.graphs.Length; j++)
			{
				if (this.graphs[j] != null)
				{
					ZipEntry zipEntry = this.zip["graph" + j + "_nodes.binary"];
					if (zipEntry != null)
					{
						MemoryStream memoryStream = new MemoryStream();
						zipEntry.Extract(memoryStream);
						memoryStream.Position = 0L;
						BinaryReader reader = new BinaryReader(memoryStream);
						this.DeserializeNodes(j, reader);
					}
				}
			}
			for (int k = 0; k < this.graphs.Length; k++)
			{
				if (this.graphs[k] != null)
				{
					ZipEntry zipEntry2 = this.zip["graph" + k + "_conns.binary"];
					if (zipEntry2 != null)
					{
						MemoryStream memoryStream2 = new MemoryStream();
						zipEntry2.Extract(memoryStream2);
						memoryStream2.Position = 0L;
						BinaryReader reader2 = new BinaryReader(memoryStream2);
						this.DeserializeNodeConnections(k, reader2);
					}
				}
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00018110 File Offset: 0x00016310
		public void DeserializeExtraInfo()
		{
			bool flag = false;
			for (int i = 0; i < this.graphs.Length; i++)
			{
				ZipEntry zipEntry = this.zip["graph" + i + "_extra.binary"];
				if (zipEntry != null)
				{
					flag = true;
					MemoryStream memoryStream = new MemoryStream();
					zipEntry.Extract(memoryStream);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					BinaryReader reader2 = new BinaryReader(memoryStream);
					GraphSerializationContext ctx2 = new GraphSerializationContext(reader2, null, i);
					this.graphs[i].DeserializeExtraInfo(ctx2);
				}
			}
			if (!flag)
			{
				return;
			}
			int totCount = 0;
			for (int j = 0; j < this.graphs.Length; j++)
			{
				if (this.graphs[j] != null)
				{
					this.graphs[j].GetNodes(delegate(GraphNode node)
					{
						totCount = Math.Max(node.NodeIndex, totCount);
						if (node.NodeIndex == -1)
						{
							Debug.LogError("Graph contains destroyed nodes. This is a bug.");
						}
						return true;
					});
				}
			}
			ZipEntry zipEntry2 = this.zip["graph_references.binary"];
			if (zipEntry2 == null)
			{
				throw new Exception("Node references not found in the data. Was this loaded from an older version of the A* Pathfinding Project?");
			}
			MemoryStream memoryStream2 = new MemoryStream();
			zipEntry2.Extract(memoryStream2);
			memoryStream2.Seek(0L, SeekOrigin.Begin);
			BinaryReader reader = new BinaryReader(memoryStream2);
			int num = reader.ReadInt32();
			GraphNode[] int2Node = new GraphNode[num + 1];
			try
			{
				for (int k = 0; k < this.graphs.Length; k++)
				{
					if (this.graphs[k] != null)
					{
						this.graphs[k].GetNodes(delegate(GraphNode node)
						{
							int2Node[reader.ReadInt32()] = node;
							return true;
						});
					}
				}
			}
			catch (Exception innerException)
			{
				throw new Exception("Some graph(s) has thrown an exception during GetNodes, or some graph(s) have deserialized more or fewer nodes than were serialized", innerException);
			}
			reader.Close();
			for (int l = 0; l < this.graphs.Length; l++)
			{
				if (this.graphs[l] != null)
				{
					zipEntry2 = this.zip["graph" + l + "_references.binary"];
					if (zipEntry2 == null)
					{
						throw new Exception("Node references for graph " + l + " not found in the data. Was this loaded from an older version of the A* Pathfinding Project?");
					}
					memoryStream2 = new MemoryStream();
					zipEntry2.Extract(memoryStream2);
					memoryStream2.Seek(0L, SeekOrigin.Begin);
					reader = new BinaryReader(memoryStream2);
					GraphSerializationContext ctx = new GraphSerializationContext(reader, int2Node, l);
					this.graphs[l].GetNodes(delegate(GraphNode node)
					{
						node.DeserializeReferences(ctx);
						return true;
					});
				}
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000183DC File Offset: 0x000165DC
		public void PostDeserialization()
		{
			for (int i = 0; i < this.graphs.Length; i++)
			{
				if (this.graphs[i] != null)
				{
					this.graphs[i].PostDeserialization();
				}
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00018424 File Offset: 0x00016624
		private void DeserializeNodes(int index, BinaryReader reader)
		{
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00018428 File Offset: 0x00016628
		private void DeserializeNodeConnections(int index, BinaryReader reader)
		{
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0001842C File Offset: 0x0001662C
		public GraphNode GetNodeWithIndex(int index)
		{
			return null;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00018430 File Offset: 0x00016630
		private string GetString(ZipEntry entry)
		{
			MemoryStream memoryStream = new MemoryStream();
			entry.Extract(memoryStream);
			memoryStream.Position = 0L;
			StreamReader streamReader = new StreamReader(memoryStream);
			string result = streamReader.ReadToEnd();
			memoryStream.Position = 0L;
			streamReader.Close();
			return result;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00018470 File Offset: 0x00016670
		private GraphMeta DeserializeMeta(ZipEntry entry)
		{
			string @string = this.GetString(entry);
			JsonReader jsonReader = new JsonReader(@string, this.readerSettings);
			return (GraphMeta)jsonReader.Deserialize(typeof(GraphMeta));
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000184A8 File Offset: 0x000166A8
		public static void SaveToFile(string path, byte[] data)
		{
			using (FileStream fileStream = new FileStream(path, FileMode.Create))
			{
				fileStream.Write(data, 0, data.Length);
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x000184F8 File Offset: 0x000166F8
		public static byte[] LoadFromFile(string path)
		{
			byte[] result;
			using (FileStream fileStream = new FileStream(path, FileMode.Open))
			{
				byte[] array = new byte[(int)fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
				result = array;
			}
			return result;
		}

		// Token: 0x04000222 RID: 546
		private const string jsonExt = ".json";

		// Token: 0x04000223 RID: 547
		private const string binaryExt = ".binary";

		// Token: 0x04000224 RID: 548
		private AstarData data;

		// Token: 0x04000225 RID: 549
		public JsonWriterSettings writerSettings;

		// Token: 0x04000226 RID: 550
		public JsonReaderSettings readerSettings;

		// Token: 0x04000227 RID: 551
		private ZipFile zip;

		// Token: 0x04000228 RID: 552
		private MemoryStream str;

		// Token: 0x04000229 RID: 553
		private GraphMeta meta;

		// Token: 0x0400022A RID: 554
		private SerializeSettings settings;

		// Token: 0x0400022B RID: 555
		private NavGraph[] graphs;

		// Token: 0x0400022C RID: 556
		private uint checksum = uint.MaxValue;

		// Token: 0x0400022D RID: 557
		private UTF8Encoding encoding = new UTF8Encoding();

		// Token: 0x0400022E RID: 558
		private static StringBuilder _stringBuilder = new StringBuilder();
	}
}
