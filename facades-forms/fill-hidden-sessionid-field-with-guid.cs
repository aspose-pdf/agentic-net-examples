// Fill Hidden SessionID Form Field in PDF
//
// Shows how to load a PDF, locate a hidden form field named "SessionID", assign a new GUID to it,
// and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SessionFilled.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Generate a new GUID for the hidden SessionID field
        string sessionId = Guid.NewGuid().ToString();

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Locate the hidden field named "SessionID" and set its value
        var field = doc.Form?.Fields?.FirstOrDefault(f =>
            string.Equals(f.FullName, "SessionID", StringComparison.Ordinal) ||
            string.Equals(f.Name, "SessionID", StringComparison.Ordinal));

        if (field != null)
        {
            field.Value = sessionId; // assign GUID to the field
        }
        else
        {
            Console.Error.WriteLine("Field 'SessionID' not found in the PDF.");
        }

        // Persist the changes to a new file
        doc.Save(outputPath);

        Console.WriteLine($"PDF saved with SessionID = {sessionId} to '{outputPath}'.");
    }
}
