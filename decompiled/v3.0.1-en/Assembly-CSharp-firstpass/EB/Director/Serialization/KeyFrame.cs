using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB.Director.Serialization
{
	// Token: 0x020003D0 RID: 976
	[Serializable]
	public class KeyFrame
	{
		// Token: 0x060017EE RID: 6126 RVA: 0x00065AEC File Offset: 0x00063CEC
		public KeyFrame Clone()
		{
			return new KeyFrame
			{
				frame = this.frame,
				mode = this.mode,
				data = (byte[])this.data.Clone()
			};
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x00065B30 File Offset: 0x00063D30
		private void AddRange(List<byte> b, byte[] d)
		{
			foreach (byte item in d)
			{
				b.Add(item);
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x00065B60 File Offset: 0x00063D60
		// (set) Token: 0x060017F1 RID: 6129 RVA: 0x00065B80 File Offset: 0x00063D80
		public bool BoolValue
		{
			get
			{
				return this.data.Length > 0 && this.data[0] != 0;
			}
			set
			{
				this.data = new byte[]
				{
					(!value) ? 0 : 1
				};
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x00065BA0 File Offset: 0x00063DA0
		// (set) Token: 0x060017F3 RID: 6131 RVA: 0x00065BBC File Offset: 0x00063DBC
		public byte ByteValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return this.data[0];
				}
				return 0;
			}
			set
			{
				this.data = new byte[]
				{
					value
				};
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x00065BD0 File Offset: 0x00063DD0
		// (set) Token: 0x060017F5 RID: 6133 RVA: 0x00065C00 File Offset: 0x00063E00
		public float FloatValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return BitConverter.ToSingle(this.data, 0);
				}
				return 0f;
			}
			set
			{
				this.data = BitConverter.GetBytes(value);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x00065C10 File Offset: 0x00063E10
		// (set) Token: 0x060017F7 RID: 6135 RVA: 0x00065C44 File Offset: 0x00063E44
		public Vector2 Vector2Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector2(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4));
				}
				return Vector2.zero;
			}
			set
			{
				List<byte> list = new List<byte>(8);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x00065C8C File Offset: 0x00063E8C
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x00065CCC File Offset: 0x00063ECC
		public Vector3 Vector3Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector3(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8));
				}
				return Vector3.zero;
			}
			set
			{
				List<byte> list = new List<byte>(12);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x00065D28 File Offset: 0x00063F28
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x00065D80 File Offset: 0x00063F80
		public Vector4 Vector4Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector4(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return Vector4.zero;
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.AddRange(list, BitConverter.GetBytes(value.w));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x00065DF0 File Offset: 0x00063FF0
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x00065E5C File Offset: 0x0006405C
		public Color ColorValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Color(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return new Color(0f, 0f, 0f, 0f);
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.r));
				this.AddRange(list, BitConverter.GetBytes(value.g));
				this.AddRange(list, BitConverter.GetBytes(value.b));
				this.AddRange(list, BitConverter.GetBytes(value.a));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x00065ECC File Offset: 0x000640CC
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x00065F64 File Offset: 0x00064164
		public QuatPos QuatPosValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					QuatPos result;
					result.quat = new Quaternion(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
					result.pos = new Vector3(BitConverter.ToSingle(this.data, 16), BitConverter.ToSingle(this.data, 20), BitConverter.ToSingle(this.data, 24));
					return result;
				}
				return default(QuatPos);
			}
			set
			{
				List<byte> list = new List<byte>(28);
				this.AddRange(list, BitConverter.GetBytes(value.quat.x));
				this.AddRange(list, BitConverter.GetBytes(value.quat.y));
				this.AddRange(list, BitConverter.GetBytes(value.quat.z));
				this.AddRange(list, BitConverter.GetBytes(value.quat.w));
				this.AddRange(list, BitConverter.GetBytes(value.pos.x));
				this.AddRange(list, BitConverter.GetBytes(value.pos.y));
				this.AddRange(list, BitConverter.GetBytes(value.pos.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x00066030 File Offset: 0x00064230
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x00066064 File Offset: 0x00064264
		public string StringValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return KeyFrame._encoding.GetString(this.data);
				}
				return string.Empty;
			}
			set
			{
				this.data = KeyFrame._encoding.GetBytes(value);
			}
		}

		// Token: 0x04000F81 RID: 3969
		public int frame;

		// Token: 0x04000F82 RID: 3970
		public BlendMode mode = BlendMode.Linear;

		// Token: 0x04000F83 RID: 3971
		public byte[] data = new byte[0];

		// Token: 0x04000F84 RID: 3972
		private static Encoding _encoding = new UTF8Encoding();
	}
}
