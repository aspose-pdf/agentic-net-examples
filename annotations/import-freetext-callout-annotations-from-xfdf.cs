// Import FreeText Callout Annotation from XFDF
//
// Demonstrates how to import a FreeText annotation with a callout line from an XFDF stream into an
// existing PDF and save the result using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "output.pdf";

        string xfdfContent = @"<?xml version='1.0' encoding='UTF-8'?>
<xfdf xmlns='http://ns.adobe.com/xfdf/'>
  <annots>
    <freeText
        page='1'
        rect='100,500,300,550'
        contents='Callout text'
        calloutLine='150,525,200,525'
        color='255,0,0'
        opacity='0.5'
        borderStyle='solid'
        borderWidth='1'/>
  </annots>
</xfdf>";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(pdfPath))
        {
            // Convert the XFDF string to a memory stream
            using (MemoryStream xfdfStream = new MemoryStream(Encoding.UTF8.GetBytes(xfdfContent)))
            {
                // Import annotations from the XFDF stream using the core API
                doc.ImportAnnotationsFromXfdf(xfdfStream);
            }

            // Save the PDF with the imported annotations
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotations imported and saved to '{outputPath}'.");
    }
}
