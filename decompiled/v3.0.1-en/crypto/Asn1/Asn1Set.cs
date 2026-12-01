using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200002F RID: 47
	public abstract class Asn1Set : Asn1Object, IEnumerable
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002CA0 File Offset: 0x00000EA0
		protected internal Asn1Set(int capacity)
		{
			this._set = Platform.CreateArrayList(capacity);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002CB4 File Offset: 0x00000EB4
		public static Asn1Set GetInstance(object obj)
		{
			if (obj == null || obj is Asn1Set)
			{
				return (Asn1Set)obj;
			}
			if (obj is Asn1SetParser)
			{
				return Asn1Set.GetInstance(((Asn1SetParser)obj).ToAsn1Object());
			}
			if (obj is byte[])
			{
				try
				{
					return Asn1Set.GetInstance(Asn1Object.FromByteArray((byte[])obj));
				}
				catch (IOException ex)
				{
					throw new ArgumentException("failed to construct set from byte[]: " + ex.Message);
				}
			}
			if (obj is Asn1Encodable)
			{
				Asn1Object asn1Object = ((Asn1Encodable)obj).ToAsn1Object();
				if (asn1Object is Asn1Set)
				{
					return (Asn1Set)asn1Object;
				}
			}
			throw new ArgumentException("Unknown object in GetInstance: " + obj.GetType().FullName, "obj");
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002D94 File Offset: 0x00000F94
		public static Asn1Set GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			Asn1Object @object = obj.GetObject();
			if (explicitly)
			{
				if (!obj.IsExplicit())
				{
					throw new ArgumentException("object implicit - explicit expected.");
				}
				return (Asn1Set)@object;
			}
			else
			{
				if (obj.IsExplicit())
				{
					return new DerSet(@object);
				}
				if (@object is Asn1Set)
				{
					return (Asn1Set)@object;
				}
				if (@object is Asn1Sequence)
				{
					Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
					Asn1Sequence asn1Sequence = (Asn1Sequence)@object;
					IEnumerator enumerator = asn1Sequence.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							object obj2 = enumerator.Current;
							Asn1Encodable asn1Encodable = (Asn1Encodable)obj2;
							asn1EncodableVector.Add(new Asn1Encodable[]
							{
								asn1Encodable
							});
						}
					}
					finally
					{
						IDisposable disposable;
						if ((disposable = (enumerator as IDisposable)) != null)
						{
							disposable.Dispose();
						}
					}
					return new DerSet(asn1EncodableVector, false);
				}
				throw new ArgumentException("Unknown object in GetInstance: " + obj.GetType().FullName, "obj");
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002E94 File Offset: 0x00001094
		public virtual IEnumerator GetEnumerator()
		{
			return this._set.GetEnumerator();
		}

		// Token: 0x17000005 RID: 5
		public virtual Asn1Encodable this[int index]
		{
			get
			{
				return (Asn1Encodable)this._set[index];
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002EB8 File Offset: 0x000010B8
		public virtual int Count
		{
			get
			{
				return this._set.Count;
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002EC8 File Offset: 0x000010C8
		protected override int Asn1GetHashCode()
		{
			int num = this.Count;
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					num *= 17;
					if (obj == null)
					{
						num ^= DerNull.Instance.GetHashCode();
					}
					else
					{
						num ^= obj.GetHashCode();
					}
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
			return num;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002F4C File Offset: 0x0000114C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			Asn1Set asn1Set = asn1Object as Asn1Set;
			if (asn1Set == null)
			{
				return false;
			}
			if (this.Count != asn1Set.Count)
			{
				return false;
			}
			IEnumerator enumerator = this.GetEnumerator();
			IEnumerator enumerator2 = asn1Set.GetEnumerator();
			while (enumerator.MoveNext() && enumerator2.MoveNext())
			{
				Asn1Object asn1Object2 = this.GetCurrent(enumerator).ToAsn1Object();
				Asn1Object obj = this.GetCurrent(enumerator2).ToAsn1Object();
				if (!asn1Object2.Equals(obj))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002FD0 File Offset: 0x000011D0
		private Asn1Encodable GetCurrent(IEnumerator e)
		{
			Asn1Encodable asn1Encodable = (Asn1Encodable)e.Current;
			if (asn1Encodable == null)
			{
				return DerNull.Instance;
			}
			return asn1Encodable;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002FF8 File Offset: 0x000011F8
		protected internal void Sort()
		{
			if (this._set.Count < 2)
			{
				return;
			}
			Asn1Encodable[] array = new Asn1Encodable[this._set.Count];
			byte[][] array2 = new byte[this._set.Count][];
			for (int i = 0; i < this._set.Count; i++)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)this._set[i];
				array[i] = asn1Encodable;
				array2[i] = asn1Encodable.GetEncoded("DER");
			}
			Array.Sort(array2, array, new Asn1Set.DerComparer());
			for (int j = 0; j < this._set.Count; j++)
			{
				this._set[j] = array[j];
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000030B8 File Offset: 0x000012B8
		protected internal void AddObject(Asn1Encodable obj)
		{
			this._set.Add(obj);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000030C8 File Offset: 0x000012C8
		public override string ToString()
		{
			return CollectionUtilities.ToString(this._set);
		}

		// Token: 0x04000101 RID: 257
		private readonly IList _set;

		// Token: 0x02000030 RID: 48
		private class DerComparer : IComparer
		{
			// Token: 0x0600004C RID: 76 RVA: 0x000030E0 File Offset: 0x000012E0
			public int Compare(object x, object y)
			{
				byte[] array = (byte[])x;
				byte[] array2 = (byte[])y;
				int num = Math.Min(array.Length, array2.Length);
				for (int num2 = 0; num2 != num; num2++)
				{
					byte b = array[num2];
					byte b2 = array2[num2];
					if (b != b2)
					{
						return (b >= b2) ? 1 : -1;
					}
				}
				if (array.Length > array2.Length)
				{
					return (!this.AllZeroesFrom(array, num)) ? 1 : 0;
				}
				if (array.Length < array2.Length)
				{
					return (!this.AllZeroesFrom(array2, num)) ? -1 : 0;
				}
				return 0;
			}

			// Token: 0x0600004D RID: 77 RVA: 0x00003180 File Offset: 0x00001380
			private bool AllZeroesFrom(byte[] bs, int pos)
			{
				while (pos < bs.Length)
				{
					if (bs[pos++] != 0)
					{
						return false;
					}
				}
				return true;
			}
		}
	}
}
