using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ILambdaService
{
    Task<LambdaFunctionInfo> CreateFunctionAsync(CreateLambdaFunctionRequest request, CancellationToken ct = default);
    Task<List<LambdaFunctionInfo>> ListFunctionsAsync(CancellationToken ct = default);
    Task<LambdaFunctionInfo> GetFunctionAsync(string functionName, CancellationToken ct = default);
    Task<InvokeLambdaResponse> InvokeAsync(InvokeLambdaRequest request, CancellationToken ct = default);
    Task UpdateEnvironmentAsync(UpdateLambdaEnvRequest request, CancellationToken ct = default);
    Task DeleteFunctionAsync(string functionName, CancellationToken ct = default);
}
