namespace AdventureGame;

public class Lamp : Item
{
	public bool IsOn { get; private set; }

	public Lamp(string name, string description) : base(name, description)
	{

	}

	public string Toggle(Room room)
	{
		IsOn = !IsOn;

		if (IsOn) { return "The Lamp is now on."; }

		return room.IsLit
			? "The Lamp is now off."
			: "The Lamp is now off." + System.Environment.NewLine + "The room falls dark.";
	}

	public override bool TryUse(Player player, string? target, out string message)
	{
		if (target is not null)
		{
			message = "The Lamp does not accept a target.";
			return false;
		}

		IsOn = !IsOn;

		if (IsOn)
		{
			message = "The Lamp is now on.";
			return true;
		}

		bool otherLight =
				player.CurrentRoom.IsLit ||
				player.Inventory
						.OfType<Lamp>()
						.Any(l => !ReferenceEquals(l, this) && l.IsOn);

		message = otherLight
				? "The Lamp is now off."
				: "The Lamp is now off." + Environment.NewLine + "The room falls dark.";

		return true;
	}


}
