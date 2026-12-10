using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "Creator.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Read the Creator metadata from the document's Info dictionary
            string creator = doc.Info.Creator ?? string.Empty;

            // Write the Creator value to a text file
            File.WriteAllText(outputPath, creator);
        }

        Console.WriteLine($"Creator metadata written to '{outputPath}'.");
    }
}