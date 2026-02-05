using FluentValidation;
using NursingHomeApi.Models;
using NursingHomeApi.Validators;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false)
    );
});
builder.Services.AddScoped<IValidator<MeasurementDto>, MeasurementDtoValidator>();
builder.Services.AddScoped<IValidator<NewsScoreInputDto>, NewsScoreInputDtoValidator>();

var app = builder.Build();
app.MapPost("/news", GetNewsScore);

static IResult GetNewsScore(NewsScoreInputDto inputDto, IValidator<NewsScoreInputDto> inputValidator)
{
    var result = inputValidator.Validate(inputDto);
    if (!result.IsValid)
    {
        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        return Results.ValidationProblem(errors);
    }

    try
    {
        var newsScore = NewsScoreInput.FromDto(inputDto).GetScore();
        return TypedResults.Ok(new NewsScoreDto(newsScore));
    }
    catch (ArgumentException ex)
    {
        return Results.Problem(
            detail: ex.Message,
            statusCode: 400,
            title: "Invalid input"
        );
    }
}

app.Run();
