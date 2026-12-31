// Add Text Field to PDF Using FormEditor
//
// Shows how to bind an existing PDF with the FormEditor facade, add a new text field at recorded
// coordinates, and save the modified document as a new PDF.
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
        const string inputPath = "input.pdf";
        const string outputPath = "NewField.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the existing PDF to the FormEditor facade and add a new text field
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // -----------------------------------------------------------------
            // Coordinates for the new text field (replace with your recorded values)
            // -----------------------------------------------------------------
            const int    pageNumber = 1;   // page where the field will be added
            const float  llx        = 100f; // lower‑left X
            const float  lly        = 150f; // lower‑left Y
            const float  urx        = 300f; // upper‑right X
            const float  ury        = 170f; // upper‑right Y

            // Add a new empty text field at the specified location using AddField
            editor.AddField(FieldType.Text, "NewTextField", pageNumber, llx, lly, urx, ury);

            // Save the modified PDF to a new file
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF with new field saved to '{outputPath}'.");
    }
}
