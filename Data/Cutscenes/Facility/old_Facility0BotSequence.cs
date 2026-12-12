using System;
using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;

namespace Tachyogenesis.Data.Cutscenes.Facility;

[Obsolete("Not used in game")]
public class old_Facility0BotSequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not CutsceneInitiator cutscene)
        {
            ErrorHelper.ThrowOnceInScene(Errors.InvalidCutsceneHost, customMessage: "Type Required: CutsceneInitiator");
            return;
        }

        var gameManager = cutscene.GetNode<GameManager>("/root/GameManager");
        var dialog = cutscene.Controller.Dialog;
        const string bot = "Solstice";
        string athena = "???";
        
        cutscene.Controller.Hud.Hide();
        dialog.Show();

        await dialog.Typewriter("Hello...?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("[i][color=gray]The bot let out a beep and opened its mechanical eyes.[/color][/i]");
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Woah! What are [i]you[/i] doing here?", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("I- uh...", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Ah, no matter. I can't let myself get disturbed by everyone around me.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Uhm... I'm sorry to disturb you?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Apology accepted. Now what do you want?", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("What.. are you?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("I'm Solstice, a friendly bot to help researchers with their work. What are you?", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("I'm...", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "[i][color=gray]You try to think of your name, but your mind draws a blank.[/color][/i]");
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("I don't know...", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "Biological patterns indicate you of homo-sapien class, but I have been told on December 4th, 2024 that this information is unhelpful.",
            bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("You seem to be coming from one of the Temporal Deceleration Chambers. Should I check the logs to deduce your identity?", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Uhh- Yes, please...", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Okay, checking. This might take a while.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "[i][color=gray]The bot seemed to be completely indifferent to his surroundings - but you figure that's what he looks like when he's busy.[/color][/i]");
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "Found one release from a Temporal Deceleration Chamber in the last 194 years. Assuming you fit that criteria, as all other possible matches are likely to be deceased at this time.",
            bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Your name appears to be Athena Clayton; daughter of Dr. Alexander Clayton, Chief Researcher in the Temporal Manipulation Division.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "[i][color=gray]You frown as you hear your name. You know it is yours, you've been called that your entire life. Why don't you remember?[/color][/i]");
        await gameManager.WaitForKeypress();
        
        athena = "Athena";
        await dialog.Typewriter("...Athena?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Correct. Can I assist you in anything else?", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "I don't know anything about myself - Why don't I know anything about myself!?",
            athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "I am sensing that your are feeling uneasy. May I suggest calming down in order to prevent psychological damage to your body?",
            bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "It seems your long stay in the Temporal Deceleration Chamber has left you with retrograde amnesia. I am certain it will wear off in time, but it is incalculable how long that will be.",
            bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("How can I leave this place?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "I discourage you from trying to leave the facility - The outside world is rather unpleasant for humans like you.",
            bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Is there really no way I can leave?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("The outside world is very dangerous. If you really want to go out there, I shall give you the spare tachyokinetic converter I have been given.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("The tachyo-what-now?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter(
            "A tachyokinetic converter is a device used to manipulate local temporal inertia to one's will. A device like this will give you an advantage over anything that might attempt to harm you.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("...Harm me?", athena);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("As mentioned before; the outside world is a dangerous place.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("[i][color=yellow]beep beep![/color][/i]");
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("It seems I have to leave.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Farewell and good luck on your journey. I hope to see you again in the future.", bot);
        await gameManager.WaitForKeypress();

        await dialog.Typewriter("Wait--!", athena);
        await gameManager.WaitForKeypress();
        
        dialog.Hide();
        await gameManager.WaitForSeconds(0.5f);
        
        cutscene.Hide();

        await gameManager.WaitForSeconds(1f);
        dialog.Show();
        
        await dialog.Typewriter("Oh...", athena);
        await gameManager.WaitForKeypress();
        
        dialog.Hide();
        cutscene.Controller.Hud.Show();
        cutscene.QueueFree();
    }
}