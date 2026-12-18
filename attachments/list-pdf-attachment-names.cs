// List PDF Attachment Names and Save to Text File
//
// Loads a PDF document, iterates over its embedded file attachments, extracts each attachment's
// name using FileSpecification.Name, and writes the names to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "attachments_list.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // The collection of embedded file attachments (no explicit collection type needed)
            var attachments = doc.EmbeddedFiles;

            // Write attachment names to a text file
            using (StreamWriter writer = new StreamWriter(outputTxtPath, false))
            {
                foreach (FileSpecification fileSpec in attachments)
                {
                    // FileSpecification.Name holds the attachment file name
                    writer.WriteLine(fileSpec.Name);
                }
            }
        }

        Console.WriteLine($"Attachment list written to '{outputTxtPath}'.");
    }
}
