using Microsoft.AspNetCore.SignalR;
using Whiteboard_WEB_Server.Models;

namespace Whiteboard_WEB_Server
{
	public class ChatHub : Hub
	{

		public async Task Sending_a_Message_to_Clients(string username, string message)
		{
			string username_temporarily = Context.ConnectionId.ToString();
			await Sending_a_Message_to_Server(username_temporarily, message);
			await this.Clients.All.SendAsync("Receive_a_Message_to_Clients", username, message);
		}

		public async Task Sending_a_Message_to_Server(string username, string message)
		{
			await this.Clients.All.SendAsync("Receive_a_Message_to_Server", username, message);
		}

		public async Task A_signal_that_a_new_client_has_connected()
		{
			string username_temporarily = Context.ConnectionId.ToString();
			await this.Clients.Others.SendAsync("Receive_a_Message_that_a_new_client_has_connected", username_temporarily);
			await Sending_a_Message_to_Server(username_temporarily, " was connected !!!!");
		}

		public async Task Signal_for_the_Android_client_that_the_line_has_ended()
		{
			await this.Clients.All.SendAsync("Receive_for_the_Android_client_that_the_line_has_ended");

		}

		public async Task Sending_a_Stroke_to_Clients(Current_Stroke currentStroke)
		{

			//Console.WriteLine(currentStroke.Color);
			//Console.WriteLine(currentStroke.Width);
			//Console.WriteLine(currentStroke.Points.Count);
			//currentStroke.Points.ForEach(x => Console.WriteLine("___ " + x.X + "   /   "+ x.Y));
			//Console.WriteLine("//////////////////////////////////////////////////////////");

				await this.Clients.Others.SendAsync("Receive_a_Stroke_to_Clients", currentStroke);
		}
	}

}
