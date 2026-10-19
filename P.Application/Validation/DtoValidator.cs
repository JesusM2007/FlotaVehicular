using System.ComponentModel.DataAnnotations;

namespace P.Application.Validation;

public static class DtoValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(object dto)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);
        return results.SelectMany(result => result.MemberNames.DefaultIfEmpty("")
                .Select(member => new { Member = member, Message = result.ErrorMessage ?? "Valor no válido." }))
            .GroupBy(item => item.Member)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Message).Distinct().ToArray());
    }
}
