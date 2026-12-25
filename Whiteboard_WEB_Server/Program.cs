using Whiteboard_WEB_Server;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://192.168.100.106:5260", "https://192.168.100.106:7022");//!!!
builder.Services.AddCors(options =>
{
	options.AddPolicy("React", policy =>
	{
		policy
			.WithOrigins("http://localhost:52953")// ����� �������� �������� �� ���� ����������� ��� ����������
			.AllowAnyHeader()
			.AllowAnyMethod()
			.AllowCredentials();
	});
});
builder.Services.AddSignalR(options =>
{
	options.EnableDetailedErrors = true;
})
	 .AddJsonProtocol()
	.AddMessagePackProtocol();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("React");
app.MapHub<ChatHub>("/chat");
app.Run();
