using Godot;
using System;


public partial class NpcGondolar : Node3D, IInteractable
{

    [Export] public Vector3 TargetPosition;
    [Export] public float Speed = 3.0f;

    private NavigationAgent3D _navAgent;
    private Node3D _visualPivot;
    private bool _shouldMove = false;


    private string[] dialogue = {
        "hello MC",
        "how are you today ?",
        "Good",
        "Follow me"
    };

    public override void _Ready()
    {
        _navAgent = GetNode<NavigationAgent3D>("NavigationAgent3D");
        _visualPivot = GetNode<Node3D>("VisualPivot");
    }

    public void interact()
    {

        var gondolar = GetNode<Gondolar>("VisualPivot/gondolar");

        if (gondolar != null)
        {
            gondolar.jump();
            GD.Print("hello");
            UIManager.Instance.ShowGroupDialogue("gondolar", dialogue);
            var dialogueUI = UIManager.Instance.GetDialogueUI();
            if (!dialogueUI.IsConnected(DialogueUI.SignalName.DialogueFinished, Callable.From(StartWalking)))
            {
                dialogueUI.Connect(DialogueUI.SignalName.DialogueFinished, Callable.From(StartWalking));
            }
        }

        
    }

    public void StartWalking()
    {
        var gondolar = GetNode<Gondolar>("VisualPivot/gondolar");
        gondolar.walk();

        _shouldMove = true;
        _navAgent.TargetPosition = TargetPosition; // 목적지 설정
    }
    
    public override void _PhysicsProcess(double delta)
    {
        if (GetNode<Gondolar>("VisualPivot/gondolar").getIsJumping())
        {
            return;
        }

        // 이동 조건 체크
        if (_navAgent.IsNavigationFinished())
        {
            var gondolar = GetNode<Gondolar>("VisualPivot/gondolar");
            gondolar.stop();
            return;
        }

        // 1. 다음 길찾기 지점 가져오기
        Vector3 nextPathPos = _navAgent.GetNextPathPosition();
        Vector3 direction = (nextPathPos - GlobalPosition).Normalized();
        // 방향에서 Y축 성분을 제거 (수평으로만 이동하게 함)
        direction.Y = 0;

        // 2. 이동 (GlobalPosition 직접 수정)
        // (float)delta를 곱해야 프레임 속도와 상관없이 일정하게 움직입니다.
        GlobalPosition += direction * Speed * (float)delta;

        // 3. 룩앳 (LookAt) - Y축 높이 고정하여 눕지 않게 방지
        Vector3 lookTarget = new Vector3(nextPathPos.X, GlobalPosition.Y, nextPathPos.Z);
        
        if (GlobalPosition.DistanceTo(lookTarget) > 0.1f)
        {
            _visualPivot.LookAt(lookTarget, Vector3.Up);
        }
    }

}
