using Godot;
using System;
using System.Collections.Generic;

public partial class UIManager : CanvasLayer
{
    // 외부에서 접근하기 쉽게 인스턴스 정적 필드 생성
    public static UIManager Instance { get; private set; }

    private DialogueUI _dialogueUI;

    public override void _Ready()
    {
        Instance = this;
        _dialogueUI = GetNode<DialogueUI>("DialogueUI");

        // 시작할 때는 UI들을 숨겨둠
        _dialogueUI.Hide();
    }

    // 대화창 호출 함수
    public void ShowDialogue(string speaker, string content)
    {
        _dialogueUI.Show();
        _dialogueUI.UpdateText(speaker, content);

        // 대화 중에는 플레이어 입력을 막거나 마우스 커서를 보이게 처리 가능
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }

    public void ShowGroupDialogue(string speaker, string[] lines)
    {
        _dialogueUI.StartDialogue(speaker, new List<string>(lines));
    }

    public DialogueUI GetDialogueUI()
    {
        return _dialogueUI;
    }

}
