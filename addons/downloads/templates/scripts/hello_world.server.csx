// Hello World: a server script.
// Drop it anywhere in your addon's Assets folder; it loads with the addon and reloads when you save it.

TTT.V1.Messages.ChatAll( "Hello World addon loaded!", "Hello World", Color.Cyan, "waving_hand" );

// Subscribe with a key ("helloworld.roundstart"), so saving the script replaces the handler instead of adding a second.
TTT.V1.Events.RoundStarted.Add( "helloworld.roundstart", () =>
{
	foreach ( var player in TTT.V1.Players.All )
		player.SendChat( $"Hello {player.Name}! You're {player.RoleName} this round.", "Hello World", Color.Cyan, "waving_hand" );
} );

// A chat command: "!hello" answers the sender only, and Cancel stops the message being sent to everyone.
TTT.V1.Events.ChatMessage.Add( "helloworld.command", e =>
{
	if ( !e.Text.Trim().Equals( "!hello", StringComparison.OrdinalIgnoreCase ) )
		return;

	e.Cancel = true;
	e.Player.SendChat( "Hello back!", "Hello World", Color.Cyan, "waving_hand" );
} );
