using System;
using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class Hud : Control
{
    public Controller Controller;

    public Label ElapsedTimeLabel;

    public HBoxContainer HealthContainer;
    public RichTextLabel HealthLabel;

    public HBoxContainer HumanityContainer;
    public RichTextLabel HumanityLabel;

    public HBoxContainer TimeScaleContainer;
    public RichTextLabel TimeScaleLabel;

    public override void _Ready()
    {
        Controller = GetNode<Controller>("/root/Controller");

        HealthContainer = GetNode<HBoxContainer>("Status/Left/Health");
        HealthLabel = GetNode<RichTextLabel>("Status/Left/Health/Text");

        TimeScaleContainer = GetNode<HBoxContainer>("Status/Left/TimeScale");
        TimeScaleLabel = GetNode<RichTextLabel>("Status/Left/TimeScale/Text");

        HumanityContainer = GetNode<HBoxContainer>("Status/Left/Humanity");
        HumanityLabel = GetNode<RichTextLabel>("Status/Left/Humanity/Text");

        ElapsedTimeLabel = GetNode<Label>("Debug/ElapsedTime");
    }

    public override void _Process(double delta)
    {
        UpdateHud();
    }

    // HUD Stuff that needs to get updated every tick
    private void UpdateHud()
    {
        TimeScaleLabel.Text = FormatTimeScale(Controller.TimeScale);
        ElapsedTimeLabel.Text = FormatElapsedTime(Controller.Elapsed);
        HumanityLabel.Text = FormatHumanity(Controller.Player.Humanity);
        HealthLabel.Text = FormatHealth(Controller.Player.Health);
    }

    public void Init(float playerHealth)
    {
        if (!Controller.Player.Inventory.HasTachyoConverter)
        {
            TimeScaleContainer.Hide();
            HumanityContainer.Hide();
        }

        UpdateHud();
        UpdateHealth(playerHealth);
    }

    private string FormatElapsedTime(double elapsed) => $"Elapsed Time: {elapsed:F2}";
    private string FormatTimeScale(double scale) => $"{scale:F2}";
    private string FormatHealth(float health) => VitalFormat((int)Math.Round(health));
    private string FormatHumanity(float humanity) => VitalFormat((int)Math.Round(humanity));

    private string TripleDigitFormat(int num)
    {
        string part = num < 100
            ? num < 10
                ? num == 0
                    ? "[color=gray]000[/color]"
                    : $"[color=gray]00[/color]{num}"
                : $"[color=gray]0[/color]{num}"
            : num.ToString();
        return$"{part}";
    }
    private string VitalFormat(int num)
    {
        (string col1, string col2) colors = num < 25
            ? ("#d12a2a", "#d26767")
            : ("white", "gray");

        string part = num < 100
            ? num < 10
                ? num == 0
                    ? $"[color={colors.col2}]000[/color]"
                    : $"[color={colors.col2}]00[/color][color={colors.col1}]{num}[/color]"
                : $"[color={colors.col2}]0[/color][color={colors.col1}]{num}[/color]"
            : $"[color={colors.col1}]{num.ToString()}[/color]";
        return$"{part}";
    }

    public void UpdateHealth(float health) => HealthLabel.Text = FormatHealth(health);
}
