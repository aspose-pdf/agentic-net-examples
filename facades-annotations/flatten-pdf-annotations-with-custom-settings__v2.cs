// Flatten PDF Annotations with Custom Settings
//
// Demonstrates how to load a PDF, bind it to a PdfAnnotationEditor, configure flatten settings
// (disable CallEvents, preserve appearances, apply redactions), flatten all annotations, and save
// the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
// Alias the nested FlattenSettings type for readability
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "flattened_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (var doc = new Document(inputPath))
        {
            // Bind the document to the annotation editor
            using (var editor = new PdfAnnotationEditor())
            {
                editor.BindPdf(doc);

                // Create flatten settings – CallEvents disabled, keep appearance, apply redactions
                var settings = new FlattenSettings
                {
                    CallEvents = false,
                    UpdateAppearances = true,   // preserve appearance streams
                    ApplyRedactions = true      // apply redaction flattening
                };

                // Flatten all annotations using the specified settings
                editor.FlatteningAnnotations(settings);

                // Save the flattened PDF
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
