using Godot;
using System;
using System.Collections.Generic;

public partial class DialogueUI : Control 
{
    // 내부 노드 참조용 (씬 트리 경로에 맞춰 수정)

    [Signal]
    public delegate void DialogueFinishedEventHandler();
    private Label _nameLabel;
    private RichTextLabel _contentLabel;

    private List<string> _dialogueLines = new List<string>();
    private int _currentIndex = -1;

    public override void _Ready()
    {
        // 씬 내의 자식 노드들을 미리 가져옵니다.
        _nameLabel = GetNode<Label>("NameLabel");
        _contentLabel = GetNode<RichTextLabel>("ContentLabel");

        this.Hide(); // 처음엔 숨기기
    }
    
    public void StartDialogue(string speaker, List<string> lines)
    {
        _nameLabel.Text = speaker;
        _dialogueLines = lines;
        _currentIndex = 0;
        
        this.Show();
        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        if (_currentIndex < _dialogueLines.Count)
        {
            _contentLabel.Text = _dialogueLines[_currentIndex];
        }
        else
        {
            // 더 이상 대화가 없으면 종료
            FinishDialogue();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (Visible && @event.IsActionPressed("ui_accept") || (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left))
        {
            NextLine();
        }
    }

    private void NextLine()
    {
        _currentIndex++;
        ShowCurrentLine();
    }

    private void FinishDialogue()
    {
        this.Hide();
        _currentIndex = -1;
        // 필요하다면 여기서 게임 일시정지 해제 등을 처리
        EmitSignal(SignalName.DialogueFinished);
    }

    // 외부(UIManager)에서 호출할 함수
    public void UpdateText(string speaker, string content)
    {
        _nameLabel.Text = speaker;
        _contentLabel.Text = content;

        // 여기에 위에서 말한 타이핑 효과 로직을 추가하면 됩니다.
    }
}