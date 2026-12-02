// SPDX-License-Identifier: MIT

using System;
using UnityEngine;

namespace TPF.Core.Utils {
	public static class Debugger {
		[HideInCallstack]
		public static void Log(LogType type, object message) {
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_6000_5_OR_NEWER
			string colorized_log_time  = Colorize(Color.gray4, $"{DateTime.UtcNow:HH:mm:ss.fff}");
			string colorized_log_level = Level(type);

			string colorized_log_message = $"{colorized_log_time} {colorized_log_level} {message}";

			Debug.unityLogger.Log(type, colorized_log_message);
#endif
		}

		[HideInCallstack] public static void LogInfo(object message) => Log(LogType.Log, message);

		[HideInCallstack] public static void LogWarning(object message) => Log(LogType.Warning, message);

		[HideInCallstack] public static void LogError(object message) => Log(LogType.Error, message);

		[HideInCallstack] public static void LogException(Exception exception) => Log(LogType.Exception, exception);

		[HideInCallstack]
		public static void LogAssert(bool condition, object message) {
			if(!condition) Log(LogType.Assert, message);
		}

		private static string Level(LogType type) => type switch {
			LogType.Error     => Colorize(Color.crimson,    "[ERROR]"),
			LogType.Assert    => Colorize(Color.softRed,    "[ASSERT]"),
			LogType.Warning   => Colorize(Color.softYellow, "[WARN]"),
			LogType.Log       => Colorize(Color.softBlue,   "[INFO]"),
			LogType.Exception => Colorize(Color.deepPink,   "[EXCEPTION]"),
			_                 => Colorize(Color.gray6,      "[UNKNOWN]")
		};

		private static string Colorize(Color color, string raw_string) => $"<color=#{ColorUtility.ToHtmlStringRGBA(color)}>{raw_string}</color>";
	}
}
