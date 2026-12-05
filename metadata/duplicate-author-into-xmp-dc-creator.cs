using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "AuthorDuplicatedInXmp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the Author from the document's Info dictionary
            string author = doc.Info.Author;

            // Duplicate the Author into XMP Dublin Core creator field
            if (!string.IsNullOrEmpty(author))
            {
                // The native XMP metadata is exposed via the Metadata dictionary.
                // dc:creator expects a sequence, so we assign a string array.
                doc.Metadata["dc:creator"] = new string[] { author };
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with duplicated author to '{outputPath}'.");
    }
}
