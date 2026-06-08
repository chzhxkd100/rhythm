using Godot;
using System;
using System.Dynamic;

public partial class Gondolar : Node3D
{
    private AnimationPlayer _animPlayer;
    private bool isJumping;

    public override void _Ready()
    {
        // 블렌더에서 가져온 AnimationPlayer 노드 이름을 확인하세요
        _animPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
        _animPlayer.AnimationFinished += OnAnimationFinished;
    }
    public void jump()
    {
        if (_animPlayer.HasAnimation("gondola_jump"))
        {
            isJumping = true;
            _animPlayer.Play("gondola_jump");
        }
    }

    public void walk()
    {
        if (_animPlayer.HasAnimation("gondola_walk"))
        {
            _animPlayer.Play("gondola_walk");
        }
    }

    public void stop()
    {
        if (_animPlayer.HasAnimation("Idle"))
        {
            _animPlayer.Play("Idle");
        }
    }

    public bool getIsJumping()
    {
        return isJumping;
    }

    private void OnAnimationFinished(StringName animName)
    {
        if (animName == "gondola_jump")
        {
                isJumping = false;
        }
    }
}
