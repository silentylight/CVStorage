using BusinessLayer;
using DataAccessLayer;
using PresentationLayer.Authentication;
using PresentationLayer.Swagger;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddBusinessLogic();
builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddTokenAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();
var app = builder.Build();

app.Services.MigrateDatabase();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.UseOpenApi();
app.UseSwaggerUi();
app.Run();