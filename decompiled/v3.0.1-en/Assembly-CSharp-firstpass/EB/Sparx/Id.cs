using System;

namespace EB.Sparx
{
	// Token: 0x020005FA RID: 1530
	public class Id
	{
		// Token: 0x06002A83 RID: 10883 RVA: 0x000ABC48 File Offset: 0x000A9E48
		public Id()
		{
			this._value = 0L;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x000ABC58 File Offset: 0x000A9E58
		public Id(object value)
		{
			string s = (value == null) ? string.Empty : value.ToString();
			if (!long.TryParse(s, out this._value))
			{
				this._value = 0L;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06002A86 RID: 10886 RVA: 0x000ABCCC File Offset: 0x000A9ECC
		public long Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002A87 RID: 10887 RVA: 0x000ABCD4 File Offset: 0x000A9ED4
		public bool Valid
		{
			get
			{
				return this._value != 0L;
			}
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x000ABCE4 File Offset: 0x000A9EE4
		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				Id id = new Id(obj);
				return id._value == this._value;
			}
			return false;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x000ABD10 File Offset: 0x000A9F10
		public override int GetHashCode()
		{
			return Hash.StringHash(this.ToString());
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000ABD20 File Offset: 0x000A9F20
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000ABD30 File Offset: 0x000A9F30
		public static bool operator ==(Id a, Id b)
		{
			Id id = a ?? Id.Null;
			Id id2 = b ?? Id.Null;
			return id._value == id2._value;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000ABD68 File Offset: 0x000A9F68
		public static bool operator !=(Id a, Id b)
		{
			return !(a == b);
		}

		// Token: 0x040019CB RID: 6603
		public static Id Null = new Id(0);

		// Token: 0x040019CC RID: 6604
		public static Id Offline = new Id(-1);

		// Token: 0x040019CD RID: 6605
		private long _value;
	}
}
