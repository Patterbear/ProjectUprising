using System;
using System.IO;

namespace SimpleJSON
{
	// Token: 0x02000006 RID: 6
	public class JSONData : JSONNode
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00003294 File Offset: 0x00001494
		public JSONData(string aData)
		{
			this.m_Data = aData;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000032A4 File Offset: 0x000014A4
		public JSONData(float aData)
		{
			this.AsFloat = aData;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000032B4 File Offset: 0x000014B4
		public JSONData(double aData)
		{
			this.AsDouble = aData;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000032C4 File Offset: 0x000014C4
		public JSONData(bool aData)
		{
			this.AsBool = aData;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000032D4 File Offset: 0x000014D4
		public JSONData(int aData)
		{
			this.AsInt = aData;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000032E4 File Offset: 0x000014E4
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000032EC File Offset: 0x000014EC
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

		// Token: 0x06000053 RID: 83 RVA: 0x000032F8 File Offset: 0x000014F8
		public override string ToString()
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003314 File Offset: 0x00001514
		public override string ToString(string aPrefix)
		{
			return "\"" + JSONNode.Escape(this.m_Data) + "\"";
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003330 File Offset: 0x00001530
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

		// Token: 0x0400000B RID: 11
		private string m_Data;
	}
}
