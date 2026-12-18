// Create FreeText Callout Annotation via XFDF
//
// Demonstrates how to build an XFDF string that defines a FreeText annotation with a callout line,
// import it into a PDF document, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPdf = "output.pdf";

        // 1. Create a blank PDF with a single page
        using (Document doc = new Document())
        {
            doc.Pages.Add(); // page numbers are 1‑based in the core API
        
            // 2. Build an XFDF string that defines a FreeText annotation with a callout line
            //    The XFDF format follows the Adobe specification – the <callout> element contains three <point> elements.
            string xfdf = "<?xml version='1.0' encoding='UTF-8'?>\n" +
                         "<xfdf xmlns='http://ns.adobe.com/xfdf/'>\n" +
                         "  <annots>\n" +
                         "    <freeText page='0' rect='100 500 300 600' contents='Callout annotation' intent='FreeTextCallout'>\n" +
                         "      <callout>\n" +
                         "        <point x='150' y='550'/>\n" +
                         "        <point x='200' y='560'/>\n" +
                         "        <point x='250' y='570'/>\n" +
                         "      </callout>\n" +
                         "    </freeText>\n" +
                         "  </annots>\n" +
                         "</xfdf>";

            // 3. Import the XFDF into the document.  The API accepts a stream, so we wrap the string in a MemoryStream.
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(xfdf)))
            {
                doc.ImportAnnotationsFromXfdf(ms);
            }

            // 4. Save the resulting PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
