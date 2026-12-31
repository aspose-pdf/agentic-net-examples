// Import XFDF Data into PDF Form using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a target PDF, import form field values from an XFDF file, and save the
// updated document using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "XFDFTarget.pdf";
        const string xfdfPath = "DataImport.xfdf";
        const string outputPath = "ImportedXfdf.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfPath}");
            return;
        }

        try
        {
            using (Form form = new Form())
            {
                // Bind the target PDF
                form.BindPdf(pdfPath);

                // Import form fields from XFDF – ImportXfdf expects a Stream, not a file path
                using (FileStream xfdfStream = File.OpenRead(xfdfPath))
                {
                    form.ImportXfdf(xfdfStream);
                }

                // Save the result
                form.Save(outputPath);
            }

            Console.WriteLine($"Imported XFDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
