# IoC Monitor - Guia de Testes com Postman

## 📋 Visão Geral

Este guia fornece todos os cenários de teste configurados para validar o sistema IoC Monitor usando os dados seedados automaticamente no banco de dados.

## 🗄️ Dados Seedados no Banco

### Devices (11 dispositivos)

| Device ID | Nome | Tipo | Localização |
|-----------|------|------|-------------|
| `550e8400-e29b-41d4-a716-446655440001` | Temperature Sensor 01 | TemperatureSensor | Factory Floor - Section A |
| `550e8400-e29b-41d4-a716-446655440002` | Temperature Sensor 02 | TemperatureSensor | Warehouse - Cold Storage |
| `550e8400-e29b-41d4-a716-446655440003` | Temperature Sensor 03 | TemperatureSensor | Freezer Room |
| `550e8400-e29b-41d4-a716-446655440004` | Temperature Sensor 04 | TemperatureSensor | Office Building - Floor 3 |
| `550e8400-e29b-41d4-a716-446655440005` | Pressure Sensor 01 | PressureSensor | Factory Floor - Section B |
| `550e8400-e29b-41d4-a716-446655440006` | Pressure Sensor 02 | PressureSensor | Factory Floor - Section C |
| `550e8400-e29b-41d4-a716-446655440007` | Vibration Sensor 01 | VibrationSensor | Factory Floor - Motor Room |
| `550e8400-e29b-41d4-a716-446655440008` | Vibration Sensor 02 | VibrationSensor | Factory Floor - Motor Room |
| `550e8400-e29b-41d4-a716-446655440009` | Energy Meter 01 | EnergyMeter | Electrical Room - Main |
| `550e8400-e29b-41d4-a716-446655440010` | Energy Meter 02 | EnergyMeter | Electrical Room - HVAC |
| `550e8400-e29b-41d4-a716-446655440011` | IoT Gateway 01 | Gateway | Server Room |

### Rules (9 regras de alerta configuradas)

#### 🌡️ Temperature Rules

1. **Temperature Sensor 01 - Critical High Alert**
   - Métrica: `temperature`
   - Threshold: `80°C`
   - Comparação: `GreaterThan`
   - Severidade: `Critical` 🔥
   - **Teste**: Enviar valor >= 80°C para disparar alerta crítico

2. **Temperature Sensor 03 - Low Temperature Warning**
   - Métrica: `temperature`
   - Threshold: `-30°C`
   - Comparação: `LessThan`
   - Severidade: `Warning` ⚠️
   - **Teste**: Enviar valor <= -30°C para disparar alerta de aviso

#### 🔧 Pressure Rules

3. **Pressure Sensor 01 - Critical High Alert**
   - Métrica: `pressure`
   - Threshold: `900 bar`
   - Comparação: `GreaterThan`
   - Severidade: `Critical` 🔥
   - **Teste**: Enviar valor >= 900 bar para disparar alerta crítico

4. **Pressure Sensor 02 - Critical High Alert**
   - Métrica: `pressure`
   - Threshold: `9 bar`
   - Comparação: `GreaterThan`
   - Severidade: `Critical` 🔥
   - **Teste**: Enviar valor >= 9 bar para disparar alerta crítico

#### 📳 Vibration Rules

5. **Vibration Sensor 01 - Critical High Alert**
   - Métrica: `vibration`
   - Threshold: `8 mm/s`
   - Comparação: `GreaterThan`
   - Severidade: `Critical` 🔥
   - **Teste**: Enviar valor >= 8 mm/s para disparar alerta crítico

6. **Vibration Sensor 02 - Warning High Alert**
   - Métrica: `vibration`
   - Threshold: `7 mm/s`
   - Comparação: `GreaterThan`
   - Severidade: `Warning` ⚠️
   - **Teste**: Enviar valor >= 7 mm/s para disparar alerta de aviso

#### ⚡ Energy Consumption Rules

7. **Energy Meter 01 - Critical High Consumption**
   - Métrica: `power_consumption`
   - Threshold: `20 kW`
   - Comparação: `GreaterThan`
   - Severidade: `Critical` 🔥
   - **Teste**: Enviar valor >= 20 kW para disparar alerta crítico

