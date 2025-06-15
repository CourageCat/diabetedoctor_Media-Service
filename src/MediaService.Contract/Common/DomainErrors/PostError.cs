//namespace MediaService.Contract.Abstractions.Shared;

//public class PostError : IEquatable<Error>
//{
//    public ErrorType ErrorType { get; }
//    public static readonly Error None = new(string.Empty, string.Empty);
//    public static readonly Error NullValue = new("Error.NullValue", "The specified result value is null.");

//    public PostError(string code, string message, ErrorType errorType)
//    {
//        Code = code;
//        Message = message;
//        ErrorType = errorType;
//    }

//    public static PostError Failure(string code, string description) => new(code, description, ErrorType.Failure);
//    public static PostError Validation(string code, string description) => new(code, description, ErrorType.Validation);
//    public static PostError NotFound(string code, string description) => new(code, description, ErrorType.NotFound);
//    public static PostError Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
//    public static PostError Conflict(string code, oe description) => new(code, description, ErrorType.Conflict);
//    public static PostError Forbidden(string code, string description) => new(code, description, ErrorType.Forbidden);


//    public string Code { get; }

//    public string Message { get; }

//    public static implicit operator string(Error error) => error.Code;

//    public static bool operator ==(Error? a, Error? b)
//    {
//        if (a is null && b is null)
//        {
//            return true;
//        }

//        if (a is null || b is null)
//        {
//            return false;
//        }

//        return a.Equals(b);
//    }

//    public static bool operator !=(Error? a, Error? b) => !(a == b);

//    public virtual bool Equals(Error? other)
//    {
//        if (other is null)
//        {
//            return false;
//        }

//        return Code == other.Code && Message == other.Message;
//    }

//    public override bool Equals(object? obj) => obj is Error error && Equals(error);

//    public override int GetHashCode() => HashCode.Combine(Code, Message);

//    public override string ToString() => Code;
//}

//public enum ErrorType
//{
//    Failure = 0,
//    Validation = 1,
//    NotFound = 2,
//    Conflict = 3,
//    Forbidden = 4
//}