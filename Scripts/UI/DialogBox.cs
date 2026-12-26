using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class DialogBox : Control
{
    public enum State
    {
        Message,
        Choice
    }

    private const float FastForwardMultiplier = 4.0f;
    private static readonly string[] Punctuation = [".", ";", "-", "!", "?"];

    public State DialogState;
    private ColorRect _authorContainer;
    private RichTextLabel _authorText;
    private HBoxContainer _choice1;

    private TextureRect _choice1Image;

    private RichTextLabel _choice1Text;
    private HBoxContainer _choice2;
    private TextureRect _choice2Image;
    private RichTextLabel _choice2Text;
    private HBoxContainer _choice3;
    private TextureRect _choice3Image;
    private RichTextLabel _choice3Text;
    private HBoxContainer _choice4;
    private TextureRect _choice4Image;
    private RichTextLabel _choice4Text;

    private VBoxContainer _choices;
    private CycleVal _currentResponse;
    private RichTextLabel _dialogText;
    private bool _fastForward;
    private bool _firstKeypressEvent;

    // ----- NODES -----
    private GameManager _gameManager;
    private bool _typing;

    // ----- METHODS ------

    public override void _Ready()
    {
        _gameManager = GetNode<GameManager>("/root/GameManager");

        _dialogText = GetNode<RichTextLabel>("Message");
        _authorText = GetNode<RichTextLabel>("AuthorContainer/Author");
        _authorContainer = GetNode<ColorRect>("AuthorContainer");
        _choices = GetNode<VBoxContainer>("Choices");

        _choice1 = GetNode<HBoxContainer>("Choices/Choice1");
        _choice2 = GetNode<HBoxContainer>("Choices/Choice2");
        _choice3 = GetNode<HBoxContainer>("Choices/Choice3");
        _choice4 = GetNode<HBoxContainer>("Choices/Choice4");

        _choice1Text = GetNode<RichTextLabel>("Choices/Choice1/Text");
        _choice2Text = GetNode<RichTextLabel>("Choices/Choice2/Text");
        _choice3Text = GetNode<RichTextLabel>("Choices/Choice3/Text");
        _choice4Text = GetNode<RichTextLabel>("Choices/Choice4/Text");

        _choice1Image = GetNode<TextureRect>("Choices/Choice1/Image");
        _choice2Image = GetNode<TextureRect>("Choices/Choice2/Image");
        _choice3Image = GetNode<TextureRect>("Choices/Choice3/Image");
        _choice4Image = GetNode<TextureRect>("Choices/Choice4/Image");

        Hide();
        _authorContainer.Hide();
        _dialogText.Text = "";
        _gameManager.InteractKeyPressed += AttemptSkip;
    }

    public async void StartHintTimer()
    {
        await _gameManager.WaitForSeconds(5f);
        if (_firstKeypressEvent) return;
        _dialogText.Text += $"\n[font_size=16][i]Press {_gameManager.InteractKeyBBCode()} to continue.[/i][/font_size]"; // Todo: add icons for key hints
    }

    /// <summary>
    ///     Types out a string like a Typewriter.
    /// </summary>
    /// <param name="message">The message to type.</param>
    /// <param name="author">The Author of the Message. Hides the Author tab if null.</param>
    /// <param name="delta">The delay between each character.</param>
    public async Task Typewriter(string message, string author = null, float delta = 0.05f)
    {
        ShowMessage();
        DialogState = State.Message;
        _typing = true;
        _dialogText.VisibleCharacters = 0;
        _dialogText.Text = message;

        if (author == null)
        {
            _authorContainer.Hide();
        }
        else
        {
            _authorText.Text = author;
            _authorContainer.Show();
        }

        for (int i = 0; i < message.Length; i++)
        {
            if (!_typing) break;
            _dialogText.VisibleCharacters = i + 1;
            float time = Punctuation.Contains(message[i].ToString())
                ? delta * 3
                : delta;
            await _gameManager.WaitForSeconds(time / (_fastForward ? FastForwardMultiplier : 1));
        }

        _dialogText.VisibleCharacters = -1;
        _typing = false;
    }

    public void MarkFirstKeypressHandled()
    {
        _firstKeypressEvent = true;
    }

    private void AttemptSkip()
    {
        if (_typing) _typing = false;
    }

    public async Task<int> Say(List<string> responses)
    {
        DialogState = State.Choice;
        ShowChoices();
        _choice1.Hide();
        _choice2.Hide();
        _choice3.Hide();
        _choice4.Hide();
        switch (responses.Count)
        {
            case 0:
                return -1; // todo: handle error
            case 1:
                _choice1.Show();
                _choice1Text.Text = responses[0];
                break;
            case 2:
                _choice1.Show();
                _choice1Text.Text = responses[0];
                _choice2.Show();
                _choice2Text.Text = responses[1];
                break;
            case 3:
                _choice1.Show();
                _choice1Text.Text = responses[0];
                _choice2.Show();
                _choice2Text.Text = responses[1];
                _choice3.Show();
                _choice3Text.Text = responses[2];
                break;
            case 4:
                _choice1.Show();
                _choice1Text.Text = responses[0];
                _choice2.Show();
                _choice2Text.Text = responses[1];
                _choice3.Show();
                _choice3Text.Text = responses[2];
                _choice4.Show();
                _choice4Text.Text = responses[3];
                break;
            case > 4:
                return -2; // todo: handle error
        }

        _currentResponse = new CycleVal
        {
            Value = 1,
            Range = (1, responses.Count)
        };

        await _gameManager.WaitForAction();

        return _currentResponse;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (DialogState == State.Message)
        {
            if (@event.IsActionPressed("exit")) _fastForward = true;
            if (@event.IsActionReleased("exit")) _fastForward = false;
        }

        if (DialogState == State.Choice)
        {
            if (@event.IsActionPressed("dialog_next")) _currentResponse++;
            if (@event.IsActionPressed("dialog_prev")) _currentResponse--;
        }
    }

    public override void _Process(double delta)
    {
        if (DialogState == State.Choice)
        {
            // _choice1Image.Hide();
            // _choice2Image.Hide();
            // _choice3Image.Hide();
            // _choice4Image.Hide();

            _choice1Text.SetText(Decolorize(_choice1Text.Text));
            _choice2Text.SetText(Decolorize(_choice2Text.Text));
            _choice3Text.SetText(Decolorize(_choice3Text.Text));
            _choice4Text.SetText(Decolorize(_choice4Text.Text));

            switch (_currentResponse)
            {
                case 1:
                    // _choice1Image.Show();
                    _choice1Text.SetText(Colorize(_choice1Text.Text));
                    break;
                case 2:
                    // _choice2Image.Show();
                    _choice2Text.SetText(Colorize(_choice2Text.Text));
                    break;
                case 3:
                    // _choice3Image.Show();
                    _choice3Text.SetText(Colorize(_choice3Text.Text));
                    break;
                case 4:
                    // _choice4Image.Show();
                    _choice4Text.SetText(Colorize(_choice4Text.Text));
                    break;
            }

        }
    }

    public void ShowChoices()
    {
        _authorContainer.Hide();
        _dialogText.Hide();
        _choices.Show();
    }

    public void ShowMessage()
    {
        _authorContainer.Show();
        _dialogText.Show();
        _choices.Hide();
    }

    /// <summary>
    ///     Encloses a message in BBCode tags to turn it into gray italics. Used for System Messages
    /// </summary>
    /// <param name="msg">The message to convert.</param>
    public async Task SystemMessage(string msg)
        => await Typewriter("[color=gray][i]" + msg + "[/i][/color]");

    public string Colorize(string str) => $"[color=yellow]{str}[/color]";
    public string Decolorize(string str) => str.TrimPrefix("[color=yellow]").TrimSuffix("[/color]");
}

public class CycleVal
{
    public (int min, int max) Range;
    public int Value;

    public static CycleVal operator +(CycleVal left, int right)
    {
        left.Value += right;
        if (left.Value > left.Range.max)
            left.Value = left.Range.min;
        return left;
    }

    public static CycleVal operator -(CycleVal left, int right)
    {
        left.Value -= right;
        if (left.Value < left.Range.min)
            left.Value = left.Range.max;
        return left;
    }

    public static CycleVal operator ++(CycleVal v) => v + 1;
    public static CycleVal operator --(CycleVal v) => v - 1;

    public static implicit operator int(CycleVal v) => v.Value;
}
