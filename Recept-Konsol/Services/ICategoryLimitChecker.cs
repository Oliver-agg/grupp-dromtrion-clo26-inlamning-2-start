using Recept.Models;

namespace Recept.Services;

public interface ICategoryLimitChecker
{
    List<string> CheckWarnings(DateOnly date);
}