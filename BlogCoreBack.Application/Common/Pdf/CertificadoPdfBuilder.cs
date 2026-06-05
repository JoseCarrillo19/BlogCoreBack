using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BlogCoreBack.Application.Common.Pdf;

public static class CertificadoPdfBuilder
{
    private const string Navy = "#14213d";
    private const string NavyLight = "#1e3a5f";
    private const string Gold = "#b8860b";
    private const string GoldLight = "#d4af37";
    private const string Muted = "#5a6b7d";
    private const string Cream = "#faf8f5";

    public static byte[] Generar(
        string nombreUsuario,
        string cursoTitulo,
        decimal calificacion,
        DateTime? fechaFinalizacion)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var fecha = fechaFinalizacion ?? DateTime.UtcNow;
        var fechaLarga = fecha.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("es-ES"));
        var calificacionTexto = $"{calificacion:0}%";
        var refDoc = $"{fecha:yyyyMMdd}-{Math.Abs(nombreUsuario.GetHashCode()) % 100000:D5}";

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(0);
                page.DefaultTextStyle(x => x.FontFamily("Times New Roman").FontColor(Navy));

                page.Content().Layers(layers =>
                {
                    layers.Layer().Extend().Background(Cream);
                    layers.Layer().Extend().Padding(12).Border(3).BorderColor(Navy);
                    layers.Layer().Extend().Padding(16).Border(1).BorderColor(Gold);

                    // Todo el contenido en un solo bloque: evita ExtendVertical y el salto a página 2
                    layers.PrimaryLayer().Extend().Padding(18).AlignMiddle().AlignCenter()
                        .ScaleToFit()
                        .Width(720)
                        .Column(col =>
                        {
                            col.Spacing(0);

                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Column(left =>
                                {
                                    left.Item().Text("PIEF").FontSize(26).Bold().FontColor(Navy);
                                    left.Item().PaddingTop(2).Text("Plataforma de formación e impacto")
                                        .FontSize(9).FontColor(Muted);
                                });

                                row.ConstantItem(52).Height(52).Border(2).BorderColor(Gold)
                                    .Background(Colors.White).AlignCenter().AlignMiddle()
                                    .Text("PIEF\n★").FontSize(10).Bold().FontColor(Navy).AlignCenter();
                            });

                            col.Item().PaddingTop(12).Column(sep =>
                            {
                                sep.Item().Height(3).Background(Gold);
                                sep.Item().PaddingTop(3).Height(1).Background(NavyLight);
                            });

                            col.Item().PaddingTop(16).AlignCenter()
                                .Text("CERTIFICADO DE FINALIZACIÓN").FontSize(24).Bold().FontColor(Navy);

                            col.Item().PaddingTop(8).AlignCenter()
                                .Text("Se otorga el presente reconocimiento a").FontSize(11).FontColor(Muted);

                            col.Item().PaddingTop(10).AlignCenter()
                                .Text(nombreUsuario.ToUpperInvariant()).FontSize(21).Bold().FontColor(NavyLight);

                            col.Item().PaddingTop(8).AlignCenter()
                                .Text("por haber completado satisfactoriamente el curso").FontSize(10).FontColor(Muted);

                            col.Item().PaddingTop(10).AlignCenter().Element(box =>
                            {
                                box.MinWidth(300).MaxWidth(480).Border(1).BorderColor(GoldLight)
                                    .Background(Colors.White).PaddingVertical(10).PaddingHorizontal(24)
                                    .AlignCenter()
                                    .Text(cursoTitulo).Bold().FontSize(15).FontColor(Navy).AlignCenter();
                            });

                            col.Item().PaddingTop(14).AlignCenter().Row(stats =>
                            {
                                stats.ConstantItem(185).AlignCenter().Column(cal =>
                                {
                                    cal.Item().AlignCenter().Text("CALIFICACIÓN").FontSize(8).FontColor(Muted);
                                    cal.Item().PaddingTop(4).AlignCenter()
                                        .Text(calificacionTexto).Bold().FontSize(18).FontColor(Navy);
                                });

                                stats.ConstantItem(28).AlignMiddle().Height(32).Width(1).Background(GoldLight);

                                stats.ConstantItem(250).AlignCenter().Column(fec =>
                                {
                                    fec.Item().AlignCenter().Text("FECHA DE FINALIZACIÓN").FontSize(8).FontColor(Muted);
                                    fec.Item().PaddingTop(4).AlignCenter()
                                        .Text(fechaLarga).Bold().FontSize(10).FontColor(Navy);
                                });
                            });

                            col.Item().PaddingTop(14).Row(footer =>
                            {
                                footer.RelativeItem();

                                footer.ConstantItem(260).AlignCenter().Column(sig =>
                                {
                                    sig.Item().AlignCenter().Text("Certifica PIEF")
                                        .FontFamily(ObtenerFuenteFirma()).FontSize(26).Italic().FontColor(Navy);
                                    sig.Item().PaddingTop(5).Width(190).Height(1).Background(Navy);
                                    sig.Item().PaddingTop(5).AlignCenter()
                                        .Text("Autoridad certificadora · PIEF").FontSize(7).FontColor(Muted);
                                });

                                footer.RelativeItem().AlignRight().AlignBottom().Column(meta =>
                                {
                                    meta.Item().AlignRight().Text("Documento de constancia")
                                        .FontSize(7).Italic().FontColor(Muted);
                                    meta.Item().PaddingTop(3).AlignRight()
                                        .Text($"Ref. {refDoc}").FontSize(7).FontColor(Muted);
                                });
                            });

                            col.Item().PaddingTop(8).AlignCenter()
                                .Text("Este certificado acredita la participación y el cumplimiento de los requisitos del programa formativo.")
                                .FontSize(7).Italic().FontColor(Muted);
                        });
                });
            });
        }).GeneratePdf();
    }

    private static string ObtenerFuenteFirma()
    {
        if (OperatingSystem.IsWindows())
            return "Segoe Script";
        if (OperatingSystem.IsMacOS())
            return "Snell Roundhand";
        return "Times New Roman";
    }
}
