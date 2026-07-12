namespace LocalStackApp.Models;

public record CreateLambdaFunctionRequest(
    string FunctionName,
    string Runtime,
    string Role,
    string Handler,
    string ZipFileBase64,
    string? Description = null,
    int MemorySize = 128,
    int Timeout = 30,
    Dictionary<string, string>? Environment = null);

public record LambdaFunctionInfo(
    string FunctionName,
    string? FunctionArn,
    string? Runtime,
    string? Handler,
    string? State,
    long? CodeSize,
    string? Description,
    DateTime? LastModified);

public record InvokeLambdaRequest(
    string FunctionName,
    string Payload,
    string InvocationType = "RequestResponse");

public record InvokeLambdaResponse(
    int StatusCode,
    string? Payload,
    string? FunctionError,
    string? LogResult);

public record UpdateLambdaEnvRequest(string FunctionName, Dictionary<string, string> Variables);
