// Flatten PDF Annotations with PdfAnnotationEditor
//
// Shows how to load a PDF, configure flatten settings (disable call events, enable appearance
// updates), flatten all annotations, and save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
// Alias the nested FlattenSettings class for clarity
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

        // PdfAnnotationEditor implements IDisposable, so wrap it in a using block.
        using (var editor = new PdfAnnotationEditor())
        {
            // Load the PDF document.
            editor.BindPdf(inputPath);

            // Configure flatten settings: disable JavaScript call events and enable appearance updates.
            var settings = new FlattenSettings
            {
                CallEvents = false,
                UpdateAppearances = true,
                // The other two settings are optional; set them to false for default behaviour.
                HideButtons = false,
                ApplyRedactions = false
            };

            // Flatten all annotations using the configured settings.
            editor.FlatteningAnnotations(settings);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Annotations flattened and saved to '{outputPath}'.");
    }
}
