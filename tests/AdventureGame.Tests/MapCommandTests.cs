namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class MapCommandTests
{
	[Fact]
	public void BuildMap_ShowsOnlyVisitedRoomsAndMarksThePlayer()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		Player player = new Player(entrance);

		string start = MapCommand.BuildMap(player);
		Assert.Contains("[*Entrance]", start);
		Assert.DoesNotContain("Gallery", start);

		Assert.True(player.TryMove(Room.EAST, out _));
		string afterMove = MapCommand.BuildMap(player);
		Assert.Contains("[Entrance]-----", afterMove);
		Assert.Contains("[*Gallery]", afterMove);
		Assert.DoesNotContain("Archive", afterMove);
	}

	[Fact]
	public void BuildMap_PlacesRoomsByDirectionAndHidesDarkRoomNames()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		Room darkArchive = new Room("Cellar", "A dark cellar.", false);
		gallery.Connect(Room.SOUTH, darkArchive);
		Player player = new Player(entrance);
		Assert.True(player.TryMove(Room.EAST, out _));
		Assert.True(player.TryMove(Room.SOUTH, out _));
		Assert.True(player.TryMove(Room.NORTH, out _));

		string map = MapCommand.BuildMap(player);
		Assert.Contains("[Dark Room]", map);
		Assert.DoesNotContain("Cellar", map);
		Assert.Contains("|", map);
	}

	[Fact]
	public void MapCommand_IsAnICommandWithoutArguments()
	{
		ICommand command = new MapCommand();

		Assert.Equal(ICommand.MAP, command.Verb);
		Assert.True(command.HasValidArguments(new[] { ICommand.MAP }, out _));
		Assert.False(command.HasValidArguments(new[] { ICommand.MAP, "NOW" }, out string message));
		Assert.Equal("MAP takes no arguments.", message);
	}
}
