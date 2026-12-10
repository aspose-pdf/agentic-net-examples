using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "KeywordsRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the Keywords metadata to an empty string
            doc.Info.Keywords = string.Empty;

            // Save the modified PDF
            doc.Save(outputPath);

            // Extract XMP metadata for confirmation using the core API
            string xmpXml = string.Empty;
            using (MemoryStream ms = new MemoryStream())
            {
                doc.GetXmpMetadata(ms);
                if (ms.Length > 0)
                {
                    ms.Position = 0;
                    xmpXml = Encoding.UTF8.GetString(ms.ToArray());
                }
            }

            Console.WriteLine("Extracted XMP metadata:");
            Console.WriteLine(xmpXml);
        }

        Console.WriteLine($"Keywords cleared and saved to '{outputPath}'.");
    }
}
