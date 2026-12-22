using Microsoft.AspNetCore.SignalR;
using Whiteboard_WEB_Server.Models;

namespace Whiteboard_WEB_Server
{
	public class ChatHub : Hub
	{


		public async Task Sending_a_Message_to_Clients(string username, string message)
		{
			await Sending_a_Message_to_Server(username, message);
			await this.Clients.All.SendAsync("Receive_a_Message_to_Clients", username, message);
		}

		public async Task Sending_a_Message_to_Server(string username, string message)
		{
			await this.Clients.All.SendAsync("Receive_a_Message_to_Server", username, message);
		}

		public async Task Sending_a_Stroke_to_Clients(Current_Stroke currentStroke)
		{
			Console.WriteLine(currentStroke.Points.Count);
				await this.Clients.Others.SendAsync("Receive_a_Stroke_to_Clients", currentStroke);
		}
	}

}