8. **Energy Meter 02 - Warning Low Consumption**
   - Métrica: `power_consumption`
   - Threshold: `5 kW`
   - Comparação: `LessThan`
   - Severidade: `Warning` ⚠️
   - **Teste**: Enviar valor <= 5 kW para disparar alerta de aviso

9. **Energy Meter 02 - Information High Efficiency**
   - Métrica: `efficiency`
   - Threshold: `0.85`
   - Comparação: `LessThan`
   - Severidade: `Warning` ⚠️
   - **Teste**: Enviar valor <= 0.85 para disparar alerta informativo

## 🚀 Como Usar a Collection do Postman

### 1. Importar a Collection

1. Abra o Postman
2. Clique em **Import** no canto superior esquerdo
3. Cole o conteúdo do arquivo `IocMonitor.postman_collection.json`
4. Clique em **Import**

### 2. Configurar Variáveis de Ambiente (Opcional)

A collection já vem com variáveis pré-configuradas:

- `ingestion_api_url`: `http://localhost:5000`
- `metrics_api_url`: `http://localhost:5001`
- Todos os Device IDs como variáveis (ex: `device_temp_01`)

Se suas APIs estiverem em portas diferentes, edite as variáveis na aba **Variables** da collection.

### 3. Estrutura da Collection

#### 📁 Folder 1: Query Devices
- **Get All Devices**: Lista todos os 11 dispositivos seedados
- **Get Device by ID**: Busca um dispositivo específico

#### 📁 Folder 2: Telemetry Ingestion - Normal Scenarios
Testes com valores normais que NÃO devem disparar alertas:
- Temperature 01 - 22.5°C (normal)
- Temperature 02 - 25°C (normal)
- Pressure 01 - 500 bar (normal)
- Vibration 01 - 2.5 mm/s (normal)
- Energy 01 - 15 kW (normal)

#### 📁 Folder 3: Alert Triggers - Critical Scenarios
Testes com valores que DEVEM disparar alertas:

**🔥 Critical Alerts (Severity: Critical)**
- Temperature 01 - 85°C → Dispara alerta crítico (threshold: 80°C)
- Pressure 01 - 950 bar → Dispara alerta crítico (threshold: 900 bar)
- Pressure 02 - 9.5 bar → Dispara alerta crítico (threshold: 9 bar)
- Vibration 01 - 9.5 mm/s → Dispara alerta crítico (threshold: 8 mm/s)
- Energy 01 - 24 kW → Dispara alerta crítico (threshold: 20 kW)

**⚠️ Warning Alerts (Severity: Warning)**
- Temperature 03 - -35°C → Dispara alerta de aviso (threshold: -30°C)
- Vibration 02 - 7.5 mm/s → Dispara alerta de aviso (threshold: 7 mm/s)
- Energy 02 - 4 kW → Dispara alerta de aviso (threshold: 5 kW)

#### 📁 Folder 4: Idempotency Testing
- Testa a funcionalidade de idempotência usando header `X-Idempotency-Key`
- Enviar a mesma requisição 2x com a mesma chave deve processar apenas 1x

#### 📁 Folder 5: Validation Testing - Invalid Data
Testes de validação que devem retornar **400 Bad Request**:
- ❌ Device ID inválido (formato não-UUID)
- ❌ Métrica vazia
- ❌ Timestamp no futuro
- ❌ Nome de métrica muito longo (>100 caracteres)

#### 📁 Folder 6: Bulk Ingestion - Load Testing
- Template para testes de carga
- Use o **Collection Runner** do Postman com múltiplas iterações

## 🧪 Cenários de Teste Recomendados

### Teste 1: Fluxo Completo - Ingestão Normal
1. Execute **Get All Devices** para confirmar os 11 dispositivos
2. Execute todas as requisições em **Folder 2: Normal Scenarios**
3. Verifique nos logs que nenhum alerta foi disparado

