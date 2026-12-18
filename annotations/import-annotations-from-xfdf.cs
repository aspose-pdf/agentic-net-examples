// Import XFDF Annotations into PDF
//
// Shows how to load a PDF, read XFDF annotation data from a stream, import the annotations into the
// document, and save the updated PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to the source PDF, the XFDF data, and the output PDF
        const string inputPdfPath = "input.pdf";
        const string xfdfPath = "annotations.xfdf";
        const string outputPdfPath = "output.pdf";

        // Verify that the required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF not found: {xfdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Read the XFDF content into a memory stream
                byte[] xfdfBytes = File.ReadAllBytes(xfdfPath);
                using (MemoryStream xfdfStream = new MemoryStream(xfdfBytes))
                {
                    // Import the XFDF annotations into the PDF
                    pdfDoc.ImportAnnotationsFromXfdf(xfdfStream);
                }

                // Save the updated PDF
                pdfDoc.Save(outputPdfPath);
            }

            Console.WriteLine($"Annotations imported and PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
