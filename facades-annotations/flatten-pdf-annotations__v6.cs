// Flatten PDF Annotations without Triggering Events
//
// Loads a PDF, disables annotation call events, flattens all annotations, and saves the resulting
// PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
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

        // PdfAnnotationEditor implements IDisposable, so we use a using block.
        using (var editor = new PdfAnnotationEditor())
        {
            // Load the PDF.
            editor.BindPdf(inputPath);

            // Create flatten settings with CallEvents disabled.
            var settings = new FlattenSettings { CallEvents = false };

            // Flatten all annotations using the settings.
            editor.FlatteningAnnotations(settings);

            // Save the flattened PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Annotations flattened and saved to '{outputPath}'.");
    }
}
