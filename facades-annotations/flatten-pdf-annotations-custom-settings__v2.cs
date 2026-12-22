// Flatten PDF Annotations with Custom Settings
//
// Shows how to disable form events, hide annotation toolbar buttons, update appearances, and
// flatten all annotations in a PDF using Aspose.Pdf's PdfAnnotationEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
// Alias the nested FlattenSettings class to avoid ambiguity with Aspose.Pdf.Facades.Form
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "flattened.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Configure flatten settings: disable form events, hide annotation toolbar buttons, and update appearances
        var settings = new FlattenSettings
        {
            CallEvents = false,
            HideButtons = true,
            UpdateAppearances = true,
            // ApplyRedactions can be set if needed; leaving false keeps original redaction behavior
            ApplyRedactions = false
        };

        // Use PdfAnnotationEditor to bind, flatten, and save the PDF
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);
            // Flatten all annotations using the configured settings
            editor.FlatteningAnnotations(settings);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
