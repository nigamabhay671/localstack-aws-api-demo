using Amazon.APIGateway;
using Amazon.AWSSupport;
using Amazon.CertificateManager;
using Amazon.CloudFormation;
using Amazon.CloudWatch;
using Amazon.CloudWatchLogs;
using Amazon.ConfigService;
using Amazon.DynamoDBv2;
using Amazon.EC2;
using Amazon.Elasticsearch;
using Amazon.EventBridge;
using Amazon.IdentityManagement;
using Amazon.Kinesis;
using Amazon.KinesisFirehose;
using Amazon.KeyManagementService;
using Amazon.Lambda;
using Amazon.OpenSearchService;
using Amazon.Redshift;
using Amazon.ResourceGroups;
using Amazon.ResourceGroupsTaggingAPI;
using Amazon.Route53;
using Amazon.Route53Resolver;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3Control;
using Amazon.Scheduler;
using Amazon.SecurityToken;
using Amazon.SecretsManager;
using Amazon.SimpleEmail;
using Amazon.SimpleNotificationService;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleWorkflow;
using Amazon.SQS;
using Amazon.StepFunctions;
using Amazon.TranscribeService;
using LocalStackApp.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ── LocalStack settings ───────────────────────────────────────────────────────
var localStackUrl = builder.Configuration["LocalStack:ServiceUrl"] ?? "http://localhost:4566";
var region        = builder.Configuration["LocalStack:Region"]     ?? "us-east-1";
var accessKey     = builder.Configuration["LocalStack:AccessKey"]  ?? "test";
var secretKey     = builder.Configuration["LocalStack:SecretKey"]  ?? "test";

var creds = new BasicAWSCredentials(accessKey, secretKey);

// Helper – build a config object for every service pointing at LocalStack
static T MakeConfig<T>(string url, string region) where T : Amazon.Runtime.ClientConfig, new()
{
    var c = new T { ServiceURL = url, UseHttp = true, AuthenticationRegion = region };
    return c;
}

// ── Already implemented ───────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonSecretsManager>(_ => new AmazonSecretsManagerClient(creds, MakeConfig<AmazonSecretsManagerConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonSQS>(_ => new AmazonSQSClient(creds, MakeConfig<AmazonSQSConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonEventBridge>(_ => new AmazonEventBridgeClient(creds, MakeConfig<AmazonEventBridgeConfig>(localStackUrl, region)));

