// Export PDF Form to XFDF using Aspose.Pdf.Facades.Form
//
// Demonstrates loading a PDF with form fields via Aspose.Pdf.Facades.Form and exporting the form
// data to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath  = "FormA.pdf";
        const string xfdfPath = "FormA_form.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Form implements IDisposable, so we can safely use a using block.
            using (Form form = new Form())
            {
                form.BindPdf(pdfPath); // Load the PDF containing the form fields

                // ExportXfdf expects a Stream, not a file path.
                using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
                {
                    form.ExportXfdf(xfdfStream);
                }
            }

            Console.WriteLine($"XFDF exported to '{xfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
