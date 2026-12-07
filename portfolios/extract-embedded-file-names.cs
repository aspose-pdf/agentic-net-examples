using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "names.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        {
            var embeddedFiles = doc.EmbeddedFiles;
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (FileSpecification fileSpec in embeddedFiles)
                {
                    writer.WriteLine(fileSpec.Name);
                }
            }
        }

        Console.WriteLine($"Embedded file names written to {outputPath}");
    }
}