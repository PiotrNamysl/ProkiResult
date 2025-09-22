namespace ProkiResult.Enums;

public enum StatusCode
{
    Ok = 0,
    InternalError,
    NotImplemented,
    ServiceUnavailable,
    DatabaseError,
    Unauthorized = 5,
    Forbidden,
    AuthenticationError,
    BadRequest,
    NotFound,
    InvalidData = 10,
    Conflict,
    UnsupportedMediaType,
    ParsingError,
    ThirdPartyError,
    ExternalServiceError = 15,
    ConnectionError,
    TimeoutError,
    Unknown,
}