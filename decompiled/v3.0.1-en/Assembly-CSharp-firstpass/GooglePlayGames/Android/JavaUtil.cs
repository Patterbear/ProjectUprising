using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006BF RID: 1727
	internal class JavaUtil
	{
		// Token: 0x06002FF9 RID: 12281 RVA: 0x000CB060 File Offset: 0x000C9260
		public static AndroidJavaClass GetGmsClass(string className)
		{
			return JavaUtil.GetClass("com.google.android.gms." + className);
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x000CB074 File Offset: 0x000C9274
		public static AndroidJavaClass GetClass(string className)
		{
			if (JavaUtil.mClassDict.ContainsKey(className))
			{
				return JavaUtil.mClassDict[className];
			}
			AndroidJavaClass result;
			try
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass(className);
				JavaUtil.mClassDict[className] = androidJavaClass;
				result = androidJavaClass;
			}
			catch (Exception ex)
			{
				GooglePlayGames.OurUtils.Logger.e("JavaUtil failed to load Java class: " + className);
				throw ex;
			}
			return result;
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x000CB0F4 File Offset: 0x000C92F4
		public static AndroidJavaObject GetGmsField(string className, string fieldName)
		{
			string key = className + "/" + fieldName;
			if (JavaUtil.mFieldDict.ContainsKey(key))
			{
				return JavaUtil.mFieldDict[key];
			}
			AndroidJavaClass gmsClass = JavaUtil.GetGmsClass(className);
			AndroidJavaObject @static = gmsClass.GetStatic<AndroidJavaObject>(fieldName);
			JavaUtil.mFieldDict[key] = @static;
			return @static;
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x000CB148 File Offset: 0x000C9348
		public static int GetStatusCode(AndroidJavaObject result)
		{
			if (result == null)
			{
				return -1;
			}
			AndroidJavaObject androidJavaObject = result.Call<AndroidJavaObject>("getStatus", new object[0]);
			return androidJavaObject.Call<int>("getStatusCode", new object[0]);
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x000CB180 File Offset: 0x000C9380
		public static AndroidJavaObject CallNullSafeObjectMethod(AndroidJavaObject target, string methodName, params object[] args)
		{
			AndroidJavaObject result;
			try
			{
				result = target.Call<AndroidJavaObject>(methodName, args);
			}
			catch (Exception ex)
			{
				if (ex.Message.Contains("null"))
				{
					result = null;
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.w("CallObjectMethod exception: " + ex);
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x000CB1F8 File Offset: 0x000C93F8
		public static byte[] ConvertByteArray(AndroidJavaObject byteArrayObj)
		{
			Debug.Log("ConvertByteArray.");
			if (byteArrayObj == null || byteArrayObj.GetRawObject().ToInt32() == 0)
			{
				return null;
			}
			return AndroidJNIHelper.ConvertFromJNIArray<byte[]>(byteArrayObj.GetRawObject());
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x000CB238 File Offset: 0x000C9438
		public static int GetAndroidParticipantResult(MatchOutcome.ParticipantResult result)
		{
			switch (result)
			{
			case MatchOutcome.ParticipantResult.None:
				return 3;
			case MatchOutcome.ParticipantResult.Win:
				return 0;
			case MatchOutcome.ParticipantResult.Loss:
				return 1;
			case MatchOutcome.ParticipantResult.Tie:
				return 2;
			default:
				return -1;
			}
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x000CB26C File Offset: 0x000C946C
		public static TurnBasedMatch.MatchStatus ConvertMatchStatus(int code)
		{
			switch (code)
			{
			case 0:
				return TurnBasedMatch.MatchStatus.AutoMatching;
			case 1:
				return TurnBasedMatch.MatchStatus.Active;
			case 2:
				return TurnBasedMatch.MatchStatus.Complete;
			case 3:
				return TurnBasedMatch.MatchStatus.Expired;
			case 4:
				return TurnBasedMatch.MatchStatus.Cancelled;
			default:
				GooglePlayGames.OurUtils.Logger.e("Unknown match status code: " + code);
				return TurnBasedMatch.MatchStatus.Unknown;
			}
		}

		// Token: 0x06003001 RID: 12289 RVA: 0x000CB2BC File Offset: 0x000C94BC
		public static TurnBasedMatch.MatchTurnStatus ConvertTurnStatus(int code)
		{
			switch (code)
			{
			case 0:
				return TurnBasedMatch.MatchTurnStatus.Invited;
			case 1:
				return TurnBasedMatch.MatchTurnStatus.MyTurn;
			case 2:
				return TurnBasedMatch.MatchTurnStatus.TheirTurn;
			case 3:
				return TurnBasedMatch.MatchTurnStatus.Complete;
			default:
				GooglePlayGames.OurUtils.Logger.e("Unknown match turn status: " + code);
				return TurnBasedMatch.MatchTurnStatus.Unknown;
			}
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x000CB304 File Offset: 0x000C9504
		public static Participant ConvertParticipant(AndroidJavaObject participant)
		{
			string displayName = participant.Call<string>("getDisplayName", new object[0]);
			string participantId = participant.Call<string>("getParticipantId", new object[0]);
			Player player = null;
			bool connectedToRoom = participant.Call<bool>("isConnectedToRoom", new object[0]);
			Participant.ParticipantStatus status;
			switch (participant.Call<int>("getStatus", new object[0]))
			{
			case 0:
				status = Participant.ParticipantStatus.NotInvitedYet;
				break;
			case 1:
				status = Participant.ParticipantStatus.Invited;
				break;
			case 2:
				status = Participant.ParticipantStatus.Joined;
				break;
			case 3:
				status = Participant.ParticipantStatus.Declined;
				break;
			case 4:
				status = Participant.ParticipantStatus.Left;
				break;
			case 5:
				status = Participant.ParticipantStatus.Finished;
				break;
			case 6:
				status = Participant.ParticipantStatus.Unresponsive;
				break;
			default:
				status = Participant.ParticipantStatus.Unknown;
				break;
			}
			AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(participant, "getPlayer", new object[0]);
			if (androidJavaObject != null)
			{
				player = new Player(androidJavaObject.Call<string>("getDisplayName", new object[0]), androidJavaObject.Call<string>("getPlayerId", new object[0]));
				androidJavaObject.Dispose();
			}
			return new Participant(displayName, participantId, status, player, connectedToRoom);
		}

		// Token: 0x06003003 RID: 12291 RVA: 0x000CB41C File Offset: 0x000C961C
		public static TurnBasedMatch ConvertMatch(string playerId, AndroidJavaObject matchObj)
		{
			List<AndroidJavaObject> list = new List<AndroidJavaObject>();
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.ConvertMatch, playerId=" + playerId);
			List<Participant> list2 = new List<Participant>();
			string matchId = matchObj.Call<string>("getMatchId", new object[0]);
			AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(matchObj, "getData", new object[0]);
			list.Add(androidJavaObject);
			byte[] data = JavaUtil.ConvertByteArray(androidJavaObject);
			bool canRematch = matchObj.Call<bool>("canRematch", new object[0]);
			int availableAutomatchSlots = matchObj.Call<int>("getAvailableAutoMatchSlots", new object[0]);
			string selfParticipantId = matchObj.Call<string>("getParticipantId", new object[]
			{
				playerId
			});
			AndroidJavaObject androidJavaObject2 = matchObj.Call<AndroidJavaObject>("getParticipantIds", new object[0]);
			list.Add(androidJavaObject2);
			int num = androidJavaObject2.Call<int>("size", new object[0]);
			for (int i = 0; i < num; i++)
			{
				string text = androidJavaObject2.Call<string>("get", new object[]
				{
					i
				});
				AndroidJavaObject androidJavaObject3 = matchObj.Call<AndroidJavaObject>("getParticipant", new object[]
				{
					text
				});
				list.Add(androidJavaObject3);
				Participant item = JavaUtil.ConvertParticipant(androidJavaObject3);
				list2.Add(item);
			}
			string pendingParticipantId = matchObj.Call<string>("getPendingParticipantId", new object[0]);
			TurnBasedMatch.MatchTurnStatus turnStatus = JavaUtil.ConvertTurnStatus(matchObj.Call<int>("getTurnStatus", new object[0]));
			TurnBasedMatch.MatchStatus matchStatus = JavaUtil.ConvertMatchStatus(matchObj.Call<int>("getStatus", new object[0]));
			int variant = matchObj.Call<int>("getVariant", new object[0]);
			foreach (AndroidJavaObject androidJavaObject4 in list)
			{
				if (androidJavaObject4 != null)
				{
					androidJavaObject4.Dispose();
				}
			}
			list2.Sort();
			return new TurnBasedMatch(matchId, data, canRematch, selfParticipantId, list2, availableAutomatchSlots, pendingParticipantId, turnStatus, matchStatus, variant);
		}

		// Token: 0x04001E99 RID: 7833
		private static Dictionary<string, AndroidJavaClass> mClassDict = new Dictionary<string, AndroidJavaClass>();

		// Token: 0x04001E9A RID: 7834
		private static Dictionary<string, AndroidJavaObject> mFieldDict = new Dictionary<string, AndroidJavaObject>();
	}
}
