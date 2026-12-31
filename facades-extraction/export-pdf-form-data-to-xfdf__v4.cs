// Export PDF Form Data to XFDF
//
// Demonstrates how to load a PDF containing form fields with Aspose.Pdf.Facades.Form, bind the
// document, and export the form data to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "FormE.pdf";
        const string outputXfdf = "FormE_form.xfdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // Form implements IDisposable; ensure deterministic disposal
            using (Form form = new Form())
            {
                // Load the PDF that contains the form fields
                form.BindPdf(inputPdf);

                // Export the form data to XFDF format – ExportXfdf expects a Stream
                using (FileStream xfdfStream = File.Create(outputXfdf))
                {
                    form.ExportXfdf(xfdfStream);
                }
            }

            Console.WriteLine($"XFDF file created: {outputXfdf}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
