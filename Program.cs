using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using StudentApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    {
        // Messages for route/query values like /api/students/abc
        options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
            (value, field) => $"{field} must be a valid number");

        options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
            field => $"{field} must be a valid number");
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var first = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .OrderByDescending(e => e.Key.StartsWith("$")) // JSON type errors first
                .SelectMany(e => e.Value!.Errors.Select(err => (e.Key, Error: err)))
                .FirstOrDefault();

            var message = first.Error is null
                ? "Invalid request"
                : BuildMessage(first.Key, first.Error);

            return new BadRequestObjectResult(ApiResponse<object>.Fail(message));
        };
    });

builder.Services.AddOpenApi();

builder.Services.AddSingleton<IStudentService, StudentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

static string BuildMessage(string key, ModelError error)
{
    // Body is not valid JSON at all
    if (key == "$")
        return "Request body is not valid JSON";

    // Type mismatch errors have keys like "$.courseId"
    if (key.StartsWith("$."))
    {
        var field = key[2..];
        var raw = error.ErrorMessage;

        if (raw.Contains("System.Int32") || raw.Contains("System.Int64") || raw.Contains("System.Int16"))
            return $"{field} must be a whole number";

        if (raw.Contains("System.Decimal") || raw.Contains("System.Double") || raw.Contains("System.Single"))
            return $"{field} must be a number";

        if (raw.Contains("System.String"))
            return $"{field} must be a string";

        if (raw.Contains("System.Boolean"))
            return $"{field} must be true or false";

        if (raw.Contains("System.DateTime"))
            return $"{field} must be a valid date";

        return $"{field} has an invalid value";
    }

    // [Required], [StringLength], route/query errors, etc.
    return error.ErrorMessage;
}