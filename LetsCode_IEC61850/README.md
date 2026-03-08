# IEC 61850 Server Implementation for .NET

This project implements an IEC 61850 server in .NET based on IEC 61850-8-1 specifications for SCADA applications.

## Current Status

### Completed

- ✅ **Core**: Core data models (LogicalDevice, LogicalNode, DataObject, DataAttribute, FunctionalConstraint)
- ✅ **MMS**: MMS TCP server implementation with basic service handling
- ✅ **Server**: IEC 61850 server with builder pattern
- ✅ **Control Blocks**: 
  - Setting Group Control Block (SGCB)
  - GOOSE Control Block (GOOSE)
  - Reporting Control Blocks (BRCB, URCB)
  - Sampled Values Control Block (SV)
- ✅ **Dataset Management**: In-memory dataset operations
- ✅ **Control Services**: Select-Before-Operate (SBO), time-activated, constraint checking
- ✅ **Security**: TLS support, RBAC, access control
- ✅ **SCL Parsing**: Basic SCL file parsing
- ✅ **Demo**: Demo server application

### Planned

- Complete MMS service mapping for IEC 61850-8-1
- GOOSE message transmission
- Sampled Values stream processing
- Unit tests
- Performance optimization

## Architecture Overview

The implementation follows the IEC 61850 communication stack:
- **Application Layer**: MMS (Manufacturing Message Specification)
- **Presentation Layer**: ASN.1 with Basic Encoding Rules (BER)
- **Session Layer**: ISO/IEC 8650 (Session Protocol)
- **Transport Layer**: TCP/IP

### Key Components

1. **MMS Service Implementation**: Specific Communication Service Mapping (SCSM) for IEC 61850-8-1
2. **Logical Device (LD) Manager**: Manages logical devices and their instantiation
3. **Logical Node (LN) Registry**: Registers and manages all logical nodes
4. **Control Block Manager**: Handles GOOSE, Sampled Values, Reporting, Logging, Setting Groups
5. **Data Model Manager**: Manages the abstract data model
6. **Dataset Manager**: Handles dataset creation, modification, and access
7. **Security Manager**: Implements authentication, authorization, and encryption

## Project Structure

```
LetsCode_IEC61850/
├── src/
│   ├── LetsCode_IEC61850.Core/          # Core data models and interfaces
│   ├── LetsCode_IEC61850.Mms/           # MMS service implementation
│   ├── LetsCode_IEC61850.Server/        # IEC 61850 server implementation
│   ├── LetsCode_IEC61850.Client/        # IEC 61850 client implementation (future)
│   └── LetsCode_IEC61850.Demo.Server/   # Demo server application
├── doc/                                 # Documentation
└── LetsCode_IEC61850.sln                # Solution file
```

## Building the Project

```bash
# Restore packages
dotnet restore

# Build all projects
dotnet build

# Build specific project
dotnet build src/LetsCode_IEC61850.Core/LetsCode_IEC61850.Core.csproj
dotnet build src/LetsCode_IEC61850.Mms/LetsCode_IEC61850.Mms.csproj
dotnet build src/LetsCode_IEC61850.Server/LetsCode_IEC61850.Server.csproj
```

## Running the Demo Server

```bash
dotnet run --project src/LetsCode_IEC61850.Demo.Server/LetsCode_IEC61850.Demo.Server.csproj
```

## Implementation Details

### Logical Nodes

Standard IEC 61850 logical nodes supported:
- **LLN0**: Logical Node Zero (common to all Logical Devices)
- **LPHD0**: Physical devices and their associated data
- **MMXU**: Measured Values
- **XCBR**: Circuit Breaker

### Functional Constraints

- **MX**: Measured values
- **SP**: Single point commands
- **SG**: Setting group values
- **SE**: Setting editable values
- **ST**: Status information
- **DC**: Describe control
- **CO**: Control

### Control Models

- **direct-with-normal-security**
- **sbo-with-normal-security** (Select-Before-Operate)
- **direct-with-enhanced-security**
- **sbo-with-enhanced-security**

### Security Features

- TLS 1.2+ encryption support
- Role-based access control (Operator, Engineer, Viewer, Administrator)
- Access control lists (ACL)
- Digital signatures for critical commands

## Standards Compliance

This implementation follows:

- IEC 61850-8-1:2021 - Specific Communication Service Mapping (SCSM)
- IEC 61850-7-2:2021 - Abstract Communication Service Interface (ACSI)
- IEC 61850-7-3:2021 - Common Data Classes
- IEC 61850-7-4:2021 - Logical Node Classes
- IEC 61850-6:2021 - Configuration language (SCL)

## License

MIT License

## Contributing

This is a demonstration project for educational purposes.
