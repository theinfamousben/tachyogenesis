using System;
using System.Collections.Generic;
using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class Modal : Control
{
    private const string ModalScenePath = "res://Prefabs/UI/Modal.tscn";
    private const string ButtonScenePath = "res://Prefabs/UI/ModalButton.tscn";
    private string _body = "";
    private (Action action, string name)[] _options = [];

    private string _title = "";

    public RichTextLabel TitleText { get; private set; }
    public RichTextLabel BodyText { get; private set; }
    public HBoxContainer ButtonsContainer { get; private set; }
    public List<Button> Buttons { get; } = [];

    public static Modal Create(
        Node parent,
        string title,
        string body,
        params (Action action, string name)[] options)
    {
        var modalScene = GD.Load<PackedScene>(ModalScenePath);
        var modal = modalScene.Instantiate<Modal>();

        modal._title = title;
        modal._body = body;
        modal._options = options.Length == 0
            ? [(static () => { }, "OK")]
            : options;

        parent.AddChild(modal);
        return modal;
    }

    public override void _Ready()
    {
        TitleText = GetNode<RichTextLabel>("MarginContainer/VBoxContainer/Title");
        BodyText = GetNode<RichTextLabel>("MarginContainer/VBoxContainer/BodyText");
        ButtonsContainer = GetNode<HBoxContainer>("MarginContainer/VBoxContainer/ButtonsContainer");

        TitleText.Text = _title;
        BodyText.Text = _body;

        var buttonScene = GD.Load<PackedScene>(ButtonScenePath);

        foreach ((Action action, string name) option in _options)
        {
            var button = buttonScene.Instantiate<Button>();
            button.Text = option.name;
            button.Pressed += () =>
            {
                option.action();
                CloseModal();
            };

            ButtonsContainer.AddChild(button);
            Buttons.Add(button);
        }
    }

    public void CloseModal() => QueueFree();
}
