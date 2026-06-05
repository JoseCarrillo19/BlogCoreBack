using BlogCoreBack.Application.DTOs.Mural;
using FluentValidation;

namespace BlogCoreBack.Application.Validators.Mural;

public sealed class CrearMuralComentarioDtoValidator : AbstractValidator<CrearMuralComentarioDto>
{
    public CrearMuralComentarioDtoValidator()
    {
        RuleFor(x => x.Contenido).NotEmpty().MaximumLength(1000);
    }
}
