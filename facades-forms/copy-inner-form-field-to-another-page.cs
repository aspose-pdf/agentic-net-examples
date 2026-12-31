// Copy Inner Form Field to Another Page
//
// Shows how to bind a PDF, copy an inner form field definition to a specific page and coordinates,
// and save the modified document using Aspose.Pdf FormEditor.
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
        const string outputPath = "output049.pdf";
        const string fieldName  = "CustomerName";
        const int    targetPage = 2;
        const double posX       = 200;
        const double posY       = 300;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so we can use a using block.
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the source PDF document.
            formEditor.BindPdf(inputPath);

            // Copy the inner field definition "CustomerName" to page 2 at (200,300).
            // The current API requires a page name (string) as the second argument.
            // Passing null or an empty string works when the PDF does not use named pages.
            formEditor.CopyInnerField(fieldName, null, targetPage, (float)posX, (float)posY);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Field '{fieldName}' copied to page {targetPage} at ({posX},{posY}) and saved as '{outputPath}'.");
    }
}