// ── Storage ───────────────────────────────────────────────────────────────────
var s3Cfg = new AmazonS3Config { ServiceURL = localStackUrl, UseHttp = true, AuthenticationRegion = region, ForcePathStyle = true };
builder.Services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(creds, s3Cfg));
builder.Services.AddSingleton<IAmazonDynamoDB>(_ => new AmazonDynamoDBClient(creds, MakeConfig<AmazonDynamoDBConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonS3Control>(_ => new AmazonS3ControlClient(creds, MakeConfig<AmazonS3ControlConfig>(localStackUrl, region)));

// ── Messaging ─────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonSimpleNotificationService>(_ => new AmazonSimpleNotificationServiceClient(creds, MakeConfig<AmazonSimpleNotificationServiceConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonKinesis>(_ => new AmazonKinesisClient(creds, MakeConfig<AmazonKinesisConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonKinesisFirehose>(_ => new AmazonKinesisFirehoseClient(creds, MakeConfig<AmazonKinesisFirehoseConfig>(localStackUrl, region)));

// ── Compute ───────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonLambda>(_ => new AmazonLambdaClient(creds, MakeConfig<AmazonLambdaConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonStepFunctions>(_ => new AmazonStepFunctionsClient(creds, MakeConfig<AmazonStepFunctionsConfig>(localStackUrl, region)));

// ── Security ──────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonKeyManagementService>(_ => new AmazonKeyManagementServiceClient(creds, MakeConfig<AmazonKeyManagementServiceConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonIdentityManagementService>(_ => new AmazonIdentityManagementServiceClient(creds, MakeConfig<AmazonIdentityManagementServiceConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonSecurityTokenService>(_ => new AmazonSecurityTokenServiceClient(creds, MakeConfig<AmazonSecurityTokenServiceConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonCertificateManager>(_ => new AmazonCertificateManagerClient(creds, MakeConfig<AmazonCertificateManagerConfig>(localStackUrl, region)));

// ── Monitoring ────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonCloudWatch>(_ => new AmazonCloudWatchClient(creds, MakeConfig<AmazonCloudWatchConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonCloudWatchLogs>(_ => new AmazonCloudWatchLogsClient(creds, MakeConfig<AmazonCloudWatchLogsConfig>(localStackUrl, region)));

// ── Configuration ─────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonSimpleSystemsManagement>(_ => new AmazonSimpleSystemsManagementClient(creds, MakeConfig<AmazonSimpleSystemsManagementConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonConfigService>(_ => new AmazonConfigServiceClient(creds, MakeConfig<AmazonConfigServiceConfig>(localStackUrl, region)));

// ── Email ─────────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonSimpleEmailService>(_ => new AmazonSimpleEmailServiceClient(creds, MakeConfig<AmazonSimpleEmailServiceConfig>(localStackUrl, region)));

// ── API Management ────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonAPIGateway>(_ => new AmazonAPIGatewayClient(creds, MakeConfig<AmazonAPIGatewayConfig>(localStackUrl, region)));

// ── Infrastructure ────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonCloudFormation>(_ => new AmazonCloudFormationClient(creds, MakeConfig<AmazonCloudFormationConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonEC2>(_ => new AmazonEC2Client(creds, MakeConfig<AmazonEC2Config>(localStackUrl, region)));

// ── Databases ─────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonRedshift>(_ => new AmazonRedshiftClient(creds, MakeConfig<AmazonRedshiftConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonElasticsearch>(_ => new AmazonElasticsearchClient(creds, MakeConfig<AmazonElasticsearchConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonOpenSearchService>(_ => new AmazonOpenSearchServiceClient(creds, MakeConfig<AmazonOpenSearchServiceConfig>(localStackUrl, region)));

// ── Networking ────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonRoute53>(_ => new AmazonRoute53Client(creds, MakeConfig<AmazonRoute53Config>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonRoute53Resolver>(_ => new AmazonRoute53ResolverClient(creds, MakeConfig<AmazonRoute53ResolverConfig>(localStackUrl, region)));

// ── Resource Management ───────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonResourceGroups>(_ => new AmazonResourceGroupsClient(creds, MakeConfig<AmazonResourceGroupsConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonResourceGroupsTaggingAPI>(_ => new AmazonResourceGroupsTaggingAPIClient(creds, MakeConfig<AmazonResourceGroupsTaggingAPIConfig>(localStackUrl, region)));

// ── Scheduling ────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonScheduler>(_ => new AmazonSchedulerClient(creds, MakeConfig<AmazonSchedulerConfig>(localStackUrl, region)));

// ── Other ─────────────────────────────────────────────────────────────────────
builder.Services.AddSingleton<IAmazonTranscribeService>(_ => new AmazonTranscribeServiceClient(creds, MakeConfig<AmazonTranscribeServiceConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonSimpleWorkflow>(_ => new AmazonSimpleWorkflowClient(creds, MakeConfig<AmazonSimpleWorkflowConfig>(localStackUrl, region)));
builder.Services.AddSingleton<IAmazonAWSSupport>(_ => new AmazonAWSSupportClient(creds, MakeConfig<AmazonAWSSupportConfig>(localStackUrl, region)));

// ── Health (HTTP client) ──────────────────────────────────────────────────────
builder.Services.AddHttpClient<ILocalStackHealthService, LocalStackHealthService>(client =>
{
    client.BaseAddress = new Uri(localStackUrl);
    client.Timeout     = TimeSpan.FromSeconds(10);
});

// ── Application services ──────────────────────────────────────────────────────
builder.Services.AddScoped<ISecretsManagerService, SecretsManagerService>();
builder.Services.AddScoped<ISqsService, SqsService>();
builder.Services.AddScoped<IEventBridgeService, EventBridgeService>();
builder.Services.AddScoped<IS3Service, S3Service>();
builder.Services.AddScoped<IDynamoDbService, DynamoDbService>();
builder.Services.AddScoped<ISnsService, SnsService>();
builder.Services.AddScoped<IKmsService, KmsService>();
builder.Services.AddScoped<IIamService, IamService>();
builder.Services.AddScoped<ILambdaService, LambdaService>();
builder.Services.AddScoped<ICloudWatchService, CloudWatchService>();
builder.Services.AddScoped<ICloudWatchLogsService, CloudWatchLogsService>();
builder.Services.AddScoped<ISsmService, SsmService>();
builder.Services.AddScoped<IStsService, StsService>();
builder.Services.AddScoped<IKinesisService, KinesisService>();
builder.Services.AddScoped<IFirehoseService, FirehoseService>();
builder.Services.AddScoped<IStepFunctionsService, StepFunctionsService>();
builder.Services.AddScoped<IApiGatewayService, ApiGatewayService>();
builder.Services.AddScoped<ISesService, SesService>();
builder.Services.AddScoped<IAcmService, AcmService>();
builder.Services.AddScoped<IRoute53Service, Route53Service>();
builder.Services.AddScoped<ISchedulerService, SchedulerService>();
builder.Services.AddScoped<ICloudFormationService, CloudFormationService>();
builder.Services.AddScoped<IEc2Service, Ec2Service>();
builder.Services.AddScoped<IOpenSearchService, LocalStackApp.Services.OpenSearchService>();
builder.Services.AddScoped<IElasticsearchService, ElasticsearchService>();
builder.Services.AddScoped<IRedshiftService, RedshiftService>();
builder.Services.AddScoped<IResourceGroupsService, ResourceGroupsService>();
builder.Services.AddScoped<IResourceGroupsTaggingService, ResourceGroupsTaggingService>();
builder.Services.AddScoped<IRoute53ResolverService, Route53ResolverService>();
builder.Services.AddScoped<IS3ControlService, S3ControlService>();
builder.Services.AddScoped<ITranscribeService, LocalStackApp.Services.TranscribeService>();
builder.Services.AddScoped<ISwfService, SwfService>();
builder.Services.AddScoped<ISupportService, SupportService>();
builder.Services.AddScoped<IAwsConfigService, AwsConfigService>();

// ── Build ─────────────────────────────────────────────────────────────────────
var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.Title = "LocalStack Demo API — All Services";
    options.Theme = ScalarTheme.DeepSpace;
});

app.MapControllers();

app.Run();

