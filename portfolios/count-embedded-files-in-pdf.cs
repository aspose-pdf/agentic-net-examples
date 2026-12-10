// Count Embedded Files in PDF
//
// Shows how to retrieve the EmbeddedFileCollection from a PDF using Aspose.Pdf, count the embedded
// files, and write the count to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "count.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Retrieve the collection of embedded files (may be null if none exist)
            EmbeddedFileCollection embeddedFiles = doc.EmbeddedFiles;

            // Determine the count safely
            int count = embeddedFiles?.Count ?? 0;

            // Write the count to a text file
            File.WriteAllText(outputTxt, count.ToString());

            Console.WriteLine($"Embedded file count: {count}");
            Console.WriteLine($"Count written to '{outputTxt}'.");
        }
    }
}