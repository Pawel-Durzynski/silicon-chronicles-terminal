# NLog Quick Reference

## Configuration
NLog is configured in `appsettings.json` under the `"NLog"` section. No separate XML config file is needed.

## Basic Usage

### Get Logger
```csharp
// Option 1: Direct (simple, no DI needed)
var logger = NLog.LogManager.GetCurrentClassLogger();

// Option 2: From Dependency Injection
var logger = serviceProvider.GetRequiredService<NLog.ILogger>();
```

### Log Messages
```csharp
logger.Trace("Very detailed debug info");
logger.Debug("Development debugging");
logger.Info("General information");                    // ? info-{date}.log
logger.Warn("Something unexpected happened");          // ? error-{date}.log
logger.Error("An error occurred");                     // ? error-{date}.log
logger.Fatal("Critical failure, app may crash");       // ? error-{date}.log
```

### Log with Exception
```csharp
try
{
    // your code
}
catch (Exception ex)
{
    logger.Error(ex, "Failed to process order {OrderId}", orderId);
    // ? error-{date}.log with full stack trace
}
```

### Structured Logging (Recommended)
```csharp
// Good - enables filtering and searching
logger.Info("User {UserId} logged in from {IpAddress}", userId, ipAddress);
logger.Error("Order {OrderId} failed with status {Status}", orderId, status);

// Avoid - harder to search
logger.Info($"User {userId} logged in from {ipAddress}");
```

## Common Scenarios

### Application Startup
```csharp
logger.Info("Application starting...");
logger.Info("Configuration loaded from {ConfigFile}", configPath);
logger.Info("Database connection established to {Server}", serverName);
```

### Error Handling
```csharp
try
{
    ProcessOrder(order);
}
catch (ValidationException ex)
{
    logger.Warn(ex, "Order validation failed for {OrderId}", order.Id);
    throw;
}
catch (Exception ex)
{
    logger.Error(ex, "Unexpected error processing order {OrderId}", order.Id);
    throw;
}
```

### Performance Monitoring
```csharp
var stopwatch = Stopwatch.StartNew();
try
{
    ProcessData();
    logger.Debug("Data processing completed in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
}
catch (Exception ex)
{
    logger.Error(ex, "Data processing failed after {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
}
```

### Business Logic
```csharp
logger.Info("Starting order processing for {OrderId}", orderId);
logger.Debug("Validating order items: {ItemCount} items", order.Items.Count);

if (order.Total > 1000)
{
    logger.Info("High-value order {OrderId}: {Total:C}", orderId, order.Total);
}

logger.Info("Order {OrderId} completed successfully", orderId);
```

## File Locations

| Log Level | File Name | Contents |
|-----------|-----------|----------|
| Trace, Debug, Info | `logs/info-2024-01-15.log` | Normal operations, debugging |
| Warn, Error, Fatal | `logs/error-2024-01-15.log` | Problems, exceptions |
| All levels | `logs/all-2024-01-15.log` | Everything combined |

## Tips

? **DO:**
- Use structured logging with parameters: `logger.Info("User {UserId} ...", userId)`
- Log business events: orders, user actions, important state changes
- Log exceptions with context: `logger.Error(ex, "Context here")`
- Use appropriate log levels
- Log method entry/exit for debugging: `logger.Debug("Entering MethodName")`

? **DON'T:**
- Log sensitive data: passwords, credit cards, SSNs
- Log in tight loops (use Debug level or aggregate)
- Use string interpolation: `$"User {userId}"` (use parameters instead)
- Log the same message repeatedly
- Over-log in production (use Info and above)

## Conditional Logging

```csharp
// Only build message if logging level is enabled (performance optimization)
if (logger.IsDebugEnabled)
{
    var expensiveData = GetExpensiveDebugInfo();
    logger.Debug("Debug info: {Data}", expensiveData);
}
```

## Configuration Changes

### Change What Goes to Error File
Edit `appsettings.json`:
```json
{
  "NLog": {
    "rules": [
      {
        "logger": "*",
        "minLevel": "Fatal",
        "writeTo": "errorFile"
      }
    ]
  }
}
```

### Separate Warnings
Add to `appsettings.json`:
```json
{
  "NLog": {
    "targets": {
      "warnFile": {
        "type": "File",
        "fileName": "${var:logDirectory}/warn-${shortdate}.log"
      }
    },
    "rules": [
      {
        "logger": "*",
        "minLevel": "Trace",
        "maxLevel": "Info",
        "writeTo": "infoFile"
      },
      {
        "logger": "*",
        "level": "Warn",
        "writeTo": "warnFile"
      },
      {
        "logger": "*",
        "minLevel": "Error",
        "writeTo": "errorFile"
      }
    ]
  }
}
```

### Filter by Namespace
```json
{
  "NLog": {
    "rules": [
      {
        "logger": "SiliconChronicles.*",
        "minLevel": "Trace",
        "writeTo": "infoFile"
      },
      {
        "logger": "SiliconChronicles.*",
        "minLevel": "Error",
        "writeTo": "errorFile"
      },
      {
        "logger": "*",
        "minLevel": "Warn",
        "writeTo": "errorFile",
        "final": true
      }
    ]
  }
}
```

## Viewing Logs

### PowerShell
```powershell
# View latest info log
Get-Content .\logs\info-2024-01-15.log -Tail 20 -Wait

# View latest error log
Get-Content .\logs\error-2024-01-15.log -Tail 20 -Wait

# Search for specific error
Select-String -Path .\logs\error-*.log -Pattern "OrderId"
```

### Command Prompt
```cmd
# View latest entries
type logs\info-2024-01-15.log | more

# Find specific text
findstr "ERROR" logs\all-2024-01-15.log
```

## Troubleshooting

**No logs appearing?**
1. Check `logs/internal-nlog.txt` for errors
2. Verify `appsettings.json` contains the `"NLog"` section
3. Check file permissions on `logs/` folder
4. Ensure appsettings.json is copied to output directory

**Performance issues?**
1. Use async logging (see README-Logging.md)
2. Reduce log levels in production
3. Use conditional logging for expensive operations

**Files too large?**
1. Reduce `maxArchiveFiles` in `nlog.config`
2. Change archive frequency to hourly
3. Enable compression (see NLog documentation)
