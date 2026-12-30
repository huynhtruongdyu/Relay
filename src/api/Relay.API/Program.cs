using Relay.API.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApiVersioningConfiguration();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi().WithDocumentPerVersion();
    app.MapScalarApiReference(options => {
        var descriptions = app.DescribeApiVersions();

        for (var index = 0; index < descriptions.Count; index++) {
            var description = descriptions[index];
            var isDefault = index == descriptions.Count - 1;
            options.AddDocument(description.GroupName, description.GroupName, isDefault: isDefault);
        }
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();