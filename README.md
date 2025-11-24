# IoC Monitor

Sistema de monitoramento IoT em tempo real para ingestão, processamento e análise de telemetria de dispositivos industriais.

## 🏗️ Arquitetura

Sistema distribuído baseado em microserviços com arquitetura orientada a eventos:

- **Clean Architecture** com separação clara de responsabilidades
- **CQRS Pattern** com MediatR para segregação de comandos e consultas
- **Event-Driven Architecture** com RabbitMQ para processamento assíncrono
- **Dual Database Strategy**: SQL Server (relacional) + Cassandra (time-series)
- **Idempotency Pattern** para garantir processamento seguro de telemetria

### Componentes

```
┌─────────────────┐      ┌──────────────┐      ┌─────────────────┐
│  Ingestion API  │─────▶│   RabbitMQ   │─────▶│    Processor    │
│   (REST API)    │      │  (Message    │      │   (Consumer)    │
└─────────────────┘      │   Broker)    │      └─────────────────┘
                         └──────────────┘               │
                                                        ▼
┌─────────────────┐                          ┌─────────────────┐
│   Metrics API   │                          │   SQL Server    │
│   (REST API)    │◀─────────────────────────│  + Cassandra    │
└─────────────────┘                          └─────────────────┘
```

## 📁 Estrutura do Projeto

```
src/
├── IocMonitor.Domain/              # Entidades, interfaces e lógica de negócio
├── IocMonitor.Application/         # Casos de uso (Commands, Queries, Handlers)
├── IocMonitor.Infrastructure/      # Implementações (Databases, Message Broker)
├── IocMonitor.IoC/                # Configuração de Injeção de Dependência
├── IocMonitor.Ingestion.Api/      # API REST para ingestão de telemetria
├── IocMonitor.Metrics.Api/        # API REST para consulta de métricas
└── IocMonitor.Ingestion.Processor/# Worker para processamento de mensagens
```

## 🚀 Tecnologias

### Core
- **.NET 10.0** - Framework
- **C# 13** - Linguagem

### Persistência
- **SQL Server 2022** - Dados relacionais (devices, rules, alerts)
- **Cassandra 4.1** - Dados de time-series (telemetria bruta, agregações)
- **Entity Framework Core 10** - ORM

### Mensageria
- **RabbitMQ 3.13** - Message broker
- **MassTransit 8.3** - Abstração de mensageria

### Patterns & Libraries
- **MediatR 12.4** - CQRS mediator
- **FluentValidation 11.11** - Validação de comandos

## ⚡ Quick Start

### Pré-requisitos
- Docker & Docker Compose
- .NET 10 SDK (apenas para desenvolvimento local)

### Executar com Docker

```bash
# Subir toda a infraestrutura e aplicações
docker-compose up -d

# Verificar status dos containers
docker ps

# Ver logs
docker-compose logs -f ingestion-api
docker-compose logs -f processor
```

### Serviços Disponíveis

| Serviço | URL | Credenciais |
|---------|-----|-------------|
| Ingestion API | http://localhost:5000 | - |
| Metrics API | http://localhost:5001 | - |
| RabbitMQ Management | http://localhost:15672 | admin / admin123 |
| SQL Server | localhost:1433 | sa / IocMonitor@2024 |
| Cassandra | localhost:9042 | - |

## 📊 Dados Seedados

O sistema inicializa automaticamente com dados de exemplo:

### Devices (11 dispositivos)
- 4x Temperature Sensors (Factory, Warehouse, Freezer, Office)
- 2x Pressure Sensors (Hydraulic, Pneumatic)
- 2x Vibration Sensors (Motor Room)
- 2x Energy Meters (Main, HVAC)
- 1x IoT Gateway

### Rules (9 regras de alerta)
- Alertas críticos para temperaturas > 80°C
- Alertas de pressão acima de thresholds
- Monitoramento de vibração em motores
- Controle de consumo energético

## 🧪 Testando a Aplicação

### Importar Collection do Postman

1. Abra o Postman
2. Import → File → Selecione `postman/IocMonitor.postman_collection.json`
3. Execute as requisições organizadas por cenário

### Cenários de Teste Disponíveis

1. **Query Devices** - Listar e buscar dispositivos
2. **Normal Ingestion** - Enviar telemetria com valores normais
3. **Alert Triggers** - Testar disparo de alertas (Critical/Warning)
4. **Idempotency** - Validar processamento idempotente
5. **Validation** - Testar validações de entrada
6. **Load Testing** - Testes de carga

Consulte `postman/TESTING_GUIDE.md` para detalhes completos.

## 🔌 API Endpoints

### Ingestion API

