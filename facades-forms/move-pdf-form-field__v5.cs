// Move PDF Form Field to New Position
//
// Shows how to load a PDF, bind it to Aspose.Pdf.Facades.FormEditor, move a form field called
// 'Address' to specific coordinates, and save the updated document.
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
        const string inputPath  = "source.pdf";
        const string outputPath = "moved5.pdf";
        const string fieldName  = "Address";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Bind the PDF document to the editor.
            editor.BindPdf(inputPath);

            // Move the specified form field to the new coordinates.
            // FormEditor.MoveField(string fieldName, float llx, float lly, float urx, float ury)
            editor.MoveField(fieldName, 180f, 230f, 280f, 330f);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' moved and saved to '{outputPath}'.");
    }
}
