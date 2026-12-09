using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class GoblinTests
{
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void Defeat_TransitionsDirectlyToTerminalHealth(bool wounded)
	{
		Player player = new Player(new Room("Room", "A room."));
		if (wounded)
		{
			player.ReceiveGoblinAttack();
		}
		player.Defeat();
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
	}

	[Fact]
	public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		storage.Connect("NORTH", workshop);
		workshop.Connect("EAST", hall);

		Goblin goblin = new Goblin("Goblin", "EAST");
		workshop.PlaceGoblin(goblin);
		Player player = new Player(storage);

		Assert.True(player.TryMove("NORTH", out _));
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal("SOUTH", player.ReturnDirection);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.IsDefeated);
		Assert.Same(goblin, workshop.FindGuard("EAST"));

		Assert.False(player.TryMove("EAST", out string first));
		Assert.Contains("You are Wounded.", first);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal("SOUTH", player.ReturnDirection);

		Assert.False(player.TryMove("EAST", out string second));
		Assert.Contains("You have been defeated.", second);
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal("SOUTH", player.ReturnDirection);
	}

	[Fact]
	public void WoundedPlayer_CanLeaveThroughUnguardedExit()
	{
		Room storage = new Room("Storage", "A lit storeroom.");
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		storage.Connect("NORTH", workshop);
		workshop.Connect("EAST", hall);
		Goblin goblin = new Goblin("Goblin", "EAST");
		workshop.PlaceGoblin(goblin);
		Player player = new Player(workshop);

		Assert.False(player.TryMove("EAST", out _));
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Null(player.ReturnDirection);
		Assert.True(player.TryMove("SOUTH", out string moved));
		Assert.Contains("You move SOUTH to Storage.", moved);
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal("NORTH", player.ReturnDirection);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(player.IsDefeated);
	}

	[Fact]
	public void Placement_RejectsMissingExitAndDuplicateGuard()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		Room gallery = new Room("Gallery", "A lit gallery.");
		Goblin goblin = new Goblin("Goblin", "EAST");

		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Empty(workshop.Goblins);
		workshop.Connect("EAST", hall);
		Assert.Throws<InvalidOperationException>(() => gallery.PlaceGoblin(goblin)); // Gallery has no EAST exit.
		Assert.Empty(gallery.Goblins);

		workshop.PlaceGoblin(goblin);
		Assert.Single(workshop.Goblins);
		Assert.Same(goblin, workshop.Goblins[0]);
		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Throws<InvalidOperationException>(() =>
			workshop.PlaceGoblin(new Goblin("Other Goblin", "EAST")));
		Assert.Single(workshop.Goblins);
	}

	[Fact]
	public void Placement_AllowsDifferentGuardsOnDistinctExits()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room eastHall = new Room("East Hall", "A lit eastern hall.");
		Room northHall = new Room("North Hall", "A lit northern hall.");
		workshop.Connect("EAST", eastHall);
		workshop.Connect("NORTH", northHall);

		Goblin eastGuard = new Goblin("East Goblin", "EAST");
		Goblin northGuard = new Goblin("North Goblin", "NORTH");
		workshop.PlaceGoblin(eastGuard);
		workshop.PlaceGoblin(northGuard);

		Assert.Equal(2, workshop.Goblins.Count);
		Assert.Same(eastGuard, workshop.FindGuard("EAST"));
		Assert.Same(northGuard, workshop.FindGuard("NORTH"));
		Assert.Contains(eastGuard, workshop.Goblins);
		Assert.Contains(northGuard, workshop.Goblins);
		Assert.Same(eastGuard, workshop.FindGoblin("EAST GOBLIN"));
		Assert.Same(northGuard, workshop.FindGoblin("north goblin"));
		Assert.Null(workshop.FindGoblin("missing"));
		Assert.Throws<ArgumentNullException>(() => workshop.PlaceGoblin(null!));
		Assert.Throws<ArgumentException>(() => workshop.PlaceGoblin(new Goblin(" ", "NORTH")));
		Room westHall = new Room("West Hall", "A lit western hall.");
		workshop.Connect("WEST", westHall);
		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(new Goblin("east goblin", "WEST")));
		Assert.Throws<NotSupportedException>(() => ((System.Collections.Generic.IList<Goblin>)workshop.Goblins).Clear());

		Assert.Throws<InvalidOperationException>(() =>
			workshop.PlaceGoblin(new Goblin("Other Goblin", "EAST")));
		Assert.Equal(2, workshop.Goblins.Count);
		Assert.Same(eastGuard, workshop.FindGuard("EAST"));
		Assert.Same(northGuard, workshop.FindGuard("NORTH"));
	}

	[Fact]
	public void UnplacedGoblin_CannotAttackUntilRegistered()
	{
		Room workshop = new Room("Workshop", "A lit workshop.");
		Room hall = new Room("Inner Hall", "A lit hall.");
		workshop.Connect("EAST", hall);
		Goblin goblin = new Goblin("Goblin", "EAST");
		Player player = new Player(workshop);
		Player remotePlayer = new Player(hall);

		Assert.Null(workshop.FindGuard("EAST"));
		Assert.False(goblin.TryBlockPassage(player, "EAST", out string unplaced));
		Assert.Equal(string.Empty, unplaced);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		workshop.PlaceGoblin(goblin);
		Assert.Same(goblin, workshop.FindGuard("EAST"));
		Assert.False(goblin.TryBlockPassage(player, "SOUTH", out _));
		Assert.False(goblin.TryBlockPassage(remotePlayer, "EAST", out _));
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.Equal(PlayerHealth.Healthy, remotePlayer.Health);
		Assert.False(remotePlayer.IsDefeated);
		Assert.Same(hall, remotePlayer.CurrentRoom);
		Assert.Null(remotePlayer.ReturnDirection);

		Assert.True(goblin.TryBlockPassage(player, "EAST", out string first));
		Assert.Contains("You are Wounded.", first);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(player.IsDefeated);
		Assert.True(goblin.TryBlockPassage(player, "EAST", out string second));
		Assert.Contains("You have been defeated.", second);
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);
	}

	[Fact]
	public void UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay()
	{
		Room darkRoom = new Room("Dark Hall", "A hidden hall.", false);
		Room hall = new Room("Inner Hall", "A lit hall.");
		darkRoom.Connect("EAST", hall);
		Goblin goblin = new Goblin("Goblin", "EAST");
		darkRoom.PlaceGoblin(goblin);
		Player player = new Player(darkRoom);

		string playerView = Capture(() => Program.ShowRoom(player));
		Assert.Same(goblin, darkRoom.FindGuard("EAST"));

		Assert.Contains("It is dark. You cannot see the room or its contents.", playerView);
		Assert.DoesNotContain("Creature: Goblin", playerView);
		Assert.DoesNotContain("A hidden hall.", playerView);
		Assert.DoesNotContain("Inner Hall", playerView);
	}

	private static string Capture(Action action)
	{
		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetOut(output);
			action();
		}
		finally
		{
			Console.SetOut(original);
		}

		return output.ToString();
	}
}
