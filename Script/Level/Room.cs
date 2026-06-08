using Godot;
using System;

public partial class Room : Node3D
{
    [Export] public NodePath PortalPath;
    private Portal _portal;

    public bool IsCleared { get; private set; } = false;

    public override void _Ready()
    {
        if (PortalPath != null)
        {
            _portal = GetNodeOrNull<Portal>(PortalPath);
            if (_portal != null)
            {
                _portal.Visible = false;
                _portal.Monitoring = false;
                
            }
        }
    }

    public override void _Process(double delta)
    {
        // For testing purposes, press "C" to clear the room.
        if (!IsCleared && Input.IsKeyPressed(Key.C))
        {
            ClearRoom();
        }
    }

    public void ClearRoom()
    {
        if (IsCleared) return;
        
        IsCleared = true;
        GD.Print("Room Cleared! Portal opened.");
        
        if (_portal != null)
        {
            _portal.Visible = true;
            _portal.Monitoring = true;
        }
    }
}
