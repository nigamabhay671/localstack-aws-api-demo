using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IDynamoDbService
{
    Task<DynamoTableInfo> CreateTableAsync(CreateDynamoTableRequest request, CancellationToken ct = default);
    Task<List<string>> ListTablesAsync(CancellationToken ct = default);
    Task<DynamoTableInfo> DescribeTableAsync(string tableName, CancellationToken ct = default);
    Task PutItemAsync(DynamoPutItemRequest request, CancellationToken ct = default);
    Task<DynamoGetItemResponse> GetItemAsync(DynamoGetItemRequest request, CancellationToken ct = default);
    Task<DynamoItemsResponse> ScanAsync(DynamoScanRequest request, CancellationToken ct = default);
    Task DeleteItemAsync(DynamoDeleteItemRequest request, CancellationToken ct = default);
    Task DeleteTableAsync(string tableName, CancellationToken ct = default);
}
