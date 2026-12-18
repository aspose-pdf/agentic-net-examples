// Extract PDF Attachment Names with Fallback
//
// Shows how to read embedded file specifications from a PDF, generate a fallback name when the Name
// property is empty, and save all attachment names to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputTxt = "attachments.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Access the collection of embedded files (attachments)
                var embeddedFiles = doc.EmbeddedFiles;

                // Write attachment names to a text file
                using (StreamWriter writer = new StreamWriter(outputTxt, false))
                {
                    int index = 1;
                    foreach (FileSpecification fileSpec in embeddedFiles)
                    {
                        // Use the Name property; generate a fallback if it is empty or whitespace
                        string name = fileSpec.Name;
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            name = $"attachment_{index}";
                        }

                        writer.WriteLine(name);
                        index++;
                    }
                }
            }

            Console.WriteLine($"Attachment names saved to '{outputTxt}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}