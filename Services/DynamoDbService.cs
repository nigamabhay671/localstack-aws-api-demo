using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class DynamoDbService(IAmazonDynamoDB dynamo, ILogger<DynamoDbService> logger) : IDynamoDbService
{
    public async Task<DynamoTableInfo> CreateTableAsync(CreateDynamoTableRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating DynamoDB table: {Table}", request.TableName);
        var keys = new List<KeySchemaElement>
        {
            new() { AttributeName = request.PartitionKeyName, KeyType = KeyType.HASH }
        };
        var attrs = new List<AttributeDefinition>
        {
            new() { AttributeName = request.PartitionKeyName, AttributeType = new ScalarAttributeType(request.PartitionKeyType) }
        };
        if (request.SortKeyName is not null)
        {
            keys.Add(new KeySchemaElement { AttributeName = request.SortKeyName, KeyType = KeyType.RANGE });
            attrs.Add(new AttributeDefinition { AttributeName = request.SortKeyName, AttributeType = new ScalarAttributeType(request.SortKeyType) });
        }
        var r = await dynamo.CreateTableAsync(new CreateTableRequest
        {
            TableName            = request.TableName,
            KeySchema            = keys,
            AttributeDefinitions = attrs,
            BillingMode          = BillingMode.PAY_PER_REQUEST
        }, ct);
        var t = r.TableDescription;
        return new DynamoTableInfo(t.TableName, t.TableStatus?.Value, t.ItemCount, t.TableArn);
    }

    public async Task<List<string>> ListTablesAsync(CancellationToken ct = default)
    {
        var r = await dynamo.ListTablesAsync(ct);
        return r.TableNames;
    }

    public async Task<DynamoTableInfo> DescribeTableAsync(string tableName, CancellationToken ct = default)
    {
        var r = await dynamo.DescribeTableAsync(tableName, ct);
        var t = r.Table;
        return new DynamoTableInfo(t.TableName, t.TableStatus?.Value, t.ItemCount, t.TableArn);
    }

    public async Task PutItemAsync(DynamoPutItemRequest request, CancellationToken ct = default)
    {
        await dynamo.PutItemAsync(new PutItemRequest
        {
            TableName = request.TableName,
            Item      = ToAttributeMap(request.Item)
        }, ct);
    }

    public async Task<DynamoGetItemResponse> GetItemAsync(DynamoGetItemRequest request, CancellationToken ct = default)
    {
        var r = await dynamo.GetItemAsync(new GetItemRequest
        {
            TableName = request.TableName,
            Key       = ToAttributeMap(request.Key)
        }, ct);
        if (!r.IsItemSet) return new DynamoGetItemResponse(null, false);
        return new DynamoGetItemResponse(FromAttributeMap(r.Item), true);
    }

    public async Task<DynamoItemsResponse> ScanAsync(DynamoScanRequest request, CancellationToken ct = default)
    {
        var req = new ScanRequest { TableName = request.TableName, Limit = request.Limit };
        if (request.FilterExpression is not null)
        {
            req.FilterExpression = request.FilterExpression;
            if (request.ExpressionValues is not null)
                req.ExpressionAttributeValues = ToAttributeMap(request.ExpressionValues);
        }
        var r = await dynamo.ScanAsync(req, ct);
        return new DynamoItemsResponse(r.Items.Select(FromAttributeMap).ToList(), r.Count);
    }

    public async Task DeleteItemAsync(DynamoDeleteItemRequest request, CancellationToken ct = default)
    {
        await dynamo.DeleteItemAsync(new DeleteItemRequest
        {
            TableName = request.TableName,
            Key       = ToAttributeMap(request.Key)
        }, ct);
    }

    public async Task DeleteTableAsync(string tableName, CancellationToken ct = default)
    {
        logger.LogInformation("Deleting table: {Table}", tableName);
        await dynamo.DeleteTableAsync(tableName, ct);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private static Dictionary<string, AttributeValue> ToAttributeMap(Dictionary<string, object> source) =>
        source.ToDictionary(kv => kv.Key, kv => ToAttributeValue(kv.Value));

    private static AttributeValue ToAttributeValue(object value) => value switch
    {
        string s    => new AttributeValue { S = s },
        bool b      => new AttributeValue { BOOL = b },
        int i       => new AttributeValue { N = i.ToString() },
        long l      => new AttributeValue { N = l.ToString() },
        double d    => new AttributeValue { N = d.ToString() },
        decimal dec => new AttributeValue { N = dec.ToString() },
        _           => new AttributeValue { S = value.ToString() ?? "" }
    };

    private static Dictionary<string, object> FromAttributeMap(Dictionary<string, AttributeValue> source) =>
        source.ToDictionary(kv => kv.Key, kv => FromAttributeValue(kv.Value));

    private static object FromAttributeValue(AttributeValue av)
    {
        if (av.S is not null)    return av.S;
        if (av.N is not null)    return av.N;
        if (av.BOOL)             return av.BOOL;
        if (av.SS.Count > 0)     return av.SS;
        return "";
    }
}
