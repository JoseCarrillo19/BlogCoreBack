using BlogCoreBack.Application.DTOs.Creacion.Cursos;
using BlogCoreBack.Application.DTOs.Creacion.Cursos.Get;
using BlogCoreBack.Application.Interfaces;
using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Domain.IRepositories;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace BlogCoreBack.Application.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _cursoRepository;

        public CursoService(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        public async Task<int> CrearCursoAsync(CursoCreateDto dto)
        {
            var modulos = JsonConvert.DeserializeObject<List<ModuloCreateDto>>(dto.Modulos);

            var curso = new Curso
            {
                Titulo = dto.Titulo,
                DescripcionCorta = dto.DescripcionCorta,
                DescripcionLarga = dto.DescripcionLarga,
                VideoIntroUrl = dto.VideoIntroUrl,
                AutorId = dto.AutorId,
                DocumentoPdf = await ConvertFileToBytes(dto.DocumentoPdf),
                ImagenDestacada = await ConvertFileToBytes(dto.ImagenDestacada),
                Modulos = (await Task.WhenAll(modulos!.Select(async m => new Modulo
                {
                    Titulo = m.Titulo,
                    Descripcion = m.Descripcion,
                    Orden = m.Orden,
                    Lecciones = (await Task.WhenAll(m.Lecciones.Select(async l => new Leccion
                    {
                        Titulo = l.Titulo,
                        ContenidoHtml = l.ContenidoHtml,
                        VideoUrl = l.VideoUrl,
                        DocumentoAdjunto = await ConvertFileToBytes(l.DocumentoAdjunto),
                        Orden = l.Orden,
                        Preguntas = l.Preguntas.Select(p => new Pregunta
                        {
                            TextoPregunta = p.TextoPregunta,
                            Tipo = p.Tipo,
                            Orden = p.Orden,
                            Opciones = p.Opciones.Select(o => new OpcionPregunta
                            {
                                TextoOpcion = o.TextoOpcion,
                                EsCorrecta = o.EsCorrecta
                            }).ToList()
                        }).ToList()
                    }))).ToList()
                }))).ToList()
            };

            await _cursoRepository.AddAsync(curso);
            await _cursoRepository.SaveChangesAsync();
            return curso.Id;
        }

        public async Task EditarCursoAsync(CursoEditDto dto)
        {
            var curso = await _cursoRepository.GetCursoCompletoByIdAsync(dto.Id);
            if (curso == null) throw new Exception("Curso no encontrado.");

            curso.Titulo = dto.Titulo;
            curso.DescripcionCorta = dto.DescripcionCorta;
            curso.DescripcionLarga = dto.DescripcionLarga;
            curso.VideoIntroUrl = dto.VideoIntroUrl;
            curso.DocumentoPdf = await ConvertFileToBytes(dto.DocumentoPdf) ?? curso.DocumentoPdf;
            curso.ImagenDestacada = await ConvertFileToBytes(dto.ImagenDestacada) ?? curso.ImagenDestacada;

            var nuevosModulos = JsonConvert.DeserializeObject<List<ModuloCreateDto>>(dto.Modulos);
            _cursoRepository.RemoveModulosDelCurso(curso); // << para separar lógica de borrado
            curso.Modulos = await Task.WhenAll(nuevosModulos.Select(async m => new Modulo
            {
                Titulo = m.Titulo,
                Descripcion = m.Descripcion,
                Orden = m.Orden,
                Lecciones = (await Task.WhenAll(m.Lecciones.Select(async l => new Leccion
                {
                    Titulo = l.Titulo,
                    ContenidoHtml = l.ContenidoHtml,
                    VideoUrl = l.VideoUrl,
                    DocumentoAdjunto = await ConvertFileToBytes(l.DocumentoAdjunto),
                    Orden = l.Orden,
                    Preguntas = l.Preguntas.Select(p => new Pregunta
                    {
                        TextoPregunta = p.TextoPregunta,
                        Tipo = p.Tipo,
                        Orden = p.Orden,
                        Opciones = p.Opciones.Select(o => new OpcionPregunta
                        {
                            TextoOpcion = o.TextoOpcion,
                            EsCorrecta = o.EsCorrecta
                        }).ToList()
                    }).ToList()
                }))).ToList()
            }));

            curso.Modulos = curso.Modulos.ToList();
            _cursoRepository.Update(curso);
            await _cursoRepository.SaveChangesAsync();
        }

        public async Task<Curso?> ObtenerCursoCompletoAsync(int id)
        {
            return await _cursoRepository.GetCursoCompletoByIdAsync(id);
        }

        public async Task<CursoFormDto?> ObtenerCursoParaEdicionAsync(int id)
        {
            var curso = await _cursoRepository.GetCursoCompletoByIdAsync(id);
            if (curso == null) return null;

            return new CursoFormDto
            {
                Id = curso.Id,
                Titulo = curso.Titulo,
                DescripcionCorta = curso.DescripcionCorta,
                DescripcionLarga = curso.DescripcionLarga,
                VideoIntroUrl = curso.VideoIntroUrl,
                AutorId = curso.AutorId,
                Modulos = curso.Modulos.OrderBy(m => m.Orden).Select(m => new ModuloFormDto
                {
                    Titulo = m.Titulo,
                    Descripcion = m.Descripcion,
                    Orden = m.Orden,
                    Lecciones = m.Lecciones.OrderBy(l => l.Orden).Select(l => new LeccionFormDto
                    {
                        Titulo = l.Titulo,
                        ContenidoHtml = l.ContenidoHtml,
                        VideoUrl = l.VideoUrl,
                        Orden = l.Orden,
                        Preguntas = l.Preguntas.OrderBy(p => p.Orden).Select(p => new PreguntaFormDto
                        {
                            TextoPregunta = p.TextoPregunta,
                            Tipo = p.Tipo,
                            Orden = p.Orden,
                            Opciones = p.Opciones.Select(o => new OpcionPreguntaFormDto
                            {
                                TextoOpcion = o.TextoOpcion,
                                EsCorrecta = o.EsCorrecta
                            }).ToList()
                        }).ToList()
                    }).ToList()
                }).ToList()
            };
        }

        private async Task<byte[]?> ConvertFileToBytes(IFormFile? file)
        {
            if (file == null) return null;
            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            return ms.ToArray();
        }
    }
}
