using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200059D RID: 1437
	public class ResourcesStatus
	{
		// Token: 0x060027BC RID: 10172 RVA: 0x000A1B74 File Offset: 0x0009FD74
		public ResourcesStatus(Hashtable data = null)
		{
			this.Types = new List<ResourcesType>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					string name = ((DictionaryEntry)obj).Key.ToString();
					Hashtable resData = Dot.Object(name, data, null);
					this.Types.Add(new ResourcesType(name, resData));
				}
			}
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x000A1C1C File Offset: 0x0009FE1C
		public bool Update()
		{
			bool result = false;
			for (int i = 0; i < this.Types.Count; i++)
			{
				if (this.Types[i].IsReportedAmountOutOfDate())
				{
					this.Types[i].UpdateReportedAmount();
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x000A1C74 File Offset: 0x0009FE74
		public ResourcesType GetResource(string typeName)
		{
			foreach (ResourcesType resourcesType in this.Types)
			{
				if (resourcesType.Name == typeName)
				{
					return resourcesType;
				}
			}
			return null;
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x000A1CF0 File Offset: 0x0009FEF0
		public long GetAmount(string typeName)
		{
			ResourcesType resource = this.GetResource(typeName);
			if (resource != null)
			{
				return resource.Amount;
			}
			return 0L;
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x000A1D14 File Offset: 0x0009FF14
		// (set) Token: 0x060027C1 RID: 10177 RVA: 0x000A1D1C File Offset: 0x0009FF1C
		public List<ResourcesType> Types { get; private set; }
	}
}
