using Amazon.Lambda;
using LocalStackApp.Models;
using System.Text;

namespace LocalStackApp.Services;

public class LambdaService(IAmazonLambda lambda, ILogger<LambdaService> logger) : ILambdaService
{
    public async Task<LambdaFunctionInfo> CreateFunctionAsync(CreateLambdaFunctionRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating Lambda function: {Name}", request.FunctionName);
        var zip = new MemoryStream(Convert.FromBase64String(request.ZipFileBase64));
        var req = new Amazon.Lambda.Model.CreateFunctionRequest
        {
            FunctionName = request.FunctionName,
            Runtime      = Amazon.Lambda.Runtime.FindValue(request.Runtime),
            Role         = request.Role,
            Handler      = request.Handler,
            Description  = request.Description,
            MemorySize   = request.MemorySize,
            Timeout      = request.Timeout,
            Code         = new Amazon.Lambda.Model.FunctionCode { ZipFile = zip }
        };
        if (request.Environment?.Count > 0)
            req.Environment = new Amazon.Lambda.Model.Environment { Variables = request.Environment };
        var r = await lambda.CreateFunctionAsync(req, ct);
        return new LambdaFunctionInfo(r.FunctionName, r.FunctionArn, r.Runtime?.Value, r.Handler, r.State?.Value, r.CodeSize, r.Description, r.LastModified is not null ? DateTime.Parse(r.LastModified) : null);
    }

    public async Task<List<LambdaFunctionInfo>> ListFunctionsAsync(CancellationToken ct = default)
    {
        var r = await lambda.ListFunctionsAsync(new Amazon.Lambda.Model.ListFunctionsRequest(), ct);
        return r.Functions.Select(MapFunctionConfig).ToList();
    }

    public async Task<LambdaFunctionInfo> GetFunctionAsync(string functionName, CancellationToken ct = default)
    {
        var r = await lambda.GetFunctionAsync(new Amazon.Lambda.Model.GetFunctionRequest { FunctionName = functionName }, ct);
        return MapFunctionConfig(r.Configuration);
    }

    public async Task<InvokeLambdaResponse> InvokeAsync(InvokeLambdaRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Invoking Lambda: {Name}", request.FunctionName);
        var r = await lambda.InvokeAsync(new Amazon.Lambda.Model.InvokeRequest
        {
            FunctionName   = request.FunctionName,
            Payload        = request.Payload,
            InvocationType = Amazon.Lambda.InvocationType.FindValue(request.InvocationType)
        }, ct);
        string? payload = null;
        if (r.Payload?.Length > 0)
        {
            using var reader = new StreamReader(r.Payload);
            payload = await reader.ReadToEndAsync(ct);
        }
        string? logResult = r.LogResult is not null
            ? Encoding.UTF8.GetString(Convert.FromBase64String(r.LogResult))
            : null;
        return new InvokeLambdaResponse(r.StatusCode, payload, r.FunctionError, logResult);
    }

    public async Task UpdateEnvironmentAsync(UpdateLambdaEnvRequest request, CancellationToken ct = default)
    {
        await lambda.UpdateFunctionConfigurationAsync(new Amazon.Lambda.Model.UpdateFunctionConfigurationRequest
        {
            FunctionName = request.FunctionName,
            Environment  = new Amazon.Lambda.Model.Environment { Variables = request.Variables }
        }, ct);
    }

    public async Task DeleteFunctionAsync(string functionName, CancellationToken ct = default)
    {
        await lambda.DeleteFunctionAsync(new Amazon.Lambda.Model.DeleteFunctionRequest { FunctionName = functionName }, ct);
    }

    private static LambdaFunctionInfo MapFunction(Amazon.Lambda.Model.FunctionConfiguration c) =>
        new(c.FunctionName, c.FunctionArn, c.Runtime?.Value, c.Handler, c.State?.Value, c.CodeSize, c.Description, c.LastModified is not null ? DateTime.Parse(c.LastModified) : null);

    private static LambdaFunctionInfo MapFunctionConfig(Amazon.Lambda.Model.FunctionConfiguration c) => MapFunction(c);
}
