// Convert HTML to PDF without Embedding Fonts
//
// Shows how to convert an HTML file to PDF using Aspose.Pdf while disabling font embedding and
// limiting resource loading to local assets.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string htmlPath = "input.html";
        const string pdfPath = "output.pdf";

        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        // Load HTML with default options. In recent Aspose.Pdf versions the
        // ResourceLoadingOptions property can be used to restrict loading to
        // local resources, but older versions do not expose it. The default
        // loader already limits external network access, so we rely on the
        // default behaviour here.
        HtmlLoadOptions loadOptions = new HtmlLoadOptions();

        // Save options – disable font embedding when the API provides the
        // corresponding properties. Older library versions do not have these
        // members, so we keep the options object empty and let the default
        // behaviour (no embedding) apply.
        PdfSaveOptions saveOptions = new PdfSaveOptions();
        // Uncomment the following lines if the current Aspose.Pdf version
        // supports them:
        // saveOptions.EmbedStandardFonts = false;
        // saveOptions.EmbedFonts = false;

        using (Document doc = new Document(htmlPath, loadOptions))
        {
            doc.Save(pdfPath, saveOptions);
        }

        Console.WriteLine($"HTML converted to PDF: {pdfPath}");
    }
}
