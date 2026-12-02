// SPDX-License-Identifier: MIT

using System;

namespace TPF.Core.Mathematics {
	[Serializable]
	public readonly record struct Vector2D(float X, float Y) {
		public float Length => MathF.Sqrt(X * X + Y * Y);

		public bool IsZero() => this == Zero;

		public static Vector2D Zero => new(0.00f, 0.00f);

		public static float LengthOf(Vector2D vector) => vector.Length;

		public static Vector2D Normalize(Vector2D vector) {
			if(vector.IsZero()) return Zero;

			float normalized_vector_x = vector.X == 0? 0 : vector.X / vector.Length;
			float normalized_vector_y = vector.Y == 0? 0 : vector.Y / vector.Length;

			return vector with {
				X = normalized_vector_x,
				Y = normalized_vector_y
			};
		}

		public static Vector2D operator +(Vector2D left,   Vector2D right) => new(left.X + right.X, left.Y + right.Y);
		public static Vector2D operator -(Vector2D left,   Vector2D right) => new(left.X - right.X, left.Y - right.Y);
		public static Vector2D operator *(Vector2D vector, float    scale) => new(vector.X * scale, vector.Y * scale);
		public static float operator *(Vector2D    left,   Vector2D right) => left.X * right.X + left.Y * right.Y;
		public static Vector2D operator /(Vector2D vector, float    scale) => new(vector.X / scale, vector.Y / scale);
	}
}
