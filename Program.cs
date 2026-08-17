using RecordApi.Models;
using RecordApi.Services;

var builder = WebApplication.CreateBuilder(args);

var myAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: myAllowSpecificOrigins,
    policy =>
    {
        policy.WithOrigins("http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});


builder.Services.AddSingleton<RecordService>();
var app = builder.Build();

app.UseRouting();
app.UseCors(myAllowSpecificOrigins);

app.MapGet("/api/records", (RecordService service) =>
{
    return Results.Ok(service.GetAllRecords());
});

app.MapGet("/api/records/{id}", (int id, RecordService service) =>
{
    var record = service.GetRecordById(id);
    return record == null ? Results.NotFound() : Results.Ok(record);
});

app.MapPut("/api/records/{id}", (int id, UpdateRecordRequest request, RecordService service) =>
{
    var record = service.GetRecordById(id);
    if (record == null) return Results.NotFound();
    
    var updatedRecord = new Record(id, request.Name, request.Category, request.Status, request.Description);
    var result = service.UpdateRecord(id, updatedRecord);
    
    return result == null ? Results.NotFound() : Results.Ok(result);
});

app.Run();
