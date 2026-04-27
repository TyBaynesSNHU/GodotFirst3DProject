using Godot;
using System;

public partial class Player : CharacterBody3D
{
	//Player speed
	[Export]
	public int Speed { get; set; } = 14;
	
	//Downward acceleration when in the air
	[Export]
	public int FallAcceleration { get; set; } = 75;
	
	private Vector3 _targetVelocity = Vector3.Zero;

	public override void _PhysicsProcess(double delta)
	{
		var direction = Vector3.Zero;
	
		//Check for move input and update direction
		if (Input.IsActionPressed("move_right"))
		{
			direction.X += 1.0f;
		}
		
		if (Input.IsActionPressed("move_left"))
		{
			direction.X -= 1.0f;
		}
		
		if (Input.IsActionPressed("move_back"))
		{
			direction.Z += 1.0f;
		}
		if (Input.IsActionPressed("move_forward"))
		{
			direction.Z -= 1.0f;
		}
		
		if (direction != Vector3.Zero)
		{
			direction = direction.Normalized();
			GetNode<Node3D>("Pivot").Basis = Basis.LookingAt(direction);
		}
		
		// Ground velocity
		_targetVelocity.X = direction.X * Speed;
		_targetVelocity.Z = direction.Z * Speed;
		
		// Vertical velocity
		if (!IsOnFloor()) // If in the air, fall towards the floor. Literally gravity
		{
			_targetVelocity.Y -= FallAcceleration * (float)delta;
		}
		
		Velocity = _targetVelocity;
		MoveAndSlide();
	}
}
