// Count PDF Attachments and Save to Text File
//
// Demonstrates loading a PDF with Aspose.Pdf, enumerating its embedded file attachments, counting
// them, and writing the count to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "attachmentCount.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdf))
            {
                // The EmbeddedFiles collection contains all file attachments
                int attachmentCount = doc.EmbeddedFiles.Count;

                // Store the count in a text file
                File.WriteAllText(outputTxt, attachmentCount.ToString());

                Console.WriteLine($"Attachments found: {attachmentCount}");
                Console.WriteLine($"Count saved to {outputTxt}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}