```http
POST /api/telemetry/ingest
Content-Type: application/json

{
  "deviceId": "550e8400-e29b-41d4-a716-446655440001",
  "timestamp": "2025-11-24T10:00:00Z",
  "metric": "temperature",
  "value": 85.0,
  "unit": "celsius",
  "metadata": {
    "sensor_status": "warning"
  }
}
```

### Metrics API

```http
GET /api/devices
GET /api/devices/{deviceId}
GET /weatherforecast
```

## 🔧 Configuração

### appsettings.json

```json
{
  "Database": {
    "SqlServer": {
      "ConnectionString": "Server=localhost,1433;Database=IocMonitorDb;User Id=sa;Password=IocMonitor@2024;TrustServerCertificate=true;",
      "CommandTimeout": 30,
      "EnableRetryOnFailure": true,
      "MaxRetryCount": 3
    },
    "Cassandra": {
      "ContactPoints": ["localhost"],
      "Port": 9042,
      "Keyspace": "iocmonitor",
      "LocalDatacenter": "dc1"
    }
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Port": 5672,
    "Username": "admin",
    "Password": "admin123",
    "VirtualHost": "/"
  }
}
```

## 🏛️ Padrões Arquiteturais

### SOLID Principles
- **Single Responsibility**: Cada handler tem uma responsabilidade única
- **Open/Closed**: Extensível via novos handlers sem modificar existentes
- **Liskov Substitution**: Interfaces bem definidas para substituibilidade
- **Interface Segregation**: `IQueryHandler`, `ICommandHandler`, `ITransactionalHandler`
- **Dependency Inversion**: Dependências via abstrações e DI

### Domain-Driven Design
- **Entities**: `DeviceEntity`, `RuleEntity`, `AlertEntity`, `TelemetryRaw`
- **Value Objects**: Enums tipados (`DeviceStatus`, `AlertSeverity`)
- **Aggregates**: Device como aggregate root
- **Domain Events**: Publicação via MassTransit

### Enterprise Patterns
- **Repository Pattern**: Abstraído via DbContext handlers
- **Unit of Work**: Transações via `ITransactionalHandler`
- **CQRS**: Separação de commands e queries
- **Event Sourcing**: Eventos de telemetria via message broker
- **Idempotency**: Cache em memória com TTL para evitar duplicação

## 📈 Monitoramento

### Verificar Telemetria no Cassandra

```bash
docker exec -it iocmonitor-cassandra cqlsh
```
```cql
USE iocmonitor;
SELECT * FROM telemetry_raw LIMIT 10;
```

### Verificar Alertas no SQL Server

Conecte via Azure Data Studio ou SSMS em `localhost:1433`:

```sql
USE IocMonitorDb;

SELECT 
    a.Id,
    d.Name as DeviceName,
    a.Metric,
    a.Value,
    a.TriggeredAt,
    r.Severity
FROM Alerts a
INNER JOIN Devices d ON a.DeviceId = d.DeviceId
INNER JOIN Rules r ON a.RuleId = r.Id
ORDER BY a.TriggeredAt DESC;
```

### Logs dos Containers

```bash
docker logs iocmonitor-ingestion-api -f
docker logs iocmonitor-ingestion-processor -f
docker logs iocmonitor-metrics-api -f
```

## 🔨 Desenvolvimento Local

### Build & Run

```bash
# Restaurar dependências
dotnet restore

# Build completo
dotnet build

# Rodar API de Ingestão
dotnet run --project src/IocMonitor.Ingestion.Api

# Rodar API de Métricas
dotnet run --project src/IocMonitor.Metrics.Api

# Rodar Processor
dotnet run --project src/IocMonitor.Ingestion.Processor
```

### Migrations

```bash
# Criar nova migration
dotnet ef migrations add NomeDaMigration --project src/IocMonitor.Infrastructure --startup-project src/IocMonitor.Ingestion.Api

# Aplicar migrations
dotnet ef database update --project src/IocMonitor.Infrastructure --startup-project src/IocMonitor.Ingestion.Api
```

## 🐛 Troubleshooting

### APIs não iniciam
```bash
docker ps
docker logs iocmonitor-ingestion-api --tail 50
```

### RabbitMQ não processa mensagens
- Acesse http://localhost:15672
- Verifique se a exchange e queue existem
- Verifique se há mensagens na queue

### Cassandra não conecta
```bash
docker exec -it iocmonitor-cassandra nodetool status
```

### SQL Server sem tabelas
- Verifique se as migrations rodaram nos logs da API
- Procure por "SQL Server migrations applied successfully"

## 📝 Licença

MIT License

## 👥 Contribuindo

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request
