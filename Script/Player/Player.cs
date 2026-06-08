using Godot;
using System;
using System.Runtime;

public partial class Player : CharacterBody3D
{
    [Export] public float Speed = 5.0f;
    [Export] public float JumpVelocity = 4.5f;
    [Export] public float MouseSensitivity = 0.002f;

    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    private Node3D _cameraHead;
    private RayCast3D _interactRay;

    public override void _Ready()
    {
        _cameraHead = GetNode<Node3D>("CameraHead");
        Input.MouseMode = Input.MouseModeEnum.Captured;
        _interactRay = GetNode<RayCast3D>("CameraHead/Camera3D/RayCast3D");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);
            _cameraHead.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);

            Vector3 cameraRot = _cameraHead.Rotation;
            cameraRot.X = Mathf.Clamp(cameraRot.X, Mathf.DegToRad(-85f), Mathf.DegToRad(85f));
            _cameraHead.Rotation = cameraRot;
        }

        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured 
                ? Input.MouseModeEnum.Visible 
                : Input.MouseModeEnum.Captured;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;

        if (!IsOnFloor())
            velocity.Y -= gravity * (float)delta;

        if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
            velocity.Y = JumpVelocity;

        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
        
        if (direction != Vector3.Zero)
        {
            velocity.X = direction.X * Speed;
            velocity.Z = direction.Z * Speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
            velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
        }

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Process(double delta)
    {
        if (_interactRay.IsColliding())
        {
            // collider = staticbody3d
            var collider = _interactRay.GetCollider() as Node;
            
            // 1. 자기 자신 혹은 '부모' 노드가 그룹에 속해 있는지 확인
            if (collider.Owner is IInteractable target)
            {
                if (Input.IsActionJustPressed("interaction"))
                {
                    target.interact();
                }
            }
        }
    }

}
