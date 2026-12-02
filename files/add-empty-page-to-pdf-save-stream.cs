using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add an empty page at the end of the document
            doc.Pages.Add();

            // Save the modified PDF to a file stream
            using (FileStream stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                doc.Save(stream);
            }
        }

        Console.WriteLine($"PDF saved with added page to '{outputPath}'.");
    }
}