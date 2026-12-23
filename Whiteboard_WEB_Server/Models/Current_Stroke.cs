using MessagePack;

namespace Whiteboard_WEB_Server.Models
{
	[MessagePackObject]
	public class Current_Stroke
	{
		[Key(0)]
		public string Color { get; set; } = "";
		[Key(1)]
		public int Width { get; set; } = 0;
		[Key(2)]
		public List<Current_Point> Points { get; set; } = new List<Current_Point>();

		public Current_Stroke() { }
	}
}
