// Fill XFA Form Fields in PDF with Sample Values
//
// Demonstrates how to enumerate XFA form fields in a PDF, assign sample data to each field, and
// save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "xfa_filled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that the PDF contains an XFA form
            if (doc.Form != null && doc.Form.HasXfa && doc.Form.XFA != null)
            {
                string[] fieldNames = doc.Form.XFA.FieldNames;
                if (fieldNames != null && fieldNames.Length > 0)
                {
                    foreach (string fieldName in fieldNames)
                    {
                        // Fill each XFA field using the indexer syntax
                        doc.Form.XFA[fieldName] = $"Sample_{fieldName}";
                    }
                }
                else
                {
                    Console.WriteLine("No XFA fields found in the document.");
                }
            }
            else
            {
                Console.WriteLine("Document does not contain XFA form fields.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"XFA fields filled and saved to '{outputPath}'.");
    }
}
