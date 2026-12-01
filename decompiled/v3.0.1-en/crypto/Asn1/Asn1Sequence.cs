using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200002D RID: 45
	public abstract class Asn1Sequence : Asn1Object, IEnumerable
	{
		// Token: 0x06000034 RID: 52 RVA: 0x0000299C File Offset: 0x00000B9C
		protected internal Asn1Sequence(int capacity)
		{
			this.seq = Platform.CreateArrayList(capacity);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000029B0 File Offset: 0x00000BB0
		public static Asn1Sequence GetInstance(object obj)
		{
			if (obj == null || obj is Asn1Sequence)
			{
				return (Asn1Sequence)obj;
			}
			if (obj is Asn1SequenceParser)
			{
				return Asn1Sequence.GetInstance(((Asn1SequenceParser)obj).ToAsn1Object());
			}
			if (obj is byte[])
			{
				try
				{
					return Asn1Sequence.GetInstance(Asn1Object.FromByteArray((byte[])obj));
				}
				catch (IOException ex)
				{
					throw new ArgumentException("failed to construct sequence from byte[]: " + ex.Message);
				}
			}
			if (obj is Asn1Encodable)
			{
				Asn1Object asn1Object = ((Asn1Encodable)obj).ToAsn1Object();
				if (asn1Object is Asn1Sequence)
				{
					return (Asn1Sequence)asn1Object;
				}
			}
			throw new ArgumentException("Unknown object in GetInstance: " + obj.GetType().FullName, "obj");
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A90 File Offset: 0x00000C90
		public static Asn1Sequence GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			Asn1Object @object = obj.GetObject();
			if (explicitly)
			{
				if (!obj.IsExplicit())
				{
					throw new ArgumentException("object implicit - explicit expected.");
				}
				return (Asn1Sequence)@object;
			}
			else if (obj.IsExplicit())
			{
				if (obj is BerTaggedObject)
				{
					return new BerSequence(@object);
				}
				return new DerSequence(@object);
			}
			else
			{
				if (@object is Asn1Sequence)
				{
					return (Asn1Sequence)@object;
				}
				throw new ArgumentException("Unknown object in GetInstance: " + obj.GetType().FullName, "obj");
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002B1C File Offset: 0x00000D1C
		public virtual IEnumerator GetEnumerator()
		{
			return this.seq.GetEnumerator();
		}

		// Token: 0x17000003 RID: 3
		public virtual Asn1Encodable this[int index]
		{
			get
			{
				return (Asn1Encodable)this.seq[index];
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002B40 File Offset: 0x00000D40
		public virtual int Count
		{
			get
			{
				return this.seq.Count;
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002B50 File Offset: 0x00000D50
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

		// Token: 0x0600003B RID: 59 RVA: 0x00002BD4 File Offset: 0x00000DD4
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			Asn1Sequence asn1Sequence = asn1Object as Asn1Sequence;
			if (asn1Sequence == null)
			{
				return false;
			}
			if (this.Count != asn1Sequence.Count)
			{
				return false;
			}
			IEnumerator enumerator = this.GetEnumerator();
			IEnumerator enumerator2 = asn1Sequence.GetEnumerator();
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

		// Token: 0x0600003C RID: 60 RVA: 0x00002C58 File Offset: 0x00000E58
		private Asn1Encodable GetCurrent(IEnumerator e)
		{
			Asn1Encodable asn1Encodable = (Asn1Encodable)e.Current;
			if (asn1Encodable == null)
			{
				return DerNull.Instance;
			}
			return asn1Encodable;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002C80 File Offset: 0x00000E80
		protected internal void AddObject(Asn1Encodable obj)
		{
			this.seq.Add(obj);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002C90 File Offset: 0x00000E90
		public override string ToString()
		{
			return CollectionUtilities.ToString(this.seq);
		}

		// Token: 0x04000100 RID: 256
		private readonly IList seq;
	}
}