### Teste 2: Validação de Alertas Críticos
1. Execute sequencialmente os testes marcados com 🔥 no **Folder 3**
2. Verifique nos logs do `ingestion-processor` que os alertas foram criados
3. Consulte o banco SQL Server na tabela `Alerts` para ver os alertas persistidos

### Teste 3: Validação de Alertas de Aviso
1. Execute sequencialmente os testes marcados com ⚠️ no **Folder 3**
2. Verifique os alertas com severidade `Warning` na tabela `Alerts`

### Teste 4: Idempotência
1. Execute **Idempotent Request** uma vez e anote o response
2. Execute novamente com a MESMA `X-Idempotency-Key`
3. Verifique que a segunda requisição retorna o mesmo resultado mas não duplica dados

### Teste 5: Validações de Entrada
1. Execute todos os testes do **Folder 5**
2. Todos devem retornar **400 Bad Request** com mensagens de erro descritivas

### Teste 6: Carga e Performance
1. Abra o **Collection Runner** do Postman
2. Selecione **Folder 6: Bulk Ingestion**
3. Configure 100 iterações com delay de 100ms
4. Execute e monitore tempos de resposta

## 🔍 Como Verificar os Resultados

### Verificar Telemetria no Cassandra
```bash
docker exec -it iocmonitor-cassandra cqlsh
```
```sql
USE iocmonitor;
SELECT * FROM telemetry_raw WHERE device_id = '550e8400-e29b-41d4-a716-446655440001' LIMIT 10;
```

### Verificar Alertas no SQL Server
Conecte no SQL Server (localhost:1433, sa/IocMonitor@2024):
```sql
USE IocMonitorDb;

-- Ver todos os alertas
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

-- Contar alertas por severidade
SELECT 
    r.Severity,
    COUNT(*) as AlertCount
FROM Alerts a
INNER JOIN Rules r ON a.RuleId = r.Id
GROUP BY r.Severity;
```

### Verificar Logs dos Containers
```bash
# Logs da Ingestion API
docker logs iocmonitor-ingestion-api -f

# Logs do Processor (alertas)
docker logs iocmonitor-ingestion-processor -f

# Logs da Metrics API
docker logs iocmonitor-metrics-api -f
```

## 📊 Métricas Esperadas

Após executar todos os testes do **Folder 3 (Alert Triggers)**:

- **Total de alertas**: 8
- **Alertas Critical**: 5 (Temp 01, Pressure 01, Pressure 02, Vibration 01, Energy 01)
- **Alertas Warning**: 3 (Temp 03, Vibration 02, Energy 02)

## 🐛 Troubleshooting

### APIs não respondem
```bash
docker ps
docker logs iocmonitor-ingestion-api --tail 50
```

### RabbitMQ não processa mensagens
```bash
# Acessar UI do RabbitMQ
# http://localhost:15672 (admin/admin123)
# Verificar se a exchange e queue existem
```

### Cassandra não grava dados
```bash
docker exec -it iocmonitor-cassandra cqlsh
DESCRIBE KEYSPACE iocmonitor;
```

### SQL Server sem dados seedados
```bash
docker logs iocmonitor-ingestion-api --tail 100
# Procurar por "SQL Server data seeded successfully: 11 devices and 9 rules"
```

## 📝 Notas Importantes

1. **Swagger Temporariamente Desabilitado**: Devido a incompatibilidade com .NET 10, o Swagger foi desabilitado. Use esta collection do Postman para todos os testes.

2. **Timestamps**: Use `{{$isoTimestamp}}` do Postman para timestamps automáticos no formato ISO8601.

3. **Device IDs**: Todos os IDs estão como variáveis na collection para fácil manutenção.

4. **Idempotency Key**: Gere uma nova com `{{$randomUUID}}` ou use uma fixa para testar idempotência.

5. **Metadata**: É opcional mas recomendado incluir para rastreabilidade.

## 🎯 Próximos Passos

Após validar estes cenários:
1. Implementar endpoint de consulta de alertas na Metrics API
2. Implementar agregações históricas
3. Adicionar autenticação/autorização
4. Implementar rate limiting
5. Adicionar testes automatizados (xUnit/NUnit)
