using FluentValidation;

namespace Ukinee.Ddd.Common.Storage.PayloadValidation;

public class PassingPayloadValidator<TPayload> : AbstractValidator<IEnumerable<TPayload>>
{
    public PassingPayloadValidator()
    {
        // no-op
    }
}
