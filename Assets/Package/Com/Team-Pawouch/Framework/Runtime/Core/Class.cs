// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using TPF.Core.Api;

namespace TPF.Core {
	public static class Class {
		private static int  _class_serial_counter;
		private static bool _is_class_initialized;

		public static void Initialize() {
			if(_is_class_initialized) throw new InvalidOperationException("[Class] has already been initialized.");

			_class_serial_counter = 0;
			_is_class_initialized = true;
		}

		public static void Dispose() {
			if(!_is_class_initialized) throw new InvalidOperationException("[Class] had yet been initialized.");

			_class_serial_counter = 0;
			_is_class_initialized = false;
		}

		internal static int IncrementClassSerialCounterInternal() {
			if(!_is_class_initialized) throw new InvalidOperationException("[Class] had yet been initialized.");

			return _class_serial_counter++;
		}
	}

	public static class Class<TClass> where TClass : class, IClass {
		private static readonly Dictionary<Guid, TClass> _class_instances_by_guid       = new();
		private static readonly Dictionary<int, Guid>    _class_instance_guid_by_serial = new();

		private static Func<Guid, int, TClass>? _constructor;

		public static void SetConstructor(Func<Guid, int, TClass> constructor) => _constructor = constructor;

		public static TClass Construct(params object[] args) {
			Func<Guid, int, TClass> constructor_of_t_typed_class = _constructor ?? throw new InvalidOperationException($"[Class] Cannot find constructor of [{typeof(TClass).FullName}]");

			Guid guid_for_t_typed_class      = Guid.NewGuid();
			int  serial_id_for_t_typed_class = Class.IncrementClassSerialCounterInternal();

			TClass t_typed_class = constructor_of_t_typed_class(guid_for_t_typed_class, serial_id_for_t_typed_class) ?? throw new InvalidOperationException($"[Class] constructor of [{typeof(TClass).FullName}] returned null.");
			t_typed_class.Construct(args);

			_class_instances_by_guid.Add(guid_for_t_typed_class, t_typed_class);
			_class_instance_guid_by_serial.Add(serial_id_for_t_typed_class, guid_for_t_typed_class);

			return t_typed_class;
		}

		public static void Deconstruct(Guid guid) {
			int serial_of_t_typed_class = _class_instances_by_guid[guid].Serial;

			_class_instances_by_guid[guid].Deconstruct();
			_class_instances_by_guid.Remove(guid);
			_class_instance_guid_by_serial.Remove(serial_of_t_typed_class);
		}

		public static void Deconstruct(int serial) => Deconstruct(_class_instance_guid_by_serial[serial]);

		public static TClass FindByClassGUID(Guid  guid)   => _class_instances_by_guid[guid];
		public static TClass FindByClassSerial(int serial) => FindByClassGUID(_class_instance_guid_by_serial[serial]);
	}
}
