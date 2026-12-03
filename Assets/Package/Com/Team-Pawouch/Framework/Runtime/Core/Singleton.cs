// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TPF.Core.Api;

namespace TPF.Core {
	// public static class Singleton {
	// 	internal static void Initialize() { }
	// 	internal static void Dispose()    { }
	// }

	public static class Singleton<TSingleton> where TSingleton : class, ISingleton {
		public record SingletonReplaceContext(Guid Older, Guid Newer);

		public static TSingleton? ClassInstance { get; private set; }

		public static event Action<TSingleton>? SingletonReplaced;
		public static event Action<TSingleton>? SingletonInitialized;
		public static event Action?             SingletonDisposed;

		private static readonly Dictionary<int, SingletonReplaceContext> _singleton_replacement_record = new();

		public static void Initialize(Func<Guid, int, TSingleton> singleton_constructor, params object[] args) {
			if(ClassInstance != null) throw new InvalidOperationException($"[Singleton] Type of {typeof(TSingleton).FullName} has already been initialized.");

			_singleton_replacement_record.Clear();

			Class<TSingleton>.SetConstructor(singleton_constructor);
			ClassInstance = Class<TSingleton>.Construct(args);

			SingletonInitialized?.Invoke(ClassInstance);
		}

		public static void Simulate(TimeSnapshot time_snapshot) => ClassInstance?.Tick(time_snapshot);

		public static void Dispose() {
			if(ClassInstance == null) throw new InvalidOperationException($"[Singleton] Type of {typeof(TSingleton).FullName} had yet been initialized.");

			Class<TSingleton>.Deconstruct(ClassInstance.GUID);
			ClassInstance = null;

			SingletonDisposed?.Invoke();
		}

		public static void ReplaceConstructor(Func<Guid, int, TSingleton> new_singleton_constructor) => Class<TSingleton>.SetConstructor(new_singleton_constructor);

		public static void ReplaceClassInstance(Func<Guid, int, TSingleton> new_singleton_constructor, params object[] args) {
			Class<TSingleton>.SetConstructor(new_singleton_constructor);

			Guid? old_guid = ClassInstance?.GUID;

			if(old_guid.HasValue) Class<TSingleton>.Deconstruct(old_guid.Value);
			ClassInstance = Class<TSingleton>.Construct(args);

			Guid new_guid = ClassInstance.GUID;

			_singleton_replacement_record.Add(_singleton_replacement_record.Count, new SingletonReplaceContext(old_guid ?? Guid.Empty, new_guid));
			SingletonReplaced?.Invoke(ClassInstance);
		}

		public static void ReplaceClassInstance(params object[] args) {
			Guid? old_guid = ClassInstance?.GUID;
			if(old_guid.HasValue) Class<TSingleton>.Deconstruct(old_guid.Value);
			ClassInstance = Class<TSingleton>.Construct(args);
			Guid new_guid = ClassInstance.GUID;

			_singleton_replacement_record.Add(_singleton_replacement_record.Count, new SingletonReplaceContext(old_guid ?? Guid.Empty, new_guid));
			SingletonReplaced?.Invoke(ClassInstance);
		}
	}
}
