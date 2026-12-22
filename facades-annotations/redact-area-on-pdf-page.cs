// Redact PDF Area with LightGray Fill Using PdfAnnotationEditor
//
// Demonstrates loading a PDF, adding a redaction annotation on page 5 with a LightGray fill,
// flattening the annotation to apply the redaction, and saving the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "redacted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define the rectangle to redact on page 5 (coordinates in points)
        var rect = new Rectangle(100, 500, 300, 550);

        // Create a redaction annotation with LightGray fill color
        var redaction = new RedactionAnnotation(doc.Pages[5], rect)
        {
            FillColor = Color.LightGray
        };
        doc.Pages[5].Annotations.Add(redaction);

        // Bind the document to the annotation editor
        using (var editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(doc);

            // Apply redactions while flattening annotations
            var settings = new FlattenSettings
            {
                ApplyRedactions = true,
                CallEvents = false,
                HideButtons = true,
                UpdateAppearances = true
            };
            editor.FlatteningAnnotations(settings);

            // Save the redacted PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
    }
}
