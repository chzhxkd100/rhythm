using Godot;
using System;

public partial class MainMenu : CanvasLayer
{

    private Button _startButton;

    [Export(PropertyHint.File, "*.tscn")] 
    public string NextScenePath = "";

    public override void _Ready()
    {
        _startButton = GetNode<Button>("GameStartButton");

        _startButton.Pressed += OnStartButtonPressed;
    }

    private void OnStartButtonPressed()
    {
        
        GetTree().CallDeferred(SceneTree.MethodName.ChangeSceneToFile, NextScenePath);
    }
}
