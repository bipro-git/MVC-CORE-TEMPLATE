# 🚀 ASP.NET Core MVC Template

A comprehensive, production-ready ASP.NET Core MVC template with modern best practices, performance optimizations, and enterprise-grade features.

## ✨ Features

### 🏗️ Architecture
- **Clean Architecture** with proper separation of concerns
- **SOLID Principles** implementation
- **Dependency Injection** with proper lifetime management
- **Repository Pattern** with Unit of Work
- **CQRS-ready** structure

### 🔒 Security
- **JWT Authentication** with Bearer tokens
- **Rate Limiting** to prevent abuse
- **Security Headers** (XSS, CSRF, Content Security Policy)
- **CORS** configuration
- **HTTPS** enforcement
- **Input Validation** with FluentValidation

### 📊 Monitoring & Logging
- **Structured Logging** with Serilog
- **Health Checks** for database and memory
- **Correlation IDs** for request tracking
- **Seq** integration for log aggregation
- **Performance Monitoring**

### 🚀 Performance
- **Response Compression** (Gzip/Brotli)
- **Response Caching**
- **Memory Caching** with Redis support
- **Async/Await** throughout
- **Connection Pooling**

### 📚 API Features
- **Swagger/OpenAPI** documentation
- **API Versioning** support
- **RESTful** design principles
- **Comprehensive Error Handling**
- **Request/Response Logging**

### 🧪 Testing Ready
- **Unit Test** project structure
- **Integration Test** setup
- **Mock** configurations
- **Test Data** builders

## 🛠️ Technology Stack

- **.NET 8.0** - Latest LTS version
- **ASP.NET Core MVC** - Web framework
- **Entity Framework Core 9.0** - ORM
- **SQL Server** - Primary database
- **Redis** - Caching (optional)
- **Serilog** - Structured logging
- **AutoMapper** - Object mapping
- **FluentValidation** - Input validation
- **Swagger** - API documentation
- **Seq** - Log aggregation

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code
- Redis (optional, for caching)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd MVCtemplate
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection strings**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Your-Connection-String-Here"
     }
   }
   ```

4. **Run database migrations**
   ```bash
   dotnet ef database update --project MVCtemplate.Infrastructure --startup-project MVCtemplate.Web
   ```

5. **Run the application**
   ```bash
   dotnet run --project MVCtemplate.Web
   ```

6. **Access the application**
   - Web UI: `https://localhost:7213`
   - API Documentation: `https://localhost:7213/swagger`
   - Health Checks: `https://localhost:7213/health`

## 📁 Project Structure

```
MVCtemplate/
├── MVCtemplate.Core/                 # Domain layer
│   └── Entities/                     # Domain entities
├── MVCtemplate.Application/          # Application layer
│   ├── DTOs/                         # Data Transfer Objects
│   ├── Interfaces/                   # Service interfaces
│   ├── Services/                     # Business logic
│   ├── Validators/                   # FluentValidation rules
│   └── Mappings/                     # AutoMapper profiles
├── MVCtemplate.Infrastructure/       # Infrastructure layer
│   ├── Data/                         # DbContext and configurations
│   ├── Repositories/                 # Data access implementations
│   └── DependencyInjection.cs        # Service registration
└── MVCtemplate.Web/                  # Presentation layer
    ├── Controllers/                  # MVC and API controllers
    ├── Views/                        # Razor views
    ├── Middlewares/                  # Custom middleware
    ├── Services/                     # Web-specific services
    └── Configuration/                # Settings and configurations
```

## ⚙️ Configuration

### Environment Variables
```bash
# Database
ConnectionStrings__DefaultConnection="Your-Connection-String"

# JWT
Jwt__Key="Your-Super-Secret-Key"
Jwt__Issuer="Your-App-Name"
Jwt__Audience="Your-Client-Name"

# Redis (optional)
Cache__UseRedis=true
Cache__RedisConnectionString="localhost:6379"

# Seq (optional)
Serilog__SeqUrl="http://localhost:5341"
```

### Docker Support
```bash
# Build and run with Docker
docker-compose up --build
```

## 🧪 Testing

### Run Tests
```bash
# Unit tests
dotnet test MVCtemplate.Tests.Unit

# Integration tests
dotnet test MVCtemplate.Tests.Integration

# All tests
dotnet test
```

### Test Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 📊 Monitoring

### Health Checks
- **Database**: `GET /health/database`
- **Memory**: `GET /health/memory`
- **Overall**: `GET /health`

### Logging
- **Console**: Structured JSON logs
- **File**: Rolling file logs in `logs/` directory
- **Seq**: Centralized log aggregation (optional)

## 🔧 Development

### Code Quality
- **EditorConfig** for consistent formatting
- **Nullable reference types** enabled
- **Implicit usings** enabled
- **Global usings** for common namespaces

### Performance Tips
1. Use `async/await` for I/O operations
2. Implement caching for frequently accessed data
3. Use connection pooling
4. Enable response compression
5. Monitor memory usage and GC pressure

## 🚀 Deployment

### Production Checklist
- [ ] Update connection strings
- [ ] Configure JWT secrets
- [ ] Set up Redis (if using)
- [ ] Configure Seq (if using)
- [ ] Set up monitoring
- [ ] Configure HTTPS certificates
- [ ] Set up CI/CD pipeline
- [ ] Configure logging levels

### Docker Deployment
```bash
# Build production image
docker build -t mvc-template:latest .

# Run container
docker run -p 8080:80 mvc-template:latest
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- ASP.NET Core team for the excellent framework
- Clean Architecture principles by Uncle Bob
- Community contributors and best practices

## 📞 Support

For questions and support:
- Create an issue in the repository
- Check the documentation
- Review the examples

---

**Happy Coding! 🎉**
