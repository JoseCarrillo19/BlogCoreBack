using BlogCoreBack.Application.DTOs.Mural;
using FluentValidation;

namespace BlogCoreBack.Application.Validators.Mural;

public sealed class CrearMuralPublicacionDtoValidator : AbstractValidator<CrearMuralPublicacionDto>
{
    public CrearMuralPublicacionDtoValidator()
    {
        RuleFor(x => x.Contenido).NotEmpty().MaximumLength(2000);
    }
}
