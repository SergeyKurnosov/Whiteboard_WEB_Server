namespace Whiteboard_WEB_Server.Models
{
	public class Current_Stroke
	{
		public string Color { get; set; } = "";
		public int Width { get; set; } = 0;
		public List<Current_Point> Points { get; set; } = new List<Current_Point>();
	}
}
