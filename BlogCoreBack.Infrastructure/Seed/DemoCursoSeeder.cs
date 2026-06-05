using BlogCoreBack.Domain.Entities.Curso;
using BlogCoreBack.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlogCoreBack.Infrastructure.Seed;

public static class DemoCursoSeeder
{
    private const string CursoTitulo = "Fundamentos de la Fe Cristiana";

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var yaExiste = await db.Cursos.AnyAsync(c => c.Titulo == CursoTitulo);
        if (yaExiste)
        {
            Console.WriteLine($"El curso \"{CursoTitulo}\" ya existe. No se insertó duplicado.");
            return;
        }

        var autorId = await db.Usuarios
            .OrderBy(u => u.Id)
            .Select(u => u.Id)
            .FirstOrDefaultAsync();

        if (autorId == 0)
        {
            throw new InvalidOperationException(
                "No hay usuarios en la base de datos. Crea al menos un usuario antes de insertar el curso demo.");
        }

        var curso = new Curso
        {
            Titulo = CursoTitulo,
            DescripcionCorta =
                "Un recorrido práctico por las bases de la fe, la vida en comunidad y el servicio cristiano.",
            DescripcionLarga =
                "Este curso está diseñado para personas que desean fortalecer su comprensión bíblica " +
                "y aplicarla en la vida diaria. Incluye tres módulos con lecciones en video, lecturas " +
                "y evaluaciones breves para reforzar lo aprendido.",
            VideoIntroUrl = null,
            ImagenDestacada = MinimalPng(),
            AutorId = autorId,
            Activo = true,
            FechaCreacion = DateTime.UtcNow,
            Modulos = CrearModulos(),
        };

        db.Cursos.Add(curso);
        await db.SaveChangesAsync();

