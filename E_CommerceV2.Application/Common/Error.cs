using System.Text.Json.Serialization;

namespace E_CommerceV2.Application.Common
{
    public sealed record Error(string code,string Description,ErrorType ErrorType=ErrorType.Failure)
    {
        public static Error Failure(string code = "General.Failure", string Description = "General Failure has Accurred .")
            => new(code, Description, ErrorType.Failure);
        public static Error Validation(string code = "General.Validation", string Description = "General Validation Error has Accurred .")
            => new(code, Description, ErrorType.Validation);
        public static Error NotFound(string code = "General.Not Found", string Description = "Resource Not Found")
            => new(code, Description, ErrorType.NotFound);
        public static Error Conflict(string code = "General.Conflict", string Description = "General Conflict Error has Accurred !")
            => new(code, Description, ErrorType.Conflict);
        public static Error UnAuthorized(string code = "General.Un Authorized", string Description = "Access is Denied Due Tp Bad Authorization ")
            => new(code, Description, ErrorType.UnAuthorized);
        public static Error Forbidden(string code = "General.Forbidden", string Description = "This Operation is Forbidden")
            => new(code, Description, ErrorType.Forbidden);
        public static Error InVaildCredentials(string code = "General.InVaild Credentials", string Description = "Provided Credentials are InVaild .")
            => new(code, Description, ErrorType.InVaildCredentials);
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure=0,
        Validation=1,
        NotFound=2,
        Conflict=3,
        UnAuthorized=4,
        Forbidden=5,
        InVaildCredentials=6
    }
}