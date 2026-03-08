# .NET IEC 61850 SCADA Server - Architecture Documentation

## 1. Introduction

This document provides an architectural overview of the IEC 61850 server implementation for .NET. The solution implements a complete communication stack conforming to IEC 61850 standards for power automation systems.

## 2. High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────────┐
│                    IEC 61850 Communication Stack                      │
└─────────────────────────────────────────────────────────────────────┘
                              │
        ┌─────────────────────┼─────────────────────┐
        │                     │                     │
        ▼                     ▼                     ▼
┌───────────────┐    ┌───────────────┐    ┌───────────────┐
│  Application  │    │  Presentation │    │   Session     │
│     Layer     │    │    Layer      │    │    Layer      │
│    MMS        │    │   ASN.1 BER   │    │ISO/IEC 8650   │
└───────────────┘    └───────────────┘    └───────────────┘
                              │
                              ▼
                    ┌───────────────┐
                    │  Transport    │
                    │    Layer      │
                    │   TCP/IP      │
                    └───────────────┘
                              │
                              ▼
                    ┌───────────────┐
                    │ Network State │
                    │  (Socket 102) │
                    └───────────────┘
```

## 3. Component Architecture

### 3.1 Core Layer

**Namespace**: `LetsCode_IEC61850.Core`

**Purpose**: Defines the abstract data model and core interfaces for IEC 61850 data structures.

#### Components

**LogicalDevice (LD)**
- Container for logical nodes
- Represents a functional domain (e.g., "LD1" for a protection relay)
- Manages collection of LogicalNodes
- Implements data access interface

**LogicalNode (LN)**
- Abstract representation of IEC 61850 logical nodes
- Contains DataObjects and DataAttributes
- Type-based (LLN0, LPHD0, MMXU, XCBR, etc.)
- Supports functional constraints (MX, SP, SG, etc.)

**DataObject (DO)**
- Container for DataAttributes
- Represents a functional grouping of attributes
- SubDataObjects support hierarchical data structures

**DataAttribute (DA)**
- Single data point with value
- Associated with FunctionalConstraint (MX, SP, SG, etc.)
- Supports type-specific values (bool, double, int, string)

**FunctionalConstraint**
- Defines semantics of data attributes
- MX: Measured values
- SP: Single point commands
- SG: Setting group values
- SE: Setting editable values
- DC: Describe control
- CO: Control
- ST: Status information
- BR, BL: Boundary-related values
- CF: Configuration
- EX: Extended information
- DA: Descriptive attribute

**LogicalNodeFactory**
- Factory pattern for creating standard logical nodes
- CreateLLN0(): Create logical node zero
- CreateLPHD0(): Create physical device node

#### Interfaces

**IDataAccess**
- Read(path, fc, value): Read data by path and functional constraint
- Write(path, fc, value): Write data by path and functional constraint

### 3.2 MMS Layer

**Namespace**: `LetsCode_IEC61850.Mms`

**Purpose**: Implements MMS service mapping and PDU encoding for IEC 61850-8-1.

#### Components

**MmsServiceType**
- Enum defining MMS service types (Initiate, Read, Write, etc.)

**MmsErrorType**
- Enum defining MMS error types

**MmsNamedVariable**
- Represents a named variable in MMS domain

**MmsNamedVariableList**
- Named variable list for datasets
- Contains array of MmsNamedVariable
- Supports ConfRev (configuration revision)

**MmsDomain**
- MMS domain container
- Contains NamedVariableLists and NamedVariables

**MmsVMD**
- Virtual Management Device
- Top-level container for domains and named variable lists

**MmsEncoder**
- Static class for encoding MMS PDUs
- EncodeReadRequest(): Encode MMS read request PDU
- EncodeWriteRequest(): Encode MMS write request PDU
- EncodeInitiateRequest(): Encode MMS initiate request PDU

**MmsServer**
- TCP server listening on specified port (default: 102)
- Handles MMS associations and services
- Manages data access through registered IDataAccess implementations

### 3.3 Server Layer

**Namespace**: LetsCode_IEC61850.Server

**Purpose**: Implements IEC 61850 server with builder pattern.

#### Components

**IIEC61850Server**
- Interface for IEC 61850 server
- StartAsync(), StopAsync()
- IsRunning property
- Port property

**Iec61850ServerBuilder**
- Builder pattern for server configuration
- WithServerName(): Set server name
- WithPort(): Set port number
- AddLogicalDevice(): Add logical device
- Build(): Create server instance

**ControlService**
- Implements control operations (SBO, time-activated, constraint checking)
- ctlModel attribute handling (direct/sbo with normal/enhanced security)
- Test attribute support
- Synchrocheck and interlocking checks

**ControlBlock Manager**
- Manages control blocks: SGCB, GOOSE, BRCB, URCB, SV
- Dataset integration with control blocks
- Configuration revision tracking

**SecurityManager**
- TLS 1.2+ encryption
- Role-based access control (Operator, Engineer, Viewer, Administrator)
- Access control lists (ACL)

### 3.4 Client Layer

**Namespace**: LetsCode_IEC61850.Client

**Purpose**: Implements IEC 61850 client for testing and development.

#### Components

**Iec61850Client**
- TCP client for connecting to IEC 61850 servers
- ConnectAsync(serverAddress, port)
- DisconnectAsync()
- ReadAsync(path, fc, value)
- WriteAsync(path, fc, value)
- WriteRawAsync(data): Send raw MMS data
- Events: Connected, Disconnected, ResponseReceived
- Response parsing for MMS PDUs

**Event Arguments**
- ConnectedEventArgs: Server address and port
- DisconnectedEventArgs: Disconnection notification
- ResponseReceivedEventArgs: Raw response bytes

### 3.5 Demo Applications

**Demo.Server**
- Console application demonstrating server functionality
- Creates test logical device with:
  - LLN0: Logical node zero with SGCB
  - LPHD0: Physical device information
  - MMXU: Measured values (In, PhV with phase A/B/C)
  - XCBR: Circuit breaker position
- Runs on port 102
- Accepts connection and responds to MMS requests

**Demo.Client**
- Avalonia UI application for testing
- Connection management (connect/disconnect)
- Path-based data access (LD/LN/DO/DA format)
- Functional constraint selection (MX, SP, SG, SE, ST)
- Read/Write operations
- Logging for all operations
- Button state management based on connection state

## 4. Communication Flow

### 4.1 MMS Initiation

```
Client                   Server
  │                        │
  ├─ TCP Connect ──────>   │
  │                        │
  ├─ INITIATE Request ──>  │
  │                        │
  ├─< INITIATE Response ── │
  │                        │
  └─ MMS Services ───────> │
