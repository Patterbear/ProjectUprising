using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020007DD RID: 2013
	public abstract class SparxAPI
	{
		// Token: 0x06003A28 RID: 14888 RVA: 0x00146C60 File Offset: 0x00144E60
		public static eResponseCode CheckError(string err)
		{
			if (err == null)
			{
				return eResponseCode.Success;
			}
			int result = -1;
			if (int.TryParse(err, out result))
			{
				return (eResponseCode)result;
			}
			return eResponseCode.Unknown;
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06003A29 RID: 14889 RVA: 0x00146C88 File Offset: 0x00144E88
		public static bool IsWaitingForServer
		{
			get
			{
				return SparxAPI._numLoadingSpinners > 0;
			}
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x00146C94 File Offset: 0x00144E94
		public static void ShowLoadingSpinner()
		{
			if (SparxAPI._spinnerWindow == null)
			{
				string resourcePath = "UIPrefabs/GlobalUI_Elements/UI_LoadingSpinner";
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace(resourcePath, UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
				if (gameObject == null)
				{
					return;
				}
				SparxAPI._spinnerWindow = gameObject.GetComponent<UILoadingSpinner>();
			}
			else
			{
				SparxAPI._spinnerWindow.Open();
			}
			SparxAPI._numLoadingSpinners++;
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x00146D00 File Offset: 0x00144F00
		public static void HideLoadingSpinner()
		{
			if (SparxAPI._numLoadingSpinners > 0)
			{
				SparxAPI._numLoadingSpinners--;
			}
			if (SparxAPI._numLoadingSpinners == 0 && SparxAPI._spinnerWindow != null)
			{
				SparxAPI._spinnerWindow.Close();
				SparxAPI._spinnerWindow = null;
			}
		}

		// Token: 0x06003A2C RID: 14892 RVA: 0x00146D50 File Offset: 0x00144F50
		protected void ProcessRequest(EndPoint api, Request request, Action<eResponseCode, Hashtable> callback)
		{
			api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(eResponseCode.Success, result.hashtable);
				}
				else
				{
					callback(SparxAPI.CheckError(result.error.ToString()), null);
				}
			});
		}

		// Token: 0x040043C2 RID: 17346
		private static int _numLoadingSpinners;

		// Token: 0x040043C3 RID: 17347
		private static UILoadingSpinner _spinnerWindow;
	}
}
