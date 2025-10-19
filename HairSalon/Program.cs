using HairSalon.Services.Hairdressings;
using HairSalon.Services.Records;
using HairSalon.Services.Stylists;
using HairSalon.Stores;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ƒобавление singleton-классов дл€ хранени€ данных in-memory
builder.Services.AddSingleton<StylistStore>();
builder.Services.AddSingleton<HairdressingStore>();
builder.Services.AddSingleton<RecordStore>();

builder.Services.AddSingleton<IStylistService, StylistService>();
builder.Services.AddSingleton<IHairdressingService, HairdressingService>();
builder.Services.AddSingleton<IRecordService, RecordService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
