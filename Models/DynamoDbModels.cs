namespace LocalStackApp.Models;

public record CreateDynamoTableRequest(
    string TableName,
    string PartitionKeyName,
    string PartitionKeyType = "S",
    string? SortKeyName = null,
    string SortKeyType = "S",
    long ReadCapacity = 5,
    long WriteCapacity = 5);

public record DynamoTableInfo(string TableName, string? Status, long? ItemCount, string? Arn);

public record DynamoPutItemRequest(string TableName, Dictionary<string, object> Item);
public record DynamoGetItemRequest(string TableName, Dictionary<string, object> Key);
public record DynamoGetItemResponse(Dictionary<string, object>? Item, bool Found);
public record DynamoQueryRequest(string TableName, string KeyConditionExpression, Dictionary<string, object> ExpressionValues, string? FilterExpression = null, int Limit = 100);
public record DynamoScanRequest(string TableName, string? FilterExpression = null, Dictionary<string, object>? ExpressionValues = null, int Limit = 100);
public record DynamoItemsResponse(List<Dictionary<string, object>> Items, int Count);
public record DynamoDeleteItemRequest(string TableName, Dictionary<string, object> Key);