```

### 4.2 MMS Read Operation

```
Client                   Server
  │                        │
  ├─ GET-NAME-LIST ────>   │
  │                        │
  ├─< NAME-LIST Response ─ │
  │                        │
  ├─ READ Request ──────>  │
  │                        │
  ├─< READ Response ────── │
  │                        │
```

### 4.3 MMS Write Operation

```
Client                   Server
  │                        │
  ├─ WRITE Request ────>   │
  │                        │
  ├─< WRITE Response ───── │
  │                        │
```

## 5. Data Model Hierarchy

```
IED
├── LogicalDevice (LD1, LD2, ...)
│   ├── LogicalNode (LLN0, LPHD0, MMXU0, XCBR0, ...)
│   │   ├── DataObject (Pos, In, PhV, ...)
│   │   │   ├── DataAttribute (stVal, mag, ang, ...)
│   │   │   │   ├── FunctionalConstraint (SP, MX, etc.)
│   │   │   │   └── Value (bool, double, etc.)
│   │   │   └── SubDataObject (a, b, c, ...)
│   │   └── ControlBlock (SGCB, GOOSE, ...)
│   └── Dataset (DataSet1, DataSet2, ...)
└── Communication (Connected, Disconnected)
```

## 6. Implementation Status

### Completed

#### Core Data Model
- ✅ LogicalDevice, LogicalNode, DataObject, DataAttribute
- ✅ FunctionalConstraint enum (MX, SP, SG, SE, ST, DC, CO, etc.)
- ✅ LogicalNodeFactory for LLN0, LPHD0
- ✅ Dataset management with IDataSetAccess interface

#### MMS Service
- ✅ MMS PDU encoding (Read, Write, Initiate)
- ✅ Basic MMS service mapping
- ✅ Association management (Initiate/Release/Abort)
- ✅ INVOKE service for data access

#### Server Implementation
- ✅ IEC 61850 server with builder pattern
- ✅ TLS support
- ✅ Control blocks: SGCB, GOOSE, BRCB, URCB, SV
- ✅ Dataset management
- ✅ Control services (SBO, time-activated, constraint checking)
- ✅ Security manager (TLS, RBAC, ACL)
- ✅ SCL parsing (basic)

#### Client Implementation
- ✅ TCP connection handling
- ✅ MMS request generation
- ✅ Response parsing
- ✅ Avalonia UI client

#### Demo Applications
- ✅ Demo server with test data
- ✅ Demo client with logging

### Planned

- Complete MMS service mapping for all IEC 61850-8-1 services
- GOOSE message transmission
- Sampled Values stream processing
- Unit tests
- Performance optimization
- SCL file loading from disk
- Multi-threaded server implementation

## 7. Standards Compliance

### Implemented Standards

- **IEC 61850-8-1:2021**: Specific Communication Service Mapping (SCSM)
  - MMS encoding and decoding
  - Association management
  - Data access services

- **IEC 61850-7-2:2021**: Abstract Communication Service Interface (ACSI)
  - Logical Device/Node structures
  - Data model definitions

- **IEC 61850-7-3:2021**: Common Data Classes
  - MX, SP, SG, SE, ST, DC, CO functional constraints

- **IEC 61850-7-4:2021**: Logical Node Classes
  - LLN0, LPHD0 implementation
  - MMXU, XCBR implementation

### Not Yet Implemented

- Full GOOSE transmission protocol
- Sampled Values stream processing
- Advanced security features (digital signatures, etc.)
- Complete SCL file parsing and loading
