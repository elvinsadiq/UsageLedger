using UsageLedger.BuildingBlocks.Results;

namespace UsageLedger.BuildingBlocks.Slices;

public interface IValidator<in TRequest>
{
    Error? Validate(TRequest request);
}
