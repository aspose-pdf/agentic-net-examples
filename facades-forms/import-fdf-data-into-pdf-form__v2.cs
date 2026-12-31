// Import FDF Data into PDF Form
//
// Demonstrates how to bind a PDF form, import field values from an FDF file, and save the populated
// document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string basePdfPath = "BaseForm.pdf";
        const string fdfPath = "FormData.fdf";
        const string outputPath = "ImportedFdf.pdf";

        if (!File.Exists(basePdfPath))
        {
            Console.Error.WriteLine($"Base PDF not found: {basePdfPath}");
            return;
        }

        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        try
        {
            // Bind the PDF form, import FDF data from a stream, and save the result
            using (Form form = new Form())
            {
                form.BindPdf(basePdfPath);
                using (FileStream fdfStream = File.OpenRead(fdfPath))
                {
                    form.ImportFdf(fdfStream);
                }
                form.Save(outputPath);
            }

            Console.WriteLine($"Form data imported and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
