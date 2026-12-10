using System;
using System.IO;
using Aspose.Pdf; // Aspose.Pdf namespace contains Document and DocumentInfo

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "Keywords.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Retrieve the Keywords metadata from the document's Info dictionary
            string keywords = doc.Info.Keywords ?? string.Empty;

            // Write the keywords to a text file (overwrites if the file exists)
            File.WriteAllText(outputTxtPath, keywords);
        }

        Console.WriteLine($"Keywords extracted to '{outputTxtPath}'.");
    }
}