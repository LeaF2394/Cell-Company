// SPDX-License-Identifier: MIT

using TPF.Core;
using TPF.Core.Api;
using TPF.Core.Mathematics;

namespace TPF.Gameplay {
	public interface IPawn : IIdentifier {
		Transform? Transform { get; }
		Physics?   Physics   { get; }

		Vector2D Position     { get; }
		Vector2D Direction    { get; }
		Vector2D Velocity     { get; }
		Vector2D Acceleration { get; }
		Vector2D Gravity      { get; }

		void Tick(TimeSnapshot   tick);
		void Accelerate(Vector2D wish_direction, float wish_speed);
		void Decelerate();

		void AttachGameObject(Transform transform, Physics physics);
	}
}
