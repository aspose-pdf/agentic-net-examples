// Set PDF Author and Keywords with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, set the Author and Keywords
// metadata, save the changes, and write the values to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "AuthorKeywords.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF metadata using the Facades API
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Associate the PDF file with the PdfFileInfo object
            pdfInfo.BindPdf(inputPdf);

            // Set new Author and Keywords values
            pdfInfo.Author = "John Doe";
            pdfInfo.Keywords = "Aspose, PDF, Metadata";

            // Persist the changes back to the PDF file (Save requires an output path)
            pdfInfo.Save(inputPdf);

            // Retrieve the values to verify they were saved
            string author = pdfInfo.Author;
            string keywords = pdfInfo.Keywords;

            // Write the retrieved metadata to a text file
            try
            {
                File.WriteAllText(outputTxt,
                    $"Author: {author}{Environment.NewLine}Keywords: {keywords}");
                Console.WriteLine($"Metadata written to '{outputTxt}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error writing output file: {ex.Message}");
            }
        }
    }
}
