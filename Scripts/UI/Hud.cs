using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class Hud : Control
{
    public Controller controller;

    public Node2D healthContainer;
	public RichTextLabel healthLabel;

    public Node2D timeScaleContainer;
    public Label timeScaleLabel;
    
	public Label elapsedTimeLabel;
    public Label humanityLabel;
	
	public override void _Ready()
	{
		controller = GetNode<Controller>("/root/Controller");

        healthContainer = GetNode<Node2D>("Health");
		healthLabel = GetNode<RichTextLabel>("Health/HealthText");

        timeScaleContainer = GetNode<Node2D>("TimeScale");
		timeScaleLabel = GetNode<Label>("TimeScale/TimeScaleText");
        
		elapsedTimeLabel = GetNode<Label>("ElapsedTime");
        humanityLabel = GetNode<Label>("Humanity");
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
        }
        
		UpdateHud();
		UpdateHealth(playerHealth);
	}

	private static string FormatElapsedTime(double elapsed) => $"Elapsed Time: {elapsed:F2}";

    private static string FormatHumanity(float humanity) => $"Humanity: {humanity:F2}";

	private static string FormatTimeScale(double scale) => $"{scale:F2}";

	private string FormatHealth(float health)
	{
		int h = (int)health;
		string part = h < 100
			? h < 10 
				?  h == 0 
					? "[color=gray]000[/color]"
					: $"[color=gray]00[/color]{h}"
				: $"[color=gray]0[/color]{h}"
			: h.ToString();

		return $"{part}";
	}

	public void UpdateHealth(float health) => healthLabel.Text = FormatHealth(health);
}
