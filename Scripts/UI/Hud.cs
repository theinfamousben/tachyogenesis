using System;
using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class Hud : Control
{
	public Controller controller;

	public Node2D healthContainer;
	public RichTextLabel healthLabel;

	public Node2D timeScaleContainer;
	public Label timeScaleLabel;

	public Node2D humanityContainer;
	public RichTextLabel humanityLabel;
	
	public Label elapsedTimeLabel;
	
	public override void _Ready()
	{
		controller = GetNode<Controller>("/root/Controller");

		healthContainer = GetNode<Node2D>("Health");
		healthLabel = GetNode<RichTextLabel>("Health/HealthText");

		timeScaleContainer = GetNode<Node2D>("TimeScale");
		timeScaleLabel = GetNode<Label>("TimeScale/TimeScaleText");

		humanityContainer = GetNode<Node2D>("Humanity");
		humanityLabel = GetNode<RichTextLabel>("Humanity/HumanityText");
		
		elapsedTimeLabel = GetNode<Label>("ElapsedTime");
	}

	public override void _Process(double delta)
	{
		UpdateHud();
	}

	// HUD Stuff that needs to get updated every tick
	private void UpdateHud()
	{
		timeScaleLabel.Text = FormatTimeScale(controller.TimeScale);
		elapsedTimeLabel.Text = FormatElapsedTime(controller.Elapsed);
		humanityLabel.Text = FormatHumanity(controller.Player.Humanity);
	}

	public void Init(float playerHealth)
	{
		if (!controller.Player.inventory.hasTachyoConverter)
		{
			timeScaleContainer.Hide();
			humanityContainer.Hide();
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
		return $"{part}";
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
		return $"{part}";
	} 

	public void UpdateHealth(float health) => healthLabel.Text = FormatHealth(health);
}
