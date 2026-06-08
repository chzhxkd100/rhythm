using Godot;
using System;

public partial class Portal : Area3D
{
    [Export(PropertyHint.File, "*.tscn")] 
    public string NextScenePath = "";

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body is Player)
        {
            if (!string.IsNullOrEmpty(NextScenePath))
            {
                GD.Print($"Transitioning to scene: {NextScenePath}");
                GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, NextScenePath);
            }
            else
            {
                GD.PrintErr("Portal: NextScenePath is not set!");
            }
        }
    }
}
