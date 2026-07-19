namespace E_CommerceV2.Application.Common
{
    public class Result
    {
        public bool IsSuccess { get;  }
        public IReadOnlyList<Error> Errors { get; set; } = default!;
        protected Result(bool issuccess,IReadOnlyList<Error>errors)
        {
            IsSuccess = issuccess;
            Errors = errors;
        }
        public static Result OK() => new Result(true, Array.Empty<Error>());
        public static Result Faile(Error error) => new Result(false, new[] { error });
        public static Result Faile(IReadOnlyList<Error> errors) => new Result(false, errors);

    }
    public class Result<TValue> : Result
    {
        private readonly TValue _value;
        public TValue data => IsSuccess ? _value : throw new InvalidOperationException("Can Not Access the Value of Faild Result");
        private Result(TValue value):base(true,Array.Empty<Error>())
        {
            _value = value;
        }
        private Result(Error error) : base(false, new[] {error})
        {
            _value = default!;
        }
        private Result(IReadOnlyList<Error>errors):base(true,errors)
        {
            _value = default!;
        }
        public static Result<TValue> OK(TValue value) => new Result<TValue>(value);
        public static Result<TValue> Faile(Error error) => new Result<TValue>(error);
        public static Result<TValue> Faile(IReadOnlyList<Error> errors) => new Result<TValue>(errors);

        public static implicit operator Result<TValue>(TValue value) => OK(value);
        public static implicit operator Result<TValue>(Error error) => Faile(error);

    }
}
