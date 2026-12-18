// Extract PDF Attachment Names and Generate Report
//
// Loads a PDF using Aspose.Pdf, enumerates all embedded file attachments, collects their original
// file names, and writes the list to a text report.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string reportPath = "attachments_report.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        {
            var attachmentNames = new List<string>();

            // The EmbeddedFiles collection contains FileSpecification objects.
            foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
            {
                // The Name property holds the original file name of the attachment.
                attachmentNames.Add(fileSpec.Name);
            }

            // Write the file names to a text report (empty if no attachments).
            File.WriteAllLines(reportPath, attachmentNames);
        }

        Console.WriteLine($"Attachment report written to '{reportPath}'.");
    }
}