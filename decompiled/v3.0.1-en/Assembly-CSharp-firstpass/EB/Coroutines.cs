using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000346 RID: 838
	public class Coroutines
	{
		// Token: 0x0600146D RID: 5229 RVA: 0x00053FD8 File Offset: 0x000521D8
		public static void Stop(Coroutine coroutine)
		{
			Coroutines._this.StopCoroutine(coroutine);
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00053FE8 File Offset: 0x000521E8
		public static void Stop(IEnumerator function)
		{
			Coroutines._this.StopCoroutine(function);
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00053FF8 File Offset: 0x000521F8
		public static Coroutine Run(IEnumerator function)
		{
			if (Coroutines._this == null)
			{
				GameObject gameObject = new GameObject("COROUTINES");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				Coroutines._this = gameObject.AddComponent<CoreCoroutines>();
			}
			return Coroutines._this.StartCoroutine(function);
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00054044 File Offset: 0x00052244
		public static Coroutine RunEditor(IEnumerator function)
		{
			if (Coroutines._this == null)
			{
				Coroutines._this = new GameObject("COROUTINES")
				{
					hideFlags = HideFlags.HideAndDontSave
				}.AddComponent<CoreCoroutines>();
			}
			return Coroutines._this.StartCoroutine(function);
		}

		// Token: 0x06001471 RID: 5233 RVA: 0x0005408C File Offset: 0x0005228C
		public static object SetUpdate(Action cb)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetUpdate(intervalHandle, cb));
			return intervalHandle;
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x000540B0 File Offset: 0x000522B0
		public static void ClearUpdate(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x000540D0 File Offset: 0x000522D0
		public static object SetInterval(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetInterval(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x000540F4 File Offset: 0x000522F4
		public static void ClearInterval(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x06001475 RID: 5237 RVA: 0x00054114 File Offset: 0x00052314
		private static IEnumerator _SetUpdate(Coroutines.IntervalHandle handle, Action cb)
		{
			while (handle.Running)
			{
				cb();
				yield return 1;
			}
			yield break;
			yield break;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00054144 File Offset: 0x00052344
		private static IEnumerator _SetInterval(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			for (;;)
			{
				float end = Time.realtimeSinceStartup + seconds;
				while (Time.realtimeSinceStartup < end)
				{
					yield return 1;
				}
				if (!handle.Running)
				{
					break;
				}
				cb();
			}
			yield break;
			yield break;
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00054184 File Offset: 0x00052384
		public static object SetTimeout(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			intervalHandle.Couroutine = Coroutines.Run(Coroutines._SetTimeout(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x000541AC File Offset: 0x000523AC
		public static void ClearTimeout(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x000541CC File Offset: 0x000523CC
		private static IEnumerator _SetTimeout(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			yield return new WaitForSeconds(seconds);
			if (handle.Running)
			{
				cb();
			}
			yield break;
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0005420C File Offset: 0x0005240C
		public static Coroutine WaitFrames(int numFrames, Action cb)
		{
			return Coroutines.Run(Coroutines._WaitFrames(numFrames, cb));
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0005421C File Offset: 0x0005241C
		private static IEnumerator _WaitFrames(int numFrames, Action cb)
		{
			while (numFrames > 0)
			{
				numFrames--;
				yield return 1;
			}
			cb();
			yield break;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0005424C File Offset: 0x0005244C
		public static Coroutine NextFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._NextFrame(cb));
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0005425C File Offset: 0x0005245C
		private static IEnumerator _NextFrame(Action cb)
		{
			yield return 1;
			cb();
			yield break;
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x00054280 File Offset: 0x00052480
		public static Coroutine EndOfFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._EndOfFrame(cb));
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x00054290 File Offset: 0x00052490
		private static IEnumerator _EndOfFrame(Action cb)
		{
			yield return new WaitForEndOfFrame();
			cb();
			yield break;
		}

		// Token: 0x04000D86 RID: 3462
		private static CoreCoroutines _this;

		// Token: 0x02000347 RID: 839
		private class IntervalHandle
		{
			// Token: 0x04000D87 RID: 3463
			public bool Running = true;

			// Token: 0x04000D88 RID: 3464
			public Coroutine Couroutine;
		}
	}
}
