# 🚀 LocalStack Demo API (.NET 10)

> A production-ready ASP.NET Core 10 Web API for interacting with AWS services running on LocalStack.

![.NET](https://img.shields.io/badge/.NET-10-blueviolet)
![AWS](https://img.shields.io/badge/AWS-LocalStack-orange)
![License](https://img.shields.io/badge/License-MIT-green)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20Linux%20%7C%20macOS-blue)

[![.NET CI](https://github.com/nigamabhay671/localstack-aws-api-demo/actions/workflows/dotnet.yml/badge.svg)](https://github.com/nigamabhay671/localstack-aws-api-demo/actions/workflows/dotnet.yml)

---

## 📖 Overview

This project provides a comprehensive **ASP.NET Core 10 Web API** that exposes **140+ REST endpoints** to interact with AWS services hosted in **LocalStack**.

Developers can build, test, and automate cloud applications locally without requiring an AWS account or incurring AWS costs.

Whether you're learning AWS, building microservices, or preparing for cloud interviews, this project provides a complete local AWS development environment.

---

# ✨ Features

- ✅ ASP.NET Core 10
- ✅ RESTful APIs
- ✅ AWS SDK for .NET
- ✅ LocalStack Integration
- ✅ Docker Support
- ✅ Podman Support
- ✅ OpenAPI Documentation
- ✅ Scalar API UI
- ✅ Dependency Injection
- ✅ Clean Architecture
- ✅ Configuration Driven
- ✅ Production Ready Code Structure

---

# ☁️ Supported AWS Services

### Storage
- Amazon S3
- S3 Control
- DynamoDB

### Messaging
- Amazon SQS
- Amazon SNS
- EventBridge
- Kinesis
- Firehose

### Compute
- AWS Lambda
- Step Functions

### Security
- Secrets Manager
- AWS KMS
- IAM
- STS
- ACM

### Monitoring
- CloudWatch
- CloudWatch Logs

### Configuration
- Systems Manager Parameter Store
- AWS Config

### Infrastructure
- CloudFormation
- EC2

### Networking
- Route53
- Route53 Resolver

### API Management
- API Gateway

### Analytics
- OpenSearch
- Elasticsearch
- Redshift

### Other
- SES
- Scheduler
- Resource Groups
- Resource Tagging
- Transcribe
- SWF
- AWS Support

---

# 🚀 Getting Started

## Clone Repository

```bash
git clone https://github.com/<your-username>/localstack-dotnet-api.git

cd localstack-dotnet-api
```

---

# Start LocalStack

### Docker

```bash
docker run -d \
--name localstack \
-p 4566:4566 \
localstack/localstack:latest
```

### Podman

```bash
podman run -d \
--name localstack \
-p 4566:4566 \
docker.io/localstack/localstack:4.5
```

Verify LocalStack

```
http://localhost:4566/_localstack/health
```

---

# Run the API

```bash
dotnet restore

dotnet build

dotnet run
```

---

# API Documentation

After running the application

```
http://localhost:5000/scalar/v1
```

Explore all endpoints directly from the interactive API documentation.

---

# Project Structure

```
LocalStackApp
│
├── Controllers
├── Services
├── Models
├── Configuration
├── Extensions
├── Middleware
├── Program.cs
├── appsettings.json
└── docker-compose.yml
```

---

# Technologies Used

- ASP.NET Core 10
- C#
- AWS SDK for .NET
- LocalStack
- Docker
- Podman
- OpenAPI
- Scalar
- Dependency Injection
- REST API

---

# Example Use Cases

- Local AWS Development
- Cloud-native Applications
- Microservices
- Integration Testing
- Learning AWS Services
- Interview Preparation
- API Prototyping

---

# Why LocalStack?

✔ No AWS Account Required

✔ Zero AWS Cost

✔ Fast Development

✔ Offline Development

✔ Integration Testing

✔ CI/CD Friendly

---

# Future Improvements

- Authentication & Authorization
- Terraform Integration
- AWS CDK Support
- xUnit Integration Tests
- GitHub Actions CI/CD
- Kubernetes Deployment
- Docker Compose Samples

---

# Contributing

Contributions are welcome!

Feel free to fork the repository, create a feature branch, and submit a pull request.

---

# License

MIT License

---

## ⭐ Support

If you found this project useful:

⭐ Star this repository

🍴 Fork it

📢 Share it with the community

---

## 👨‍💻 Author

**Abhay Nigam**

Senior Software Engineer

- .NET
- ASP.NET Core
- Azure
- AWS
- Microservices
- Cloud Native Applications

---

## GitHub Topics

```
dotnet
dotnet10
aspnetcore
csharp
aws
aws-sdk
localstack
docker
podman
microservices
rest-api
s3
sqs
sns
lambda
dynamodb
cloudformation
eventbridge
kinesis
openapi
scalar
```
