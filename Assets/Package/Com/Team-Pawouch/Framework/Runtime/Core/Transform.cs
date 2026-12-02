// SPDX-License-Identifier: MIT

using System;
using TPF.Core.Api;
using TPF.Core.Mathematics;
using UnityEngine;
using Quaternion = TPF.Core.Mathematics.Quaternion;

namespace TPF.Core {
	public class Transform : IClass {
		public Guid GUID   { get; }
		public int  Serial { get; }

		public Vector2D Position {
			get {
				if(_transform != null) return new Vector2D(_transform.position.x, _transform.position.y);

				return Vector2D.Zero;
			}
			set {
				if(_transform == null) throw new InvalidOperationException($"Transform has not been attached to {GUID:B}.");

				_transform.position = new Vector3(value.X, value.Y, 0.00f);
			}
		}

		public Quaternion Rotation {
			get {
				if(_transform != null) return new Quaternion(_transform.rotation.x, _transform.rotation.y, _transform.rotation.z, _transform.rotation.w);

				return Quaternion.Identity;
			}
			set {
				if(_transform == null) throw new InvalidOperationException($"Transform has not been attached to {GUID:B}.");

				_transform.rotation = new UnityEngine.Quaternion(value.X, value.Y, value.Z, value.W);
			}
		}

		public Vector2D Scale {
			get {
				if(_transform != null) return new Vector2D(_transform.localScale.x, _transform.localScale.y);

				return Vector2D.Zero;
			}
			set {
				if(_transform == null) throw new InvalidOperationException($"Transform has not been attached to {GUID:B}.");

				_transform.localScale = new Vector3(value.X, value.Y, 0.00f);
			}
		}

		private UnityEngine.Transform? _transform;

		public static Func<Guid, int, Transform> Construction() => (guid, serial) => new Transform(guid, serial);

		private Transform(Guid guid, int serial) {
			GUID   = guid;
			Serial = serial;

			_transform = null;
		}

		public void Construct(params object[] args) { }

		public void Deconstruct() {
			_transform = null;
		}

		public void AttachTransform(UnityEngine.Transform transform) {
			if(_transform != null) throw new InvalidOperationException($"Transform has already been attached to {GUID:B}.");

			_transform = transform ?? throw new ArgumentNullException();
		}
	}
}
