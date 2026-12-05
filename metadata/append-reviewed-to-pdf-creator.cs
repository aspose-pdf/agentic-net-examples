using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "CreatorAppended.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the existing Creator value from the document info
            string creator = doc.Info.Creator ?? string.Empty;

            // Append the "(Reviewed)" suffix
            string newCreator = creator + " (Reviewed)";

            // Update the standard PDF Info field
            doc.Info.Creator = newCreator;

            // Update XMP metadata (dc:creator) via the Document.Metadata dictionary
            // Aspose.Pdf automatically handles the required namespace for the "dc" prefix.
            doc.Metadata["dc:creator"] = newCreator;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Creator updated and saved to '{outputPath}'.");
    }
}
