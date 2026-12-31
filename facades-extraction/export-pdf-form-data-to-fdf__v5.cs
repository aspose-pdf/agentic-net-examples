// Export PDF Form Data to FDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields with the Aspose.Pdf.Facades.Form class and
// export the form data to an FDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "FormC.pdf";
        const string fdfPath = "FormC_form.fdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // Create Form facade and ensure proper disposal
            using (Form form = new Form())
            {
                // Bind the PDF that contains the form fields
                form.BindPdf(pdfPath);

                // Export the form data to an FDF file – ExportFdf expects a Stream
                using (FileStream fdfStream = new FileStream(fdfPath, FileMode.Create, FileAccess.Write))
                {
                    form.ExportFdf(fdfStream);
                }
            }

            Console.WriteLine($"FDF exported to '{fdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
