// Import FDF Form Fields into PDF using Form Facade
//
// Shows how to bind a PDF document, import form field definitions from an external FDF file, and
// save the updated PDF using Aspose.Pdf.Facades.Form.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";
        const string fdfPath = "fields_import1.fdf";
        const string outputPdfPath = "output061.pdf";

        // Verify input files exist
        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdfPath}");
            return;
        }
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        // Use the Form facade to import FDF data. ImportFdf works with a Stream, not a file path.
        using (Form form = new Form())
        {
            // Bind the source PDF document
            form.BindPdf(sourcePdfPath);

            // Import form field definitions/values from the external FDF file
            using (FileStream fdfStream = File.OpenRead(fdfPath))
            {
                form.ImportFdf(fdfStream);
            }

            // Save the modified PDF to the desired output path
            form.Save(outputPdfPath);
        }

        Console.WriteLine($"Form fields imported and saved to '{outputPdfPath}'.");
    }
}
