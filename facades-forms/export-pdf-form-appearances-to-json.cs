// Export PDF Form Field Appearances to JSON
//
// Shows how to bind a PDF document to the Aspose.Pdf.Facades.Form facade and export each form
// field's appearance details into a formatted JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "appearance.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        var document = new Document(inputPdfPath);

        // Enable automatic field recalculation – property belongs to Document.Form
        document.Form.AutoRecalculate = true;

        // Bind the document to the Form facade (Aspose.Pdf.Facades)
        using (var formFacade = new Form(document))
        {
            // Export each form field's appearance details to JSON
            using (var jsonStream = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            {
                // ExportJson(stream, indented) – true for pretty‑printed output
                formFacade.ExportJson(jsonStream, true);
            }
        }

        Console.WriteLine($"Form appearance details exported to '{outputJsonPath}'.");
    }
}
