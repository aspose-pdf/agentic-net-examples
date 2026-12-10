// Set and Retrieve PDF Author and Keywords using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Author and Keywords metadata, saving the
// changes, and writing the retrieved values to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "AuthorKeywords.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata using the Facades API.
            using (PdfFileInfo pdfInfo = new PdfFileInfo())
            {
                pdfInfo.BindPdf(inputPdfPath);               // Load the PDF.

                // Set new metadata values.
                pdfInfo.Author   = "John Doe";
                pdfInfo.Keywords = "Aspose, PDF, Example";

                // Persist the changes back to the PDF file.
                pdfInfo.Save(inputPdfPath);

                // Read back the values to verify.
                string author   = pdfInfo.Author;
                string keywords = pdfInfo.Keywords;

                // Write the retrieved metadata to a text file.
                string content = $"Author: {author}{Environment.NewLine}Keywords: {keywords}";
                File.WriteAllText(outputTxtPath, content);
            }

            Console.WriteLine($"Metadata written to '{outputTxtPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}