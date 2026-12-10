using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "pagecount.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Process paragraphs to update layout and potentially modify page count
            doc.ProcessParagraphs();

            // Retrieve the resulting page count
            int pageCount = doc.Pages.Count;

            // Write the page count to a CSV file
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("PageCount"); // CSV header
                writer.WriteLine(pageCount);   // CSV value
            }
        }

        Console.WriteLine($"Page count saved to '{csvPath}'.");
    }
}