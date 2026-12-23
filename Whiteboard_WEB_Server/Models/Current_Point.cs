using MessagePack;

namespace Whiteboard_WEB_Server.Models
{
	[MessagePackObject]
	public class Current_Point
	{
		[Key(0)]
		public double X { get; set; } = 0.0;
		[Key(1)]
		public double Y { get; set; } = 0.0;

		public Current_Point() { }
	}
}
