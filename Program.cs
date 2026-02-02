using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()
    );
});


var app = builder.Build();

app.MapPost("/news", GetNewsScore);


static async Task<IResult> GetNewsScore(NewsScoreInput input)
{
    var measurementValidator = new MeasurementValidator();
    var inputValidator = new NewsScoreInputValidator(measurementValidator);

    var result = inputValidator.Validate(input);
    if (!result.IsValid)
    {
        var errors = result.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        return Results.ValidationProblem(errors);
    }


    return TypedResults.Ok(input.CalculateScore());
}

app.Run();
