// Import FDF Data into PDF Using Form Facade
//
// Demonstrates how to bind a PDF template, import FDF data from a read‑only file using a FileStream
// with FileAccess.Read, and save the resulting PDF with Aspose.Pdf's Form facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string templatePdfPath = "template.pdf";
        const string fdfPath = @"C:\ReadOnlyDir\data.fdf";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(templatePdfPath))
        {
            Console.Error.WriteLine($"Template PDF not found: {templatePdfPath}");
            return;
        }

        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF file not found: {fdfPath}");
            return;
        }

        // Use the Form facade – it provides BindPdf, ImportFdf and Save methods.
        using (var form = new Form())
        {
            // Bind the PDF template.
            form.BindPdf(templatePdfPath);

            // Open the FDF file in read‑only mode and import its data.
            using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                form.ImportFdf(fdfStream);
            }

            // Save the resulting PDF.
            form.Save(outputPdfPath);
        }

        Console.WriteLine($"FDF data applied and saved to '{outputPdfPath}'.");
    }
}