        Console.WriteLine($"Curso demo insertado correctamente (Id: {curso.Id}).");
        Console.WriteLine($"  Módulos: {curso.Modulos.Count}");
        Console.WriteLine(
            $"  Lecciones: {curso.Modulos.Sum(m => m.Lecciones.Count)}");
        Console.WriteLine(
            $"  Preguntas: {curso.Modulos.SelectMany(m => m.Lecciones).Sum(l => l.Preguntas.Count)}");
    }

    private static List<Modulo> CrearModulos() =>
    [
        new Modulo
        {
            Titulo = "Las bases de la fe",
            Descripcion = "Conoce los pilares esenciales del cristianismo y su fundamento bíblico.",
            Orden = 1,
            Lecciones =
            [
                Leccion(
                    1,
                    "¿Qué es la fe?",
                    "<p>La fe es confianza activa en Dios. Hebreos 11:1 la describe como la <strong>certeza de lo que se espera</strong> y la convicción de lo invisible.</p><p>En esta lección aprenderás que la fe no es solo creer ideas, sino confiar en la persona de Jesús y obedecer su palabra.</p>",
                    null,
                    Pregunta(
                        "Según Hebreos 11:1, la fe es principalmente…",
                        "Una emoción pasajera",
                        "Certeza y convicción en lo que Dios promete",
                        "Solo conocimiento intelectual",
                        "Evitar responsabilidades",
                        correcta: 1)),
                Leccion(
                    2,
                    "La gracia de Dios",
                    "<p>La gracia es el favor inmerecido de Dios. No la ganamos con obras; es un regalo recibido por fe en Cristo (Efesios 2:8-9).</p><ul><li>La gracia nos salva.</li><li>La gracia nos transforma.</li><li>La gracia nos impulsa a servir.</li></ul>",
                    null),
                Leccion(
                    3,
                    "Identidad en Cristo",
                    "<p>En Cristo somos hijos de Dios, perdonados y llamados con propósito. Nuestra identidad no depende del rendimiento, sino de lo que Dios declara sobre nosotros.</p><p>Reflexiona: ¿Qué mentiras sobre ti mismo necesitas reemplazar con la verdad de las Escrituras?</p>",
                    null,
                    Pregunta(
                        "¿Qué cambia cuando aceptamos nuestra identidad en Cristo?",
                        "Debemos demostrar nuestro valor con obras",
                        "Vivimos como hijos amados y libres de culpa en Él",
                        "Ya no necesitamos comunidad",
                        "La fe deja de ser importante",
                        correcta: 1)),
            ],
        },
        new Modulo
        {
            Titulo = "Vida en comunidad",
            Descripcion = "Descubre cómo crecer espiritualmente junto a otros creyentes.",
            Orden = 2,
            Lecciones =
            [
                Leccion(
                    1,
                    "La importancia de la iglesia",
                    "<p>La iglesia no es un edificio, sino el cuerpo de Cristo. Reunirnos fortalece la fe, permite adorar juntos y sostenernos en tiempos difíciles (Hebreos 10:24-25).</p>",
                    null),
                Leccion(
                    2,
                    "Comunión y discipulado",
                    "<p>El discipulado es caminar junto a alguien para imitar a Cristo. La comunión auténtica incluye oración, accountability y servicio mutuo.</p><p><em>Pregunta de reflexión:</em> ¿A quién podrías acompañar espiritualmente esta semana?</p>",
                    null,
                    Pregunta(
                        "El discipulado cristiano busca principalmente…",
                        "Competir por liderazgo",
                        "Formar a otros a ser como Cristo",
                        "Evitar la iglesia local",
                        "Sustituir la Biblia",
                        correcta: 1)),
                Leccion(
                    3,
                    "Perdón y reconciliación",
                    "<p>Jesús enseñó que el perdón libera tanto al que perdona como al que es perdonado. La reconciliación restaura relaciones y refleja el corazón de Dios.</p>",
                    null),
                Leccion(
                    4,
                    "Adoración en la vida diaria",
                    "<p>Adorar es entregar nuestra vida a Dios en cada área: trabajo, familia, decisiones y descanso. La adoración auténtica transforma el carácter.</p>",
                    null),
            ],
        },
        new Modulo
        {
            Titulo = "Servicio y misión",
            Descripcion = "Pon en práctica tu fe sirviendo a otros con amor y propósito.",
            Orden = 3,
            Lecciones =
            [
                Leccion(
                    1,
                    "Llamado al servicio",
                    "<p>Todo creyente tiene dones para edificar a la iglesia (1 Pedro 4:10). Servir no es opcional: es la respuesta natural de quien ha sido transformado por el amor de Dios.</p>",
                    null),
                Leccion(
                    2,
                    "Evangelismo con amor",
                    "<p>Compartir el evangelio es invitar a otros a conocer a Jesús con respeto, empatía y claridad. Tu testimonio personal es una herramienta poderosa.</p>",
                    null,
                    Pregunta(
                        "Un evangelismo efectivo se caracteriza por…",
                        "Imponer creencias sin escuchar",
                        "Amor, verdad y testimonio personal",
                        "Evitar conversaciones difíciles",
                        "Solo redes sociales",
                        correcta: 1)),
                Leccion(
                    3,
                    "Viviendo con propósito",
                    "<p>Dios diseñó una misión para cada persona. Descubrirla implica orar, servir, probar y escuchar consejo maduro. El propósito siempre glorifica a Dios y bendice a otros.</p><p><strong>¡Felicitaciones!</strong> Al completar este módulo habrás recorrido todo el curso.</p>",
                    null,
                    Pregunta(
                        "¿Cuál es una señal de propósito alineado con Dios?",
                        "Solo beneficia al individuo",
                        "Glorifica a Dios y edifica a otros",
                        "Requiere fama pública",
                        "Elimina la necesidad de obediencia",
                        correcta: 1)),
            ],
        },
    ];

    private static Leccion Leccion(
        int orden,
        string titulo,
        string contenidoHtml,
        string? videoUrl,
        params Pregunta[] preguntas)
    {
        var leccion = new Leccion
        {
            Titulo = titulo,
            ContenidoHtml = contenidoHtml,
            VideoUrl = videoUrl,
            Orden = orden,
        };

        for (var i = 0; i < preguntas.Length; i++)
        {
            preguntas[i].Orden = i + 1;
            leccion.Preguntas.Add(preguntas[i]);
        }

        return leccion;
    }

    private static Pregunta Pregunta(
        string texto,
        string opcion1,
        string opcion2,
        string opcion3,
        string opcion4,
        int correcta)
    {
        var opciones = new[] { opcion1, opcion2, opcion3, opcion4 };
        return new Pregunta
        {
            TextoPregunta = texto,
            Tipo = "Multiple",
            Opciones = opciones
                .Select((textoOpcion, index) => new OpcionPregunta
                {
                    TextoOpcion = textoOpcion,
                    EsCorrecta = index == correcta,
                })
                .ToList(),
        };
    }

    private static byte[] MinimalPng() =>
        Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");
}
