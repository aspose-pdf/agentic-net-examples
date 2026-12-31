// Export PDF Form to XFDF using Aspose.Pdf.Facades.Form
//
// Demonstrates how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the
// form data to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormH.pdf";
        const string outputXfdf = "FormH_form.xfdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Form implements IDisposable – use a using block
        using (var form = new Form())
        {
            try
            {
                // Bind the PDF that contains the form fields
                form.BindPdf(inputPdf);

                // ExportXfdf expects a Stream, not a file path
                using (var outStream = File.Create(outputXfdf))
                {
                    form.ExportXfdf(outStream);
                }

                Console.WriteLine($"XFDF file created: {outputXfdf}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
