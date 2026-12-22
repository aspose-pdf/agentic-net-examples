// Flatten PDF Annotations with Redactions using Aspose.Pdf
//
// Shows how to load a PDF, bind it to PdfAnnotationEditor, configure Form.FlattenSettings to
// disable form events, apply redactions and update appearances, flatten all annotations, and save
// the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
// Alias the nested FlattenSettings type to avoid ambiguity between Facades.Form and Forms.Form
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "flattened.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (var doc = new Document(inputPath))
        {
            // Bind the document to the annotation editor facade
            using (var editor = new PdfAnnotationEditor())
            {
                editor.BindPdf(doc);

                // Create flatten settings instance and configure it
                var settings = new FlattenSettings
                {
                    CallEvents        = false, // do not invoke form events
                    ApplyRedactions   = true,  // apply redaction annotations
                    UpdateAppearances = true,  // update appearance streams
                    HideButtons       = false  // optional – keep default value
                };

                // Flatten all annotations using the specified settings
                editor.FlatteningAnnotations(settings);

                // Save the modified PDF
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
