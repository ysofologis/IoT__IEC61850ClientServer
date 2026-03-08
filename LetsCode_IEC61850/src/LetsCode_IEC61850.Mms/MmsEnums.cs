using System;
using System.Threading.Tasks;

namespace LetsCode_IEC61850.Mms;

public enum MmsServiceType
{
    Initiate,
    Confirm,
    Release,
    Abort,
    Read,
    Write,
    DefineNamedVariableList,
    DeleteNamedVariableList,
    GetNameList,
    ListNamedVariables,
    Status,
    AlterNamedVariables
}

public enum MmsErrorType
{
    None = 0,
    ServiceError = 1,
    ServiceUnknown = 2,
    ResourceUnavailable = 3,
    ArgumentError = 4,
    ResourceLimitExceeded = 5,
    InvalidParameter = 6,
    NoResponse = 7,
    MoreSegments = 8,
    Notification = 9,
    NotificationRecords = 10,
    DefineFuture = 11,
    DefineError = 12,
    DefineInvalid = 13,
    DefineUnknown = 14,
    UndefinedService = 15,
    hardwareFailure = 16,
    TemporarilyUnavailable = 17,
    InvalidParameterStructure = 18
}
