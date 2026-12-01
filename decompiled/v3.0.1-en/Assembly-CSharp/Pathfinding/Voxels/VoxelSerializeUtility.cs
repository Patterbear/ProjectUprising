using System;
using System.IO;
using Pathfinding.Ionic.Zip;

namespace Pathfinding.Voxels
{
	// Token: 0x02000085 RID: 133
	public static class VoxelSerializeUtility
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x00031064 File Offset: 0x0002F264
		public static byte[] SerializeVoxelAreaCompactData(VoxelArea v)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(v.width);
			binaryWriter.Write(v.depth);
			binaryWriter.Write(v.compactCells.Length);
			binaryWriter.Write(v.compactSpans.Length);
			binaryWriter.Write(v.areaTypes.Length);
			for (int i = 0; i < v.compactCells.Length; i++)
			{
				binaryWriter.Write(v.compactCells[i].index);
				binaryWriter.Write(v.compactCells[i].count);
			}
			for (int j = 0; j < v.compactSpans.Length; j++)
			{
				binaryWriter.Write(v.compactSpans[j].con);
				binaryWriter.Write(v.compactSpans[j].h);
				binaryWriter.Write(v.compactSpans[j].reg);
				binaryWriter.Write(v.compactSpans[j].y);
			}
			for (int k = 0; k < v.areaTypes.Length; k++)
			{
				binaryWriter.Write(v.areaTypes[k]);
			}
			binaryWriter.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000311B4 File Offset: 0x0002F3B4
		public static byte[] SerializeVoxelAreaData(VoxelArea v)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(v.width);
			binaryWriter.Write(v.depth);
			binaryWriter.Write(v.linkedSpans.Length);
			for (int i = 0; i < v.linkedSpans.Length; i++)
			{
				binaryWriter.Write(v.linkedSpans[i].area);
				binaryWriter.Write(v.linkedSpans[i].bottom);
				binaryWriter.Write(v.linkedSpans[i].next);
				binaryWriter.Write(v.linkedSpans[i].top);
			}
			binaryWriter.Flush();
			ZipFile zipFile = new ZipFile();
			memoryStream.Position = 0L;
			zipFile.AddEntry("data", memoryStream);
			MemoryStream memoryStream2 = new MemoryStream();
			zipFile.Save(memoryStream2);
			byte[] result = memoryStream2.ToArray();
			memoryStream.Close();
			memoryStream2.Close();
			return result;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000312B4 File Offset: 0x0002F4B4
		public static void DeserializeVoxelAreaData(byte[] bytes, VoxelArea target)
		{
			ZipFile zipFile = new ZipFile();
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.Write(bytes, 0, bytes.Length);
			memoryStream.Position = 0L;
			zipFile = ZipFile.Read(memoryStream);
			MemoryStream memoryStream2 = new MemoryStream();
			zipFile["data"].Extract(memoryStream2);
			memoryStream2.Position = 0L;
			BinaryReader binaryReader = new BinaryReader(memoryStream2);
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			if (target.width != num)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"target VoxelArea has a different width than the data (",
					target.width,
					" != ",
					num,
					")"
				}));
			}
			if (target.depth != num2)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"target VoxelArea has a different depth than the data (",
					target.depth,
					" != ",
					num2,
					")"
				}));
			}
			LinkedVoxelSpan[] array = new LinkedVoxelSpan[binaryReader.ReadInt32()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].area = binaryReader.ReadInt32();
				array[i].bottom = binaryReader.ReadUInt32();
				array[i].next = binaryReader.ReadInt32();
				array[i].top = binaryReader.ReadUInt32();
			}
			target.linkedSpans = array;
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00031438 File Offset: 0x0002F638
		public static void DeserializeVoxelAreaCompactData(byte[] bytes, VoxelArea target)
		{
			MemoryStream input = new MemoryStream(bytes);
			BinaryReader binaryReader = new BinaryReader(input);
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			if (target.width != num)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"target VoxelArea has a different width than the data (",
					target.width,
					" != ",
					num,
					")"
				}));
			}
			if (target.depth != num2)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"target VoxelArea has a different depth than the data (",
					target.depth,
					" != ",
					num2,
					")"
				}));
			}
			CompactVoxelCell[] array = new CompactVoxelCell[binaryReader.ReadInt32()];
			CompactVoxelSpan[] array2 = new CompactVoxelSpan[binaryReader.ReadInt32()];
			int[] array3 = new int[binaryReader.ReadInt32()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].index = binaryReader.ReadUInt32();
				array[i].count = binaryReader.ReadUInt32();
			}
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].con = binaryReader.ReadUInt32();
				array2[j].h = binaryReader.ReadUInt32();
				array2[j].reg = binaryReader.ReadInt32();
				array2[j].y = binaryReader.ReadUInt16();
			}
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = binaryReader.ReadInt32();
			}
			target.compactCells = array;
			target.compactSpans = array2;
			target.areaTypes = array3;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00031608 File Offset: 0x0002F808
		public static void MergeVoxelAreaData(VoxelArea source, VoxelArea merge, int voxelWalkableClimb)
		{
			LinkedVoxelSpan[] linkedSpans = source.linkedSpans;
			int num = source.width * source.depth;
			for (int i = 0; i < num; i++)
			{
				int num2 = i;
				if (linkedSpans[num2].bottom != 4294967295U)
				{
					while (num2 != -1)
					{
						merge.AddLinkedSpan(i, linkedSpans[num2].bottom, linkedSpans[num2].top, linkedSpans[num2].area, voxelWalkableClimb);
						num2 = linkedSpans[num2].next;
					}
				}
			}
		}
	}
}
