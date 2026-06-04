using BlogCoreBack.Application.DTOs.Creacion.Comentarios;
using FluentValidation;

namespace BlogCoreBack.Application.Validators.Creacion;

public sealed class CrearComentarioDtoValidator : AbstractValidator<CrearComentarioDto>
{
    public CrearComentarioDtoValidator()
    {
        RuleFor(x => x.PublicacionId).GreaterThan(0);
        RuleFor(x => x.Contenido).NotEmpty().MaximumLength(2000);
    }
}
