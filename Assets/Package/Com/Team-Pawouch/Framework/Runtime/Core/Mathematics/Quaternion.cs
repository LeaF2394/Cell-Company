// SPDX-License-Identifier: MIT

using System;

namespace TPF.Core.Mathematics {
	[Serializable]
	public readonly record struct Quaternion(float X, float Y, float Z, float W) {
		public float Length => MathF.Sqrt(X * X + Y * Y + Z * Z + W * W);

		public bool IsZero() => this == Zero;

		public static Quaternion Zero     => new(0.00f, 0.00f, 0.00f, 0.00f);
		public static Quaternion Identity => new(0.00f, 0.00f, 0.00f, 1.00f);

		public static float LengthOf(Quaternion quaternion) => quaternion.Length;

		public static Quaternion Normalize(Quaternion quaternion) {
			if(quaternion.IsZero()) return Zero;

			float normalized_quaternion_x = quaternion.X == 0? 0 : quaternion.X / quaternion.Length;
			float normalized_quaternion_y = quaternion.Y == 0? 0 : quaternion.Y / quaternion.Length;
			float normalized_quaternion_z = quaternion.Z == 0? 0 : quaternion.Z / quaternion.Length;
			float normalized_quaternion_w = quaternion.W == 0? 0 : quaternion.W / quaternion.Length;

			return quaternion with {
				X = normalized_quaternion_x,
				Y = normalized_quaternion_y,
				Z = normalized_quaternion_z,
				W = normalized_quaternion_w
			};
		}

		public static Quaternion Conjugate(Quaternion quaternion) => quaternion with {
			X = -quaternion.X,
			Y = -quaternion.Y,
			Z = -quaternion.Z
		};

		public static Quaternion Multiply(Quaternion left, Quaternion right) => new(
			left.W * right.X                    + left.X * right.W + left.Y * right.Z - left.Z * right.Y,
			left.W * right.Y                    - left.X * right.Z                    + left.Y * right.W + left.Z * right.X,
			left.W * right.Z + left.X * right.Y - left.Y * right.X                    + left.Z * right.W,
			left.W                                                                             * right.W - left.X * right.X - left.Y * right.Y - left.Z * right.Z
		);

		public static Quaternion operator +(Quaternion left,       Quaternion right) => new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);
		public static Quaternion operator -(Quaternion left,       Quaternion right) => new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);
		public static Quaternion operator *(Quaternion quaternion, float      scale) => new(quaternion.X * scale, quaternion.Y * scale, quaternion.Z * scale, quaternion.W * scale);
		public static float operator *(Quaternion      left,       Quaternion right) => left.X * right.X + left.Y * right.Y + left.Z * right.Z + left.W * right.W;
		public static Quaternion operator /(Quaternion quaternion, float      scale) => new(quaternion.X / scale, quaternion.Y / scale, quaternion.Z / scale, quaternion.W / scale);
	}
}
