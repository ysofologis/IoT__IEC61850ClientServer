# .NET IEC 61850 SCADA Server

A .NET implementation of an IEC 61850 server for SCADA applications in power plants and substations. This project provides a standards-compliant implementation of IEC 61850-8-1 using MMS over TCP/IP for power automation communication.

## Overview

This solution implements an IEC 61850 communication stack for SCADA applications, enabling interoperability with IEC 61850-compliant clients and systems. The implementation follows the IEC 61850 standards for communication networks and systems for power automation.

## Features

- **MMS Server**: MMS TCP server implementation listening on port 102
- **IEC 61850 Data Model**: Logical Device/Node/DO/DA data structures
- **Control Blocks**: SGCB, GOOSE, BRCB, URCB, SV control blocks
- **Dataset Management**: In-memory dataset operations
- **Control Services**: Select-Before-Operate (SBO), time-activated, constraint checking
- **Security**: TLS support, Role-Based Access Control (RBAC), access control lists
- **SCL Parsing**: Basic SCL file parsing support
- **Demo Application**: Client tool for testing and troubleshooting

## Architecture

The implementation follows the IEC 61850 communication stack:

```
Application Layer:  MMS (Manufacturing Message Specification)
Presentation Layer: ASN.1 with Basic Encoding Rules (BER)
Session Layer:      ISO/IEC 8650 (Session Protocol)
Transport Layer:    TCP/IP
```

### Key Components

- **Core**: Core data models (LogicalDevice, LogicalNode, DataObject, DataAttribute)
- **MMS**: MMS service implementation and PDU encoding
- **Server**: IEC 61850 server with builder pattern
- **Client**: IEC 61850 client for testing and development
- **Demo.Server**: Demo server application with test data
- **Demo.Client**: Avalonia UI client for testing MMS operations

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
# Start the demo server
dotnet run --project src/LetsCode_IEC61850.Demo.Server/LetsCode_IEC61850.Demo.Server.csproj

# Running demo server will:
# - Start on port 102 (default IEC 61850 port)
# - Create LD1 with LLN0, LPHD0, MMXU, XCBR logical nodes
# - Provide sample measurement and control data
```

## Running the Demo Client

```bash
# Start the demo client
dotnet run --project src/LetsCode_IEC61850.Demo.Client/LetsCode_IEC61850.Demo.Client.csproj

# Use the client to:
# - Connect to an IEC 61850 server (default: localhost:102)
# - Send MMS Read/Write requests
# - View responses in the log window
```

## Implemented Features

### Core Data Model
- ✅ Logical Device (LD)
- ✅ Logical Node (LN)
- ✅ Data Object (DO)
- ✅ Data Attribute (DA)
- ✅ Functional Constraints (MX, SP, SG, SE, ST, DC, CO, CF, EX, BR, BL, DA)

### Logical Nodes (IEC 61850-7-4)
- ✅ LLN0 (Logical Node Zero)
- ✅ LPHD0 (Physical Device)
- ✅ MMXU (Measured Values)
- ✅ XCBR (Circuit Breaker)

### Control Blocks
- ✅ Setting Group Control Block (SGCB)
- ✅ GOOSE Control Block (GOOSE)
- ✅ Reporting Control Blocks (BRCB, URCB)
- ✅ Sampled Values Control Block (SV)

### MMS Services
- ✅ Initiate (Association)
- ✅ Release (Association release)
- ✅ Abort (Association abort)
- ✅ Read (Named variable read)
- ✅ Write (Named variable write)
- ✅ GetNameList (Directory services)

### Security
- ✅ TLS 1.2+ support
- ✅ Role-based access control
- ✅ Access control lists

### Data Access
- ✅ MX (Measured values)
- ✅ SP (Single point commands)
- ✅ SG (Setting group values)
- ✅ SE (Setting editable values)
- ✅ ST (Status information)
- ✅ DC (Describe control)
- ✅ CO (Control)

## Project Structure

```
IEC61850ScadaServer/
├── LetsCode_IEC61850/
│   ├── src/
│   │   ├── LetsCode_IEC61850.Core/          # Core data models
│   │   ├── LetsCode_IEC61850.Mms/           # MMS service implementation
│   │   ├── LetsCode_IEC61850.Server/        # IEC 61850 server
│   │   ├── LetsCode_IEC61850.Client/        # IEC 61850 client
│   │   └── LetsCode_IEC61850.Demo.Server/   # Demo server
│   │   └── LetsCode_IEC61850.Demo.Client/   # Demo client (Avalonia UI)
│   ├── doc/                                 # Documentation
│   └── LetsCode_IEC61850.sln                # Solution file
├── doc/                                     # Additional documentation
└── Let'sCode_IEC61850ScadaServer.sln        # Main solution
```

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

## Future Work

- Complete MMS service mapping for all IEC 61850-8-1 services
- GOOSE message transmission
- Sampled Values stream processing
- Unit tests
- Performance optimization
- SCL file loading from disk
