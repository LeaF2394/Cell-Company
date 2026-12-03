// SPDX-License-Identifier: MIT

using System;
using TPF.Core.Api;
using TPF.Core.Mathematics;
using UnityEngine;

namespace TPF.Core {
	public sealed class Physics : IClass {
		public Guid GUID   { get; }
		public int  Serial { get; }

		public Vector2D Velocity {
			get {
				if(_rigidbody == null) return Vector2D.Zero;

				return new Vector2D(_rigidbody.linearVelocityX, _rigidbody.linearVelocityY);
			}
			set {
				if(_rigidbody == null) throw new InvalidOperationException($"Rigidbody has not been attached to {GUID:B}.");

				_rigidbody.linearVelocity = new Vector2(value.X, value.Y);
			}
		}

		public float Gravity {
			get {
				if(_rigidbody == null) return 0.00f;

				return _rigidbody.gravityScale * 9.81f;
			}
			set {
				if(_rigidbody == null) throw new InvalidOperationException($"Rigidbody has not been attached to {GUID:B}.");

				_rigidbody.gravityScale = value / 9.81f;
			}
		}

		private Rigidbody2D? _rigidbody;

		public static Func<Guid, int, Physics> Construction() => (guid, serial) => new Physics(guid, serial);

		private Physics(Guid guid, int serial) {
			GUID       = guid;
			Serial     = serial;
			_rigidbody = null;
		}

		public void Construct(params object[] args) { }
		public void Deconstruct()                   => _rigidbody = null;

		public void AttachRigidbody2D(Rigidbody2D rigidbody) {
			if(_rigidbody != null) throw new InvalidOperationException($"Rigidbody is already attached to {GUID:B}.");

			_rigidbody = rigidbody? rigidbody : throw new ArgumentNullException();
		}

		public void AddForce(Vector2D force) {
			if(_rigidbody == null) throw new InvalidOperationException($"Rigidbody has not been attached to {GUID:B}.");

			_rigidbody.AddForce(new Vector2(force.X, force.Y));
		}

		public void AddImpulse(Vector2D force) {
			if(_rigidbody == null) throw new InvalidOperationException($"Rigidbody has not been attached to {GUID:B}.");

			_rigidbody.AddForce(new Vector2(force.X, force.Y), ForceMode2D.Impulse);
		}
	}
}
