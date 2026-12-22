// Flatten PDF Annotations with Custom Settings
//
// Shows how to load a PDF, bind it to PdfAnnotationEditor, configure flatten settings (disable
// CallEvents, hide buttons), flatten all annotations, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;
// Alias the nested FlattenSettings class to avoid ambiguity between Facades.Form and Forms.Form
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

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // PdfAnnotationEditor implements IDisposable, so use a using block
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the document to the editor
                editor.BindPdf(doc);

                // Create flattening settings – CallEvents and HideButtons are the required options
                var settings = new FlattenSettings
                {
                    CallEvents = false,   // Do not invoke JavaScript events while flattening
                    HideButtons = true,   // Hide annotation toolbar buttons in the flattened result
                    // The other two properties are optional; set them to true if you need them
                    UpdateAppearances = true,
                    ApplyRedactions = false
                };

                // Flatten all annotations using the custom settings
                editor.FlatteningAnnotations(settings);

                // Save the flattened PDF
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
