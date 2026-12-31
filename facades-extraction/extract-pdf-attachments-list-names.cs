// Extract PDF Attachments and List Their Names
//
// Demonstrates how to bind a PDF with PdfExtractor, extract all embedded attachments, retrieve
// their file names, and write the list to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string listPath = "AttachmentsList.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfExtractor implements IDisposable – ensure deterministic disposal
            using (PdfExtractor extractor = new PdfExtractor())
            {
                // Bind the PDF document to the extractor
                extractor.BindPdf(pdfPath);

                // Extract all attachments from the bound PDF (method name is singular)
                extractor.ExtractAttachment();

                // Retrieve the names of the extracted attachments – returns IList<string>
                IList<string> attachmentNames = extractor.GetAttachNames();

                // Write the attachment names to a text file
                File.WriteAllLines(listPath, attachmentNames);
            }

            Console.WriteLine($"Attachment list written to '{listPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
