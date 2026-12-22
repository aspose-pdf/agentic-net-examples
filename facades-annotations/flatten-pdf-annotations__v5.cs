// Flatten PDF Annotations with Redactions Using Aspose.Pdf
//
// Demonstrates how to bind a PDF to PdfAnnotationEditor, configure FlattenSettings to disable
// CallEvents and apply redactions, flatten all annotations, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

// Alias to avoid the ambiguous "Form" type between Facades and Forms namespaces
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

        // Bind the PDF to the annotation editor and flatten annotations with custom settings
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);

            // Configure flatten settings: disable CallEvents and enable redaction application
            var settings = new FlattenSettings
            {
                CallEvents = false,
                ApplyRedactions = true
            };

            // Flatten all annotations (including form fields) using the configured settings
            editor.FlatteningAnnotations(settings);

            // Save the resulting PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
