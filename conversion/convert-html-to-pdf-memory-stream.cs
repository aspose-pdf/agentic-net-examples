// HTML to PDF Conversion Using MemoryStream
//
// Demonstrates loading an HTML file with Aspose.Pdf, converting it to PDF, saving the PDF into a
// MemoryStream, extracting the byte array, and writing the result to a local file.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string htmlPath = "input.html";
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(htmlPath))
        {
            Console.Error.WriteLine($"HTML file not found: {htmlPath}");
            return;
        }

        try
        {
            // Load the HTML file. HtmlLoadOptions is optional but explicit.
            using (Document pdfDoc = new Document(htmlPath, new HtmlLoadOptions()))
            {
                // Save the PDF to a memory stream.
                using (MemoryStream pdfStream = new MemoryStream())
                {
                    pdfDoc.Save(pdfStream);               // saves as PDF by default
                    byte[] pdfBytes = pdfStream.ToArray(); // get the PDF bytes

                    // Persist the PDF bytes to a local file.
                    File.WriteAllBytes(outputPdfPath, pdfBytes);
                }
            }

            Console.WriteLine($"HTML converted to PDF and saved to '{outputPdfPath}'.");
        }
        catch (TypeInitializationException)
        {
            // HTML conversion requires GDI+ and is Windows‑only.
            Console.WriteLine("HTML to PDF conversion requires Windows (GDI+). Operation skipped on this platform.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}