using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000472 RID: 1138
	public class BenchmarkAPI
	{
		// Token: 0x06001B72 RID: 7026 RVA: 0x0007625C File Offset: 0x0007445C
		public BenchmarkAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x0007626C File Offset: 0x0007446C
		public void ReportPerformanceMetrics(Hashtable performance, Action<string, object> callback = null)
		{
			Request request = this._api.Post("/benchmark/performance");
			foreach (object obj in performance)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log(dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value, new object[0]);
				request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
			this._api.Service(request, delegate(Response res)
			{
				if (callback != null)
				{
					if (res.sucessful)
					{
						callback(null, res.result);
					}
					else
					{
						callback(res.localizedError, null);
					}
				}
			});
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x0007634C File Offset: 0x0007454C
		public void ReportProcesses(Hashtable process, Action<string, object> callback = null)
		{
			Request request = this._api.Post("/benchmark/processes");
			foreach (object obj in process)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log(dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value, new object[0]);
				request.AddData(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
			this._api.Service(request, delegate(Response res)
			{
				if (callback != null)
				{
					if (res.sucessful)
					{
						callback(null, res.result);
					}
					else
					{
						callback(res.localizedError, null);
					}
				}
			});
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x0007642C File Offset: 0x0007462C
		public void ReportLoadtimeMetrics(Hashtable loadtime)
		{
			Telemetry.Event("benchmark_loadtimes/loadtimes", 1, loadtime);
		}

		// Token: 0x040012A4 RID: 4772
		private EndPoint _api;
	}
}
