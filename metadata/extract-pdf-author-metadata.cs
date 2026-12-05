using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputTxt = "Author.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Read the Author metadata; fallback to empty string if not set
            string author = doc.Info.Author ?? string.Empty;

            // Write the author name to a plain text file
            File.WriteAllText(outputTxt, author);
        }

        Console.WriteLine($"Author saved to '{outputTxt}'.");
    }
}