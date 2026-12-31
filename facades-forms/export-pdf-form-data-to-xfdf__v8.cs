// Export PDF Form Data to XFDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing a form and export its current form field values to an
// XFDF file using the Aspose.Pdf.Facades.Form class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xfdfPath = "output.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Form facade provides operations on PDF form fields
            using (Form form = new Form())
            {
                // Load the PDF that contains the form
                form.BindPdf(pdfPath);

                // Export the current form data to an XFDF file (method expects a Stream)
                using (FileStream xfdfStream = new FileStream(xfdfPath, FileMode.Create, FileAccess.Write))
                {
                    form.ExportXfdf(xfdfStream);
                }
            }

            Console.WriteLine($"Form data successfully exported to '{xfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
