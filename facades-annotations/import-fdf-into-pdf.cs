// Import Form Field Values from FDF into PDF
//
// Shows how to load a PDF, import form data from an FDF file using the Form facade, and save the
// resulting filled PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";   // source PDF with form fields
        const string fdfPath = "data.fdf";    // FDF file containing field values
        const string outputPath = "filled_output.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF not found: {fdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Form facade works on an existing Document; also wrap in using
            using (Form form = new Form(pdfDoc))
            {
                // Import field values from the FDF file into the PDF form.
                // ImportFdf expects a Stream, so open the file as a FileStream.
                using (FileStream fdfStream = File.OpenRead(fdfPath))
                {
                    form.ImportFdf(fdfStream);
                }
            }

            // Save the updated PDF; Document.Save(string) writes PDF regardless of extension
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Form fields imported from '{fdfPath}' and saved to '{outputPath}'.");
    }
}
