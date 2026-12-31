// List PDF Form Field Names Using Aspose.Pdf Facade
//
// Demonstrates loading a PDF, binding it to the Form facade, retrieving all form field names, and
// writing them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "fields.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document first.
        using (Document doc = new Document(pdfPath))
        {
            // Bind the document to the Form facade.
            using (Form formFacade = new Form(doc))
            {
                // Retrieve all form field names via the FieldNames property.
                string[] fieldNames = formFacade.FieldNames ?? Array.Empty<string>();

                // Write each field name to a text file.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (string name in fieldNames)
                    {
                        writer.WriteLine(name);
                    }
                }
            }
        }

        Console.WriteLine($"Form field names have been written to '{outputPath}'.");
    }
}
