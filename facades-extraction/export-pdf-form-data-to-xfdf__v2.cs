// Export PDF Form Data to XFDF using Aspose.Pdf.Facades.Form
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
        const string inputPdf = "FormC.pdf";
        const string outputXfdf = "FormC_form.xfdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Form implements IDisposable, so use a using block
        using (Form pdfForm = new Form())
        {
            try
            {
                // Bind the PDF document containing the form fields
                pdfForm.BindPdf(inputPdf);

                // Export the form data to XFDF format – ExportXfdf expects a Stream
                using (FileStream xfdfStream = File.Create(outputXfdf))
                {
                    pdfForm.ExportXfdf(xfdfStream);
                }

                Console.WriteLine($"XFDF file created: {outputXfdf}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing form: {ex.Message}");
            }
        }
    }
}
