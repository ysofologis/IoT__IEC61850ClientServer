# IEC 61850 Server Demo

This demo application shows how to use the IEC 61850 server implementation.

## Building

```bash
cd LetsCode_IEC61850
dotnet build
```

## Running

```bash
dotnet run --project src/LetsCode_IEC61850.Demo.Server/LetsCode_IEC61850.Demo.Server.csproj
```

## Architecture

The implementation consists of:

- **Core**: Core data models (LogicalDevice, LogicalNode, DataObject, DataAttribute)
- **MMS**: MMS server TCP implementation
- **Server**: IEC 61850 server with builder pattern
- **Demo**: Demo server showing measurement and control data

## Implemented Features

- ✅ Logical Device/Node/DO/DA data model
- ✅ MMS server listening on port 102
- ✅ InMemory data access
- ✅ LLN0 and LPHD0 logical nodes
- ✅ MMXU (Measured Values) with phase measurements
- ✅ XCBR (Circuit Breaker) with position
- ✅ Setting Group Control Block (SGCB)
- ✅ GOOSE Control Block (GOOSE)
- ✅ Reporting Control Blocks (BRCB, URCB)
- ✅ Sampled Values Control Block (SV)
- ✅ Dataset management with CRUD operations
- ✅ Control services (SBO, time-activated, constraint checking)
- ✅ Security manager (TLS, RBAC, ACL)
- ✅ SCL configuration parsing

## Todo

- Complete MMS service implementation (Read/Write mapping)
- GOOSE message transmission
- Sampled Values stream processing
- SCL file loading from disk
- Unit tests
