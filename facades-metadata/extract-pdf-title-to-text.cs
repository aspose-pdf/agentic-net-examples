// Extract PDF Title and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf, read the document's Title metadata, and write it
// to a plain text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "TitleOutput.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Document (not PdfFileInfo) provides access to PDF metadata such as Title.
            using (Document doc = new Document(pdfPath))
            {
                // The Title is stored in the DocumentInfo (Info) object.
                string title = doc.Info?.Title ?? string.Empty;

                // Write the title to the output text file.
                File.WriteAllText(outputPath, title);
            }

            Console.WriteLine($"Title extracted and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
