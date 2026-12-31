// Export PDF Form Data to FDF using Aspose.Pdf.Facades
//
// Shows how to bind a PDF containing form fields with Aspose.Pdf.Facades.Form and export the
// collected data to an FDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormG.pdf";
        const string outputFdf = "FormG_form.fdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Open the source PDF as a stream because Form.BindPdf expects a Stream in this version.
            using (FileStream pdfStream = File.OpenRead(inputPdf))
            {
                // Form implements IDisposable, so wrap it in a using block.
                using (Form form = new Form())
                {
                    // Bind the PDF that contains the form fields.
                    form.BindPdf(pdfStream);

                    // Export the form data to an FDF file. ExportFdf also expects a Stream.
                    using (FileStream fdfStream = File.Create(outputFdf))
                    {
                        form.ExportFdf(fdfStream);
                    }
                }
            }

            Console.WriteLine($"FDF file generated: {outputFdf}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
