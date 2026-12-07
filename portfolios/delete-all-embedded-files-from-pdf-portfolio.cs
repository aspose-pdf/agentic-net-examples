using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "portfolio.pdf";
        const string outputPath = "empty_portfolio.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Delete all embedded files. The collection is 1‑based and Delete expects the file name.
                for (int i = doc.EmbeddedFiles.Count; i >= 1; i--)
                {
                    string name = doc.EmbeddedFiles[i].Name;
                    doc.EmbeddedFiles.Delete(name);
                }

                // Save the empty portfolio
                doc.Save(outputPath);
            }

            Console.WriteLine($"Empty portfolio saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
