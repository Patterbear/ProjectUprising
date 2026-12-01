using System;
using System.IO;

namespace Kabam.SimpleJSON
{
	// Token: 0x020006CC RID: 1740
	public class JSONData : JSONNode
	{
		// Token: 0x0600306F RID: 12399 RVA: 0x000CD22C File Offset: 0x000CB42C
		public JSONData(string aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x000CD23C File Offset: 0x000CB43C
		public JSONData(float aData)
		{
			this.AsFloat = aData;
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x000CD24C File Offset: 0x000CB44C
		public JSONData(double aData)
		{
			this.AsDouble = aData;
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x000CD25C File Offset: 0x000CB45C
		public JSONData(bool aData)
		{
			this.AsBool = aData;
		}

		// Token: 0x06003073 RID: 12403 RVA: 0x000CD26C File Offset: 0x000CB46C
		public JSONData(int aData)
		{
			this.AsInt = aData;
		}

		// Token: 0x06003074 RID: 12404 RVA: 0x000CD27C File Offset: 0x000CB47C
		public JSONData(long aData)
		{
			this.AsLong = aData;
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x000CD28C File Offset: 0x000CB48C
		// (set) Token: 0x06003076 RID: 12406 RVA: 0x000CD294 File Offset: 0x000CB494
		public override string Value
		{
			get
			{
				return this.m_Data;
			}
			set
			{
				this.m_Data = value;
			}
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x000CD2A0 File Offset: 0x000CB4A0
		public override string ToString()
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x000CD2BC File Offset: 0x000CB4BC
		public override string ToString(string aPrefix)
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x000CD2D8 File Offset: 0x000CB4D8
		public override void Serialize(BinaryWriter aWriter)
		{
			JSONData jsondata = new JSONData(string.Empty);
			jsondata.AsInt = this.AsInt;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(4);
				aWriter.Write(this.AsInt);
				return;
			}
			jsondata.AsLong = this.AsLong;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(8);
				aWriter.Write(this.AsLong);
				return;
			}
			jsondata.AsFloat = this.AsFloat;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(7);
				aWriter.Write(this.AsFloat);
				return;
			}
			jsondata.AsDouble = this.AsDouble;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(5);
				aWriter.Write(this.AsDouble);
				return;
			}
			jsondata.AsBool = this.AsBool;
			if (jsondata.m_Data == this.m_Data)
			{
				aWriter.Write(6);
				aWriter.Write(this.AsBool);
				return;
			}
			aWriter.Write(3);
			aWriter.Write(this.m_Data);
		}

		// Token: 0x04001EC2 RID: 7874
		private string m_Data;
	}
}
