// Generate PDF from XML and XSLT using Aspose.Pdf
//
// The example transforms an XML file with an XSLT stylesheet into HTML, then loads the HTML into an
// Aspose.Pdf Document and saves it as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Xsl;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string xmlPath = "data.xml";
        const string xsltPath = "template.xslt";
        const string outputPdf = "output.pdf";

        // Verify input files exist
        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }
        if (!File.Exists(xsltPath))
        {
            Console.Error.WriteLine($"XSLT file not found: {xsltPath}");
            return;
        }

        // Transform XML + XSLT to HTML (Aspose.Pdf can render HTML to PDF)
        string htmlContent = TransformXmlToHtml(xmlPath, xsltPath);

        // Load the generated HTML into a PDF document and save it
        using (var htmlStream = new MemoryStream(Encoding.UTF8.GetBytes(htmlContent)))
        {
            var loadOptions = new HtmlLoadOptions();
            using (Document doc = new Document(htmlStream, loadOptions))
            {
                doc.Save(outputPdf);
            }
        }

        Console.WriteLine($"PDF generated successfully: {outputPdf}");
    }

    private static string TransformXmlToHtml(string xmlPath, string xsltPath)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xsltPath);

        using (var xmlReader = XmlReader.Create(xmlPath))
        using (var stringWriter = new StringWriter())
        using (var xmlWriter = XmlWriter.Create(stringWriter, xslt.OutputSettings))
        {
            xslt.Transform(xmlReader, xmlWriter);
            return stringWriter.ToString();
        }
    }
}