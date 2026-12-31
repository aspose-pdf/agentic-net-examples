// Extract PDF Attachments and Write Filenames
//
// Loads a PDF, extracts all embedded file attachments to a folder, and records each attachment's
// original filename in a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // kept for task context, not required for extraction

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string attachmentsFolder = "Attachments";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(attachmentsFolder);

        // List to hold attachment filenames
        List<string> attachmentNames = new List<string>();

        // Load PDF document and enumerate embedded files (attachments)
        using (Document doc = new Document(inputPath))
        {
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                // Original filename of the attachment
                string fileName = fileSpec.Name;

                // Save the attachment to the output folder using the Contents stream
                string outputFilePath = Path.Combine(attachmentsFolder, fileName);
                using (FileStream outStream = new FileStream(outputFilePath, FileMode.Create, FileAccess.Write))
                {
                    // Ensure the stream is at the beginning
                    if (fileSpec.Contents.CanSeek)
                        fileSpec.Contents.Position = 0;
                    fileSpec.Contents.CopyTo(outStream);
                }

                // Record the filename
                attachmentNames.Add(fileName);
            }
        }

        // Write all attachment names to AttachmentNames.txt
        string namesFilePath = Path.Combine(attachmentsFolder, "AttachmentNames.txt");
        File.WriteAllLines(namesFilePath, attachmentNames);

        Console.WriteLine($"Extracted {attachmentNames.Count} attachment(s).");
        Console.WriteLine($"Names written to: {namesFilePath}");
    }
}
