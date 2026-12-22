// Delete Annotations and Flatten PDF with Custom Settings
//
// The example loads a PDF, disables annotation CallEvents, removes all annotations via
// PdfAnnotationEditor, flattens any remaining annotations with custom settings, then flattens form
// fields and saves the result.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a FlattenSettings instance and disable CallEvents as required
            var annotationFlattenSettings = new FlattenSettings
            {
                CallEvents = false // other properties keep their default values (false)
            };

            // Bind the document to PdfAnnotationEditor (facade API)
            using (PdfAnnotationEditor annotEditor = new PdfAnnotationEditor())
            {
                annotEditor.BindPdf(doc);

                // Delete all annotations from the document
                annotEditor.DeleteAnnotations();

                // Flatten any remaining annotations using the custom settings
                annotEditor.FlatteningAnnotations(annotationFlattenSettings);
            }

            // Flatten remaining form fields using default settings
            doc.Form.Flatten();

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
