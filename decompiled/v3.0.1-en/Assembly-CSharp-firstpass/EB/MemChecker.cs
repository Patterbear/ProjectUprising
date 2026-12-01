using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace EB
{
	// Token: 0x02000374 RID: 884
	public static class MemChecker
	{
		// Token: 0x060015C3 RID: 5571 RVA: 0x0005B080 File Offset: 0x00059280
		public static void Add(string name, object obj)
		{
			if (!MemChecker.enabled)
			{
				return;
			}
			if (MemChecker.nodes == null)
			{
				MemChecker.nodes = new List<MemCheckerNode>();
			}
			bool dupe = false;
			string str = string.Empty;
			for (int i = MemChecker.nodes.Count - 1; i >= 0; i--)
			{
				if (MemChecker.nodes[i].weak.Equals(obj))
				{
					str = " duplicate";
					dupe = true;
				}
			}
			MemChecker.nodes.Add(new MemCheckerNode(name + str, obj, dupe));
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x0005B10C File Offset: 0x0005930C
		public static void Add(object obj)
		{
			if (!MemChecker.enabled)
			{
				return;
			}
			if (MemChecker.nodes == null)
			{
				MemChecker.nodes = new List<MemCheckerNode>();
			}
			string str = string.Empty;
			bool dupe = false;
			for (int i = MemChecker.nodes.Count - 1; i >= 0; i--)
			{
				if (MemChecker.nodes[i].weak.Equals(obj))
				{
					str = " duplicate";
					dupe = true;
				}
			}
			MemChecker.nodes.Add(new MemCheckerNode(obj.GetType().ToString() + str, obj, dupe));
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x0005B1A4 File Offset: 0x000593A4
		public static void RemoveStale()
		{
			for (int i = MemChecker.nodes.Count - 1; i >= 0; i--)
			{
				if (!MemChecker.nodes[i].weak.IsAlive)
				{
					MemChecker.nodes.RemoveAt(i);
				}
			}
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x0005B1F4 File Offset: 0x000593F4
		public static void Check()
		{
			int count = MemChecker.nodes.Count;
			Debug.LogError("BEFORE REMOVESTALE COUNT " + MemChecker.nodes.Count, new object[0]);
			MemChecker.RemoveStale();
			Debug.LogError("STARTO++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++", new object[0]);
			Debug.LogError(string.Concat(new object[]
			{
				"Remaining Objects: ",
				MemChecker.nodes.Count,
				" : ",
				count - MemChecker.nodes.Count,
				" removed"
			}), new object[0]);
			int num = 0;
			for (int i = MemChecker.nodes.Count - 1; i >= 0; i--)
			{
				if (MemChecker.nodes[i].weak.IsAlive)
				{
					int num2 = 0;
					num += num2;
				}
			}
			Debug.LogError("ENDO++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++", new object[0]);
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x0005B2E8 File Offset: 0x000594E8
		public static bool IsCollecting()
		{
			return MemChecker.enabled;
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x0005B2F0 File Offset: 0x000594F0
		public static void EnableCollecting(bool _enabled)
		{
			MemChecker.enabled = _enabled;
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x0005B2F8 File Offset: 0x000594F8
		private static int GetObjectSize(object TestObject)
		{
			if (!MemChecker.IsSerializable(TestObject))
			{
				return 0;
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, TestObject);
			byte[] array = memoryStream.ToArray();
			return array.Length;
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x0005B330 File Offset: 0x00059530
		private static bool IsSerializable(object obj)
		{
			return obj is ISerializable || Attribute.IsDefined(typeof(object), typeof(SerializableAttribute));
		}

		// Token: 0x04000E61 RID: 3681
		private static bool enabled = true;

		// Token: 0x04000E62 RID: 3682
		public static List<MemCheckerNode> nodes;
	}
}
