using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Resize12.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("Document has fewer than 12 pages.");
                return;
            }

            Page page12 = doc.Pages[12];
            page12.PageInfo.Width = 300;
            page12.PageInfo.Height = 400;

            doc.Save(outputPath);
        }

        Console.WriteLine($"Page 12 resized and saved to '{outputPath}'.");
    }
}