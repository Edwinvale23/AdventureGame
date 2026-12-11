using System.Text;

namespace AdventureGame;

public class MapCommand : ICommand
{
	private const int CellWidth = 14;

	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		if (words.Length == 1)
		{
			message = string.Empty;
			return true;
		}

		message = $"{Verb} takes no arguments.";
		return false;
	}

	public void Execute(Player player, string target)
	{
		Console.Write(BuildMap(player));
	}

	public string DescribeInterruptedAttempt()
	{
		return "You unfold a map in the dark. The thing in the darkness is more interested in you than in the map.";
	}

	// Places every visited room on a grid, starting from the room the player is in now.
	public static string BuildMap(Player player)
	{
		Dictionary<(int X, int Y), Room> cells = new Dictionary<(int X, int Y), Room>();
		HashSet<Room> placed = new HashSet<Room>();
		Queue<(Room Room, int X, int Y)> pending = new Queue<(Room Room, int X, int Y)>();

		pending.Enqueue((player.CurrentRoom, 0, 0));
		placed.Add(player.CurrentRoom);

		while (pending.Count > 0)
		{
			var (room, x, y) = pending.Dequeue();
			cells[(x, y)] = room;

			foreach (string direction in new[] { Room.NORTH, Room.SOUTH, Room.EAST, Room.WEST })
			{
				Room? neighbor = room.GetNeighbor(direction);

				if (neighbor is null || placed.Contains(neighbor) || !player.VisitedRooms.Contains(neighbor))
				{
					continue;
				}

				int newX = x + (direction == Room.EAST ? 1 : direction == Room.WEST ? -1 : 0);
				int newY = y + (direction == Room.NORTH ? 1 : direction == Room.SOUTH ? -1 : 0);

				if (cells.ContainsKey((newX, newY)))
				{
					continue;
				}

				placed.Add(neighbor);
				pending.Enqueue((neighbor, newX, newY));
			}
		}

		int minX = cells.Keys.Min(key => key.X);
		int maxX = cells.Keys.Max(key => key.X);
		int minY = cells.Keys.Min(key => key.Y);
		int maxY = cells.Keys.Max(key => key.Y);

		StringBuilder map = new StringBuilder();
		map.AppendLine("Dungeon map (* = you are here):");

		for (int y = maxY; y >= minY; y--)
		{
			StringBuilder roomLine = new StringBuilder();
			StringBuilder linkLine = new StringBuilder();

			for (int x = minX; x <= maxX; x++)
			{
				cells.TryGetValue((x, y), out Room? room);
				cells.TryGetValue((x + 1, y), out Room? eastRoom);
				cells.TryGetValue((x, y - 1), out Room? southRoom);

				bool linkedEast = room is not null && eastRoom is not null && ReferenceEquals(room.East, eastRoom);
				roomLine.Append(Label(player, room).PadRight(CellWidth + 2, linkedEast ? '-' : ' '));

				string link = room is not null && southRoom is not null && ReferenceEquals(room.South, southRoom) ? "|" : " ";
				linkLine.Append(link.PadRight(CellWidth + 2));
			}

			map.AppendLine(roomLine.ToString().TrimEnd());

			if (y > minY)
			{
				map.AppendLine(linkLine.ToString().TrimEnd());
			}
		}

		return map.ToString();
	}

	private static string Label(Player player, Room? room)
	{
		if (room is null)
		{
			return string.Empty;
		}

		bool isHere = ReferenceEquals(room, player.CurrentRoom);
		string name = room.IsLit || (isHere && Program.HasLight(player)) ? room.Name : "Dark Room";
		return isHere ? $"[*{name}]" : $"[{name}]";
	}
}
