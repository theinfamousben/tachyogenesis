using System;
using System.Threading.Tasks;
using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class DialogBox : Control
{
    private const float FastForwardMultiplier = 4.0f;
    private static readonly string[] Punctuation = [".", ";", "-", "!", "?"];
    private ColorRect _authorContainer;
    private RichTextLabel _authorText;
    private RichTextLabel _dialogText;
    private bool _fastForward;
    private bool _firstKeypressEvent;
    private GameManager _gameManager;
    private bool _typing;

    public override void _Ready()
    {
        _dialogText = GetNode<RichTextLabel>("NinePatchRect/Message");
        _authorText = GetNode<RichTextLabel>("NinePatchRect/AuthorContainer/Author");
        _authorContainer = GetNode<ColorRect>("NinePatchRect/AuthorContainer");
        _gameManager = GetNode<GameManager>("/root/GameManager");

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

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("exit")) _fastForward = true;
        if (@event.IsActionReleased("exit")) _fastForward = false;
    }

    /// <summary>
    ///     Encloses a message in BBCode tags to turn it into gray italics. Used for System Messages
    /// </summary>
    /// <param name="msg">The message to convert.</param>
    public async Task SystemMessage(string msg)
        => await Typewriter("[color=gray][i]" + msg + "[/i][/color]");
}
