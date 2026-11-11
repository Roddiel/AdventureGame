namespace AdventureGame.Tests;

using AdventureGame;

[Collection("Console I/O")]
public class CommandDispatchTests
{
	[Fact]
	public void GoCommand_ExecutesThroughInterface()
	{
		Room entrance = new("Entrance", "A lit entrance.");
		Room gallery = new("Gallery", "A lit gallery.");
		entrance.Connect(Program.EAST, gallery);
		Player player = new(entrance);

		GoCommand command = new();
		Assert.Equal(ICommand.GO, command.Verb);
		Assert.True(command.HasValidArguments([ICommand.GO, Program.EAST], out _));

		command.Execute(player, Program.EAST);
		Assert.Same(gallery, player.CurrentRoom);
		Assert.Equal(Program.WEST, player.ReturnDirection);
	}

	[Fact]
	public void InterfaceDispatch_UsesDifferentDomainOperations()
	{
		Room entrance = new("Entrance", "A lit entrance.");
		Room gallery = new("Gallery", "A lit gallery.");
		entrance.Connect(Program.EAST, gallery);
		Item coin = new("Old Coin", "A worn coin.");
		gallery.PlaceItem(coin);
		Player player = new(entrance);

		GoCommand go = new();
		TakeCommand take = new();

		Assert.Equal(ICommand.GO, go.Verb);
		Assert.Equal(ICommand.TAKE, take.Verb);
		Assert.True(go.HasValidArguments([ICommand.GO, Program.EAST], out _));
		Assert.True(take.HasValidArguments([ICommand.TAKE, "OLD", "COIN"], out _));
		Assert.False(go.HasValidArguments([ICommand.GO], out string error));
		Assert.Equal("Use GO followed by one direction.", error);

		go.Execute(player, Program.EAST);
		Assert.Same(gallery, player.CurrentRoom);
		take.Execute(player, "OLD COIN");
		Assert.Same(coin, Assert.Single(player.Inventory));
		Assert.Empty(gallery.Items);
	}
}